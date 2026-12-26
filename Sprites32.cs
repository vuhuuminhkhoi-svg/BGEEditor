using System.Drawing.Imaging;

static class Sprites32 {
    public static readonly string[] Sheets=["Rise","Windup","Strike","StepA","StepB","Recoil","Fall","Down"];
    public static readonly string[] Labels=["Đứng","Di chuyển","Tấn công","Trúng đòn","Tử trận"];
    public static readonly int[][] Sequences=[[0],[3,4,3,4],[1,2,1,0],[5,0],[5,6,7]];
    public static int[] Times(int i,int state)=>state switch{
        0=>[18],1=>[8+i%3,9+i%3,8+i%3,9+i%3],2=>FullRoster.Timing(i),3=>[9,16],_=>[5,9,35]
    };
    // One 4-bit frame and a 16-color BGR555 palette, color zero transparent.
    public record Frame(ushort[] Palette,byte[] Texels){
        public Bitmap Preview(){
            Bitmap bmp=new(32,32,PixelFormat.Format32bppArgb);
            for(int j=0;j<1024;j++){
                int key=(Texels[j/2]>>(4*(j%2)))&15;
                int v=Palette[key];
                if(key!=0)bmp.SetPixel(j%32,j/32,Color.FromArgb((v&31)*255/31,(v>>5&31)*255/31,(v>>10&31)*255/31));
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
    // Source pixels per texel that make the drawing fill the 32x32 frame, like the original sprites.
    static double Fit(Rectangle content)=>Math.Max(content.Width,content.Height)/32.0;
    static Frame Encode(Bitmap src,int i,int f,double scale){
        var r=Bounds(i,f,src);var box=Content(src,r);
        // Every pose keeps the scale of the standing one and shrinks only when it would not fit.
        double step=Math.Max(scale,Fit(box)),side=32*step;
        double left=Math.Clamp(r.Left+r.Width/2.0-side/2,box.Right-side,box.Left),top=box.Bottom-side;
        var samples=new int[1024];
        var shades=new List<int>();
        for(int j=0;j<1024;j++){
            int red=0,green=0,blue=0,n=0;
            for(int a=0;a<6;a++)for(int b=0;b<6;b++){
                int x=(int)Math.Floor(left+(j%32+(a+.5)/6)*step),y=(int)Math.Floor(top+(j/32+(b+.5)/6)*step);
                if(!r.Contains(x,y))continue;
                var c=src.GetPixel(x,y);if(c.A<145)continue;
                red+=c.R;green+=c.G;blue+=c.B;n++;
            }
            if(n<13)continue;
            int color=Math.Max(1,((red/n>>3)<<10)|((green/n>>3)<<5)|(blue/n>>3));
            samples[j]=color;shades.Add(color);
        }
        if(shades.Count<65||shades.Count>980)throw new InvalidDataException($"Kiểm tra khung {Sheets[f]} / {112+i}");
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
        ushort[] palette=new ushort[16];byte[] data=new byte[512];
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
        return new(palette,data);
    }
    static readonly Lazy<Frame[]> cache=new(()=>{
        Frame[] frames=new Frame[272];double[] scale=new double[34];
        for(int f=0;f<8;f++){
            using var bitmap=new Bitmap(Path.Combine(AppContext.BaseDirectory,Sheets[f]+".png"));
            for(int i=0;i<34;i++){
                if(f==0)scale[i]=Fit(Content(bitmap,Bounds(i,0,bitmap)));
                frames[i*8+f]=Encode(bitmap,i,f,scale[i]);
            }
        }
        if(frames.Select(v=>Convert.ToHexString(v.Texels)).Distinct().Count()!=272)throw new InvalidDataException("Trùng khung hình");
        return frames;
    });
    public static Frame[] Frames=>cache.Value;
}
