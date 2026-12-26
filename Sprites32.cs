using System.Drawing.Imaging;

static class Sprites32 {
    public static readonly string[] Sheets=["Rise","Windup","Strike","StepA","StepB","Recoil","Fall","Down"];
    public static readonly string[] Labels=["Đứng","Di chuyển","Tấn công","Trúng đòn","Tử trận"];
    public static readonly int[][] Sequences=[[0],[3,4,3,4],[1,2,1,0],[5,0],[5,6,7]];
    public static int[] Times(int i,int state)=>state switch{
        0=>[18],1=>[8+i%3,9+i%3,8+i%3,9+i%3],2=>FullRoster.Timing(i),3=>[9,16],_=>[5,9,35]
    };
    // Largest side of the standing pose, taken from the class each one grows out of.
    static readonly int[] Sizes=[32,32,32,32,36,32,32,32,32,32,36,32,32,32,32,32,
        32,35,32,36,36,40,36,32,32,40,32,40,32,40,32,40,40,40];
    public static int Size(int i)=>Sizes[i];
    // Small steps that make windup, strike, walk and recoil livelier.
    public static Point Shift(int f)=>new(f==1?2:f==2?-4:f==5?3:0,f==4?-2:0);
    // One texture packet holds at most this many texels, in rows of 8.
    public const int Capacity=1896;
    // One 4-bit frame and a 16-color BGR555 palette, color zero transparent.
    // X and Y place its top left corner relative to the unit's feet.
    public record Frame(ushort[] Palette,byte[] Texels,int Width=32,int Height=32,int X=-16,int Y=-32){
        public int this[int x,int y]=>x<0||y<0||x>=Width||y>=Height?0:(Texels[(y*Width+x)/2]>>(4*(x%2)))&15;
        // The frame standing at the bottom centre of a larger cell.
        public Bitmap Cell(int width,int height){
            Bitmap cell=new(width,height,PixelFormat.Format32bppArgb);
            using var g=Graphics.FromImage(cell);using var b=Preview();
            g.DrawImage(b,new Rectangle(Math.Clamp(width/2+X,0,Math.Max(0,width-Width)),height+Y,Width,Height),0,0,Width,Height,GraphicsUnit.Pixel);
            return cell;
        }
        public Bitmap Preview(){
            Bitmap bmp=new(Width,Height,PixelFormat.Format32bppArgb);
            for(int j=0;j<Width*Height;j++){
                int key=(Texels[j/2]>>(4*(j%2)))&15;
                int v=Palette[key];
                if(key!=0)bmp.SetPixel(j%Width,j/Width,Color.FromArgb((v&31)*255/31,(v>>5&31)*255/31,(v>>10&31)*255/31));
            }
            return bmp;
        }
    }
    static Rectangle Bounds(int i,int f,Bitmap bmp){
        if(f<3)return FullRoster.Cell(i,f);
        int[] x=[0,211,422,622,834,1046,1254];
        int[] y=f==7?[0,212,414,621,825,1038,1254]:[0,211,427,625,830,1032,1254];
        int X(int a)=>x[a]*bmp.Width/1254;
        int Y(int a)=>y[a]*bmp.Height/1254;
        return Rectangle.FromLTRB(X(i%6),Y(i/6),X(i%6+1),Y(i/6+1));
    }
    // The drawn part of a cell, without its empty margin.
    static Rectangle Content(Bitmap src,Rectangle r){
        int[] rows=new int[r.Height],columns=new int[r.Width];
        for(int y=0;y<r.Height;y++)for(int x=0;x<r.Width;x++)if(src.GetPixel(r.Left+x,r.Top+y).A>145){rows[y]++;columns[x]++;}
        int First(int[] n)=>Array.FindIndex(n,v=>v>=6);
        int Last(int[] n)=>Array.FindLastIndex(n,v=>v>=6);
        return Rectangle.FromLTRB(r.Left+First(columns),r.Top+First(rows),r.Left+Last(columns)+1,r.Top+Last(rows)+1);
    }
    // Source pixels per texel that give the standing pose the size of the original sprites.
    static double Fit(Rectangle content,int size)=>Math.Max(content.Width,content.Height)/(double)size;
    static Frame Encode(Bitmap src,int i,int f,double scale){
        var r=Bounds(i,f,src);var box=Content(src,r);
        // Every pose keeps the scale of the standing one, so the frame grows with the weapon.
        // Only a pose too large for one packet shrinks.
        double step=scale;int width,height;
        while(true){
            width=((int)Math.Ceiling(box.Width/step-.01)+7)/8*8;height=Math.Max(16,(int)Math.Ceiling(box.Height/step-.01));
            if(width*height<=Capacity&&width<=64&&height<=48)break;
            step*=1.005;
        }
        double left=box.Left+box.Width/2.0-width*step/2,top=box.Bottom-height*step;
        // Keep the body over its tile and let the weapon reach out, but never far.
        int offset=f==0?0:(int)Math.Clamp(Math.Round((box.Left+box.Width/2.0-r.Left-r.Width/2.0)/step),-6,6);
        var samples=new int[width*height];
        var shades=new List<int>();
        for(int j=0;j<samples.Length;j++){
            int red=0,green=0,blue=0,n=0;
            for(int a=0;a<6;a++)for(int b=0;b<6;b++){
                int x=(int)Math.Floor(left+(j%width+(a+.5)/6)*step),y=(int)Math.Floor(top+(j/width+(b+.5)/6)*step);
                if(!r.Contains(x,y))continue;
                var c=src.GetPixel(x,y);if(c.A<145)continue;
                red+=c.R;green+=c.G;blue+=c.B;n++;
            }
            if(n<13)continue;
            int color=Math.Max(1,((red/n>>3)<<10)|((green/n>>3)<<5)|(blue/n>>3));
            samples[j]=color;shades.Add(color);
        }
        if(shades.Count<65||shades.Count>samples.Length*.96)throw new InvalidDataException($"Kiểm tra khung {Sheets[f]} / {112+i}");
        static int C(int v,int shift)=>(v>>shift)&31;
        int[] channels=[10,5,0];
        var groups=new List<List<int>>{shades};
        while(groups.Count<15){
            var split=(from g in groups where g.Count>1 from ch in channels
                       let score=(g.Max(x=>C(x,ch))-g.Min(x=>C(x,ch)))*Math.Sqrt(g.Count)
                       orderby score descending select (g,ch)).First();
            var ordered=split.g.OrderBy(x=>C(x,split.ch)).ToList();
            groups.Remove(split.g);groups.Add(ordered[..(ordered.Count/2)]);groups.Add(ordered[(ordered.Count/2)..]);
        }
        var colors=groups.Select(g=>channels.Select(ch=>(int)Math.Round(g.Average(x=>C(x,ch)))).ToArray()).ToArray();
        ushort[] palette=new ushort[16];byte[] data=new byte[samples.Length/2];
        for(int k=0;k<15;k++)palette[k+1]=(ushort)Math.Max(1,colors[k][0]|colors[k][1]<<5|colors[k][2]<<10);
        for(int j=0;j<samples.Length;j++){
            if(samples[j]==0)continue;
            int best=0,min=int.MaxValue;
            for(int k=0;k<15;k++){
                int d=0;for(int a=0;a<3;a++){int diff=colors[k][a]-C(samples[j],channels[a]);d+=diff*diff;}
                if(d<min){min=d;best=k;}
            }
            data[j/2]|=(byte)((best+1)<<(4*(j%2)));
        }
        return new(palette,data,width,height,offset-width/2,-height);
    }
    static readonly Lazy<Frame[]> cache=new(()=>{
        Frame[] frames=new Frame[272];double[] scale=new double[34];
        for(int f=0;f<8;f++){
            using var bitmap=new Bitmap(Path.Combine(AppContext.BaseDirectory,Sheets[f]+".png"));
            for(int i=0;i<34;i++){
                if(f==0)scale[i]=Fit(Content(bitmap,Bounds(i,0,bitmap)),Sizes[i]);
                frames[i*8+f]=Encode(bitmap,i,f,scale[i]);
            }
        }
        if(frames.Select(v=>Convert.ToHexString(v.Texels)).Distinct().Count()!=272)throw new InvalidDataException("Trùng khung hình");
        return frames;
    });
    public static Frame[] Frames=>cache.Value;
}
