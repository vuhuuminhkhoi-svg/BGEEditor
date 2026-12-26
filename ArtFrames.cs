// Glow effects for arts. The GPU adds them over the unit, so dark pixels fade
// out and the unit itself stays visible underneath.
static class ArtFrames {
    public const int First=640,Styles=8,Big=6,Small=3,Count=Styles*(Big*4+Small);
    static readonly (int r,int g,int b)[] Tint=[(31,26,12),(20,6,31),(31,13,3),(7,20,31),(12,31,14),(26,28,31),(31,20,29),(14,31,18)];
    static ushort[] Palette(int style){
        var (r,g,b)=Tint[style];var p=new ushort[16];
        for(int i=1;i<16;i++){
            double t=i/15.0,low=Math.Min(1,t*1.5),white=Math.Max(0,t-.62)/.38;
            int C(int c)=>(int)Math.Round((c+(31-c)*white)*low);
            p[i]=(ushort)(0x8000|C(r)|C(g)<<5|C(b)<<10);
        }
        return p;
    }
    static double Noise(int x,int y){uint n=unchecked((uint)(x*374761393+y*668265263));n=unchecked((n^(n>>13))*1274126177);return ((n^(n>>16))&1023)/1023.0;}
    static double Smooth(double x,double y){
        int a=(int)Math.Floor(x),b=(int)Math.Floor(y);double u=x-a,v=y-b;u=u*u*(3-2*u);v=v*v*(3-2*v);
        return (Noise(a,b)*(1-u)+Noise(a+1,b)*u)*(1-v)+(Noise(a,b+1)*(1-u)+Noise(a+1,b+1)*u)*v;
    }
    static double Line(double x,double y,double ax,double ay,double bx,double by,double width){
        double dx=bx-ax,dy=by-ay,k=Math.Clamp(((x-ax)*dx+(y-ay)*dy)/(dx*dx+dy*dy+1e-6),0,1);
        double d=Math.Sqrt(Math.Pow(x-ax-k*dx,2)+Math.Pow(y-ay-k*dy,2));
        return Math.Max(0,1-d/width);
    }
    // x is -1..1 across the effect, y is 0 at the feet and 2 at the top, t is 0..1.
    static double Glow(int style,double x,double y,double t){
        double fade=t<.15?t/.15:t>.7?(1-t)/.3:1,ground=Math.Sqrt(x*x+Math.Pow((y-.18)*2.6,2));
        double Ring(double r,double w)=>Math.Max(0,1-Math.Abs(ground-r)/w);
        double cx=x,cy=y-.8,r=Math.Sqrt(cx*cx+cy*cy),a=Math.Atan2(cy,cx),v=0;
        switch(style){
        case 0: // pillar of light with rising halos
            v=Math.Max(0,1-Math.Abs(x)/(.12+.34*Math.Sin(Math.PI*t)))*1.05;
            for(int i=0;i<3;i++){double h=(t*1.5+i*.55)%1.8;v+=.7*Math.Max(0,1-Math.Abs(Math.Sqrt(x*x+Math.Pow((y-h)*3,2))-.55)/.13);}
            v+=Ring(.3+.7*t,.14);break;
        case 1: // collapsing vortex
            v=Math.Pow(Math.Max(0,Math.Sin(3*a+9*r+11*t)),2)*Math.Max(0,1.05-r)*1.3*(1.1-.4*t);
            v+=Math.Max(0,1-Math.Abs(r-(1-.8*t))/.1)*.9+Math.Max(0,1-r/(.12+.22*t));break;
        case 2:{ // rising flames
            double n=Smooth(x*5+17,y*3.2-t*7)*.65+Smooth(x*10+5,y*6-t*13)*.35;
            v=(n*1.75-.35-y*.42/(.45+t)-Math.Abs(x)*.62)*1.9+Math.Max(0,1-Math.Abs(x)*1.7-y)*.8;break;}
        case 3: // ice crystals bursting from the ground
            for(int i=0;i<7;i++){
                double lean=(i-3)*.3,h=(.75+.85*Noise(i,3))*Math.Min(1,t*2.4-Math.Abs(i-3)*.12);
                if(h>0)v=Math.Max(v,Line(x,y,lean*.45,0,lean*1.05,h,.13*(1.1-Math.Min(1,y/h)*.75)));
            }
            v+=Ring(.2+.85*t,.16)*.8+(Noise((int)(x*24)+31*(int)(t*6),(int)(y*24))>.99?.9:0);break;
        case 4:{ // lightning, two forks that jump every frame
            int seed=(int)(t*6);
            for(int f=0;f<2;f++){
                double px=(Noise(seed,f*7)-.5)*.9,py=2.05;
                for(int j=1;j<=6;j++){
                    double nx=j==6?0:(Noise(seed*11+j,f*5+1)-.5)*1.15*(1-j/8.0),ny=2.05-j*.33;
                    v=Math.Max(v,Math.Pow(Line(x,y,px,py,nx,ny,.15),1.3));px=nx;py=ny;
                }
            }
            v=v*1.15+Math.Max(0,1-ground/(.35+.4*t))*.8+Ring(.25+.8*t,.1)*.6;break;}
        case 5: // three crossing blade arcs
            for(int i=0;i<3;i++){
                double p=.35+t*2.3-i*.5;if(p<.3)continue;
                double low=y-.62,turn=i==0?.75:i==1?-.75:.1,u=x*Math.Cos(turn)+low*Math.Sin(turn),w=-x*Math.Sin(turn)+low*Math.Cos(turn);
                double arc=Math.Abs(w-.34+u*u*.55),reach=Math.Clamp((p*2.4-1.1-u)/.35,0,1);
                v=Math.Max(v,Math.Max(0,1-arc/(.19*Math.Max(.2,1-Math.Abs(u))))*reach*Math.Clamp(1.75-p*.8,.25,1));
            }
            v=v*1.25+Ring(.2+.7*t,.12)*.5;break;
        case 6: // falling stars
            for(int i=0;i<6;i++){
                double p=t*1.7-i*.13;if(p<0)continue;
                double sx=(Noise(i,1)-.5)*1.5,ex=sx-.35,h=Math.Max(.1,2.1-p*2.3),hx=ex+(sx-ex)*h/2;
                if(p<.95)v=Math.Max(v,Math.Max(Line(x,y,hx,h,hx+.16,h+.5,.08)*.75,Math.Max(0,1-(Math.Abs(x-hx)+Math.Abs(y-h))/.17)*1.2));
                else v=Math.Max(v,Math.Max(0,1-Math.Abs(Math.Sqrt(Math.Pow(x-hx,2)+Math.Pow((y-.12)*2.4,2))-(p-.95)*1.1)/.1)*.9);
            }
            break;
        default: // life: twin spirals of light around the unit
            for(int i=0;i<14;i++){
                double h=(i/14.0*1.9+t*1.1)%1.9,q=h*4.2+(i%2)*Math.PI+t*5,mx=Math.Cos(q)*.62;
                v=Math.Max(v,Math.Max(0,1-Math.Sqrt(Math.Pow(x-mx,2)+Math.Pow(y-h,2))/(.13+.05*Math.Sin(q)))*(.85+.35*Math.Sin(q)));
            }
            v+=Math.Max(0,1-Math.Abs(x)/.5)*.28*Math.Max(0,1-y/1.8)+Ring(.35+.45*t,.15)*.7;break;
        }
        return v*fade*Math.Min(1,(1.05-Math.Abs(x))*7);
    }
    static byte[] Tile(int style,double t,int ox,int oy,int span){
        byte[] tex=new byte[512];
        for(int i=0;i<1024;i++){
            double px=ox+i%32+.5,py=oy+i/32+.5;
            double v=Glow(style,(px/span)*2-1,(span-py)/span*2,t)*Math.Min(1,py/span*9);
            int n=Math.Clamp((int)(v*15.5),0,15);
            tex[i/2]|=(byte)(n<<(4*(i%2)));
        }
        return tex;
    }
    // Big frames are 64x64 in four tiles, small frames a single 32x32 tile.
    static readonly Lazy<Sprites32.Frame[]> cache=new(()=>{
        var all=new Sprites32.Frame[Count];
        Parallel.For(0,Styles,s=>{
            var pal=Palette(s);
            for(int f=0;f<Big;f++)for(int k=0;k<4;k++)all[s*24+f*4+k]=new(pal,Tile(s,(f+.7)/(Big+.4),k%2*32,k/2*32,64));
            for(int f=0;f<Small;f++)all[Styles*24+s*3+f]=new(pal,Tile(s,.25+f*.24,0,0,32));
        });
        return all;
    });
    public static Sprites32.Frame[] All=>cache.Value;
    // Feet at the bottom centre. The last two bytes select additive blending.
    public static byte[] Descriptor(int n){
        bool big=n<Styles*24;int x=big?n%2*32-32:-16,y=big?n%4<2?-63:-32:-32; // the stock routine drops the last row at v=255, so the upper tiles overlap by one
        return [(byte)x,(byte)y,160,224,32,32,4,0x6c];
    }
    public static Bitmap Sheet(int scale){
        Bitmap sheet=new(9*68*scale,Styles*68*scale);using var g=Graphics.FromImage(sheet);
        g.Clear(Color.FromArgb(24,34,48));g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
        for(int s=0;s<Styles;s++)for(int f=0;f<9;f++)Draw(g,s,f,new(f*68*scale,s*68*scale,64*scale,64*scale));
        return sheet;
    }
    // Same additive blend as the GPU. Frames 0-5 are big, 6-8 small.
    public static void Draw(Graphics g,int style,int frame,Rectangle area){
        using Bitmap canvas=new(64,64);
        using(var back=Graphics.FromImage(canvas)){
            back.Clear(Color.FromArgb(24,34,48));
            using var unit=Sprites32.Frames[0].Preview();back.DrawImage(unit,32+Sprites32.Frames[0].X,64+Sprites32.Frames[0].Y);
        }
        for(int k=0;k<(frame<6?4:1);k++){
            var f=All[frame<6?style*24+frame*4+k:Styles*24+style*3+frame-6];
            for(int i=0;i<1024;i++){
                int v=f.Palette[(f.Texels[i/2]>>(4*(i%2)))&15];if(v==0)continue;
                int x=(frame<6?k%2*32:16)+i%32,y=(frame<6?k/2*32:32)+i/32;var c=canvas.GetPixel(x,y);
                canvas.SetPixel(x,y,Color.FromArgb(Math.Min(255,c.R+(v&31)*8),Math.Min(255,c.G+(v>>5&31)*8),Math.Min(255,c.B+(v>>10&31)*8)));
            }
        }
        g.DrawImage(canvas,area,0,0,64,64,GraphicsUnit.Pixel);
    }
}
