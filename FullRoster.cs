using System.Text;
using static Independent;

static class FullRoster {
    public const int Base=0x99960, Summon=0x13520, Growth=0x13b80, Jobs=0x13e60, Motions=0x13f00;
    public static readonly string[] Sheets=["Rise.png","Windup.png","Strike.png"];
    public static readonly int[] Parents=[6,7,4,2,115,20,22,17,15,25,27,33,123,124,18,24,
        65,77,56,72,72,68,48,47,58,81,74,91,97,87,70,50,49,144];
    public static int Level(int i)=>i switch{
        3 or 11 or 14 or 16 or 17 or 32=>10,
        12 or 15=>20,
        _=>i<16?30:20
    };
    public static int[] Timing(int i)=>[16+(i*7%15),3+i%5,3+(i/5)%5,12];
    public static Rectangle Cell(int i,int f){
        if(f==0)return Independent.Cell(i);
        int[] xs=[0,210,420,623,832,1044,1254];
        int[] ys=f==1?[0,209,411,615,821,1016,1254]:[0,207,409,611,817,1014,1254];
        return Rectangle.FromLTRB(xs[i%6],ys[i/6],xs[i%6+1],ys[i/6+1]);
    }
    // Exclude nontransparent texels and the full bounds of known frame rectangles,
    // including transparent margins sampled by the renderer.
    static Queue<(int page,int x,int y)> Slots(byte[] b){
        byte[] used=new byte[9*65536];
        void Reserve(int p,int x,int y,int w,int h){
            for(int j=0;j<h;j++)used.AsSpan(p*65536+(y+j)*256+x,w).Fill(1);
        }
        void Scan(int start,int len){
            for(int i=0;i<len;i+=4){
                byte Get(int j)=>b[Disc.At(start,i+j)];
                int page=(Get(7)>>1&31)-21,x=Get(2),y=Get(3),w=Get(4),h=Get(5);
                if(page<0||page>8||Get(7)>=192||w<4||h<4||w>112||h>112||x+w>256||y+h>256||w%4!=0||h%4!=0||Get(6)>3)continue;
                Reserve(page,x,y,w,h);
            }
        }
        Scan(Ram(0x80218),0x19b4);
        Scan(Disc.At(616*2352+24,0xd9b00-0xb6838),0xeff0);
        Queue<(int,int,int)> result=new();
        for(int p=0;p<9;p++){
            for(int j=0;j<65536;j++)
                if(((b[Spr(p,544+j/2)]>>(4*(j%2)))&15)!=0)used[p*65536+j]=1;
            for(int y=0;y<=244;y+=2)for(int x=0;x<=244;x+=2){
                bool free=true;
                for(int j=0;j<12&&free;j++)free=!used.AsSpan(p*65536+(y+j)*256+x,12).Contains((byte)1);
                if(free){Reserve(p,x,y,12,12);result.Enqueue((p,x,y));}
            }
        }
        if(result.Count<102)throw new InvalidDataException($"Chỉ tìm thấy {result.Count} khung trống.");
        return result;
    }
    public static HashSet<int> Apply(byte[] b){
        var src=(byte[])b.Clone();
        var slots=Slots(src);
        HashSet<int> sectors=[];
        byte[] Read(int p,int n)=>Enumerable.Range(0,n).Select(j=>src[Disc.At(p,j)]).ToArray();
        void Put(int p,params byte[] blob){
            for(int i=0;i<blob.Length;i++){
                int q=Disc.At(p,i);b[q]=blob[i];sectors.Add(q/2352);
            }
        }
        void Write(int addr,params byte[] data)=>Put(Ram(addr),data);
        void W(int addr,uint v)=>Write(addr,BitConverter.GetBytes(v));
        void Ptr(int addr,int target)=>W(addr,0x80000000u+(uint)target);
        if(Read(Ram(Summon),0x153f0-Summon).Any(v=>v!=0)||Read(Ram(0x10000),0x630).Any(v=>v!=0)||
            Read(Ram(Base),0x999ec-Base).Any(v=>v!=88&&v!=0))throw new InvalidDataException("Vùng mở rộng không trống.");
        // The entire relocated table ends immediately before the first attack.
        Write(Base,Read(0xac644,112*48));
        Write(Summon,Read(0xadda4,68*16));
        Write(Growth,Read(0xaf7fc,112*5));
        Write(Jobs,Read(Ram(0x9b32c),36));
        Relocate(b,Put,0x3520,0x3b80,0x3e60);
        int count=0;
        for(int p=0xe5c8;p<794*2352;p+=4){
            if(p%2352<24||p%2352>=2072)continue;
            uint v=BitConverter.ToUInt32(src,p);
            if(v>>26!=9||(ushort)v!=0x99ec)continue;
            for(int k=1;k<=15;k++){
                if(BitConverter.ToUInt32(src,Disc.At(p,-4*k))!=(0x3c00800a|((v>>21&31)<<16)))continue;
                Put(p,0x60,0x99);count++;break;
            }
        }
        if(count!=101)throw new InvalidDataException($"Số tham chiếu khác dự kiến ({count}).");
        foreach(int p in new[]{0x4d86c,0x7c2d0,0x7c440}){
            int value=BitConverter.ToUInt16(src,p);
            if(value is not (0xa0ac or 0xa22c))throw new InvalidDataException($"Lệch tham chiếu {p:X}");
            Put(p,BitConverter.GetBytes((ushort)(value-0x8c)));
        }
        var monster=Mod.Monster.ToArray();var knight=Mod.Knight.ToArray();
        monster[3]=0x914b00a0;monster[11]=0x914d00a1;monster[20]=0x914c00a2;
        knight[4]=0x914b0000;knight[5]=0x91460002;knight[10]=0x914c0001;
        Put(Mod.KnightHook,BitConverter.GetBytes(0x0800416cu));
        Put(Mod.MonsterHook,BitConverter.GetBytes(0x0800414cu));Put(Mod.MonsterHook+4,0,0,0,0);
        Write(0x10530,monster.SelectMany(BitConverter.GetBytes).ToArray());
        Write(0x105b0,knight.SelectMany(BitConverter.GetBytes).ToArray());
        // The class screen took any class above 43 for a monster, so a knight of a new class got the options
        // of the monster with the same number. Test the kind byte of the unit card instead (0 knight, 1 monster).
        int screen=Disc.At(539*2352+24,0xcaf04-0xb6838);
        if(!Read(screen,12).SequenceEqual(new byte[]{7,0,0x82,0x90,1,0,3,0x24,0x2c,0,0x42,0x2c}))throw new InvalidDataException("Lệch màn hình đổi class");
        Put(screen,4);Put(Disc.At(screen,8),1);
        foreach(var g in Enumerable.Range(0,34).GroupBy(i=>Parents[i])){
            int id=g.Key;
            bool human=id<36||id is >=112 and <128;
            int[] dest=[..Mod.DefaultTargets(id),..g.Select(i=>112+i)];
            if(dest.Length>(human?1:5))throw new InvalidDataException("Quá nhiều nhánh.");
            Write(human?0x10000+4*id:0x100a0+id*8,[(byte)Level(g.First()),(byte)dest.Length,..dest.Select(t=>(byte)t)]);
        }
        foreach(int id in new[]{98,99,100,101})Write(0x100a0+id*8,20,1,140);
        using var idle=new Bitmap(Atlas);
        using var wind=new Bitmap(Path.Combine(AppContext.BaseDirectory,Sheets[1]));
        using var hit=new Bitmap(Path.Combine(AppContext.BaseDirectory,Sheets[2]));
        Bitmap[] pictures=[idle,wind,hit];
        int name=0x15110;
        for(int i=0;i<34;i++){
            int id=i+112,t=Templates[i],record=Base+48*id,motion=Motions+136*i;
            var original=Read(Disc.At(0xac644,t*48),48);
            Write(record,original);Write(record+6,(byte)Math.Min(255,original[6]+10));
            Write(record+23,(byte)Math.Min(3,original[23]+1));
            Write(Growth+5*id,Read(Disc.At(0xaf7fc,5*t),5));
            if(i<16)Write(Jobs+id,src[Ram(0x9b32c+t)]);
            else{
                int m=Summon+(id-44)*16;
                Write(m,Read(Disc.At(0xadda4,(t-44)*16),16));Write(m+14,255);
            }
            Ptr(record,name);Write(name,Encoding.ASCII.GetBytes(Names[i]+"\0"));name+=Names[i].Length+1;
            int frames=motion+64,seq=motion+88;
            for(int f=0;f<3;f++){
                var (page,x,y)=slots.Dequeue();
                var px=Pixels(pictures[f],i,src,t,12,f);
                for(int j=0;j<12;j++)Put(Spr(page,544+(y+j)*128+x/2),px[(j*6)..(j*6+6)]);
                int dx=f==1?2:f==2?-(3+i%4):0;
                int dy=f==1?1:f==2?-(i%3):0;
                Write(frames+8*f,(byte)(dx-6),(byte)(dy-12),(byte)x,(byte)y,12,12,0,(byte)(0x40+2*(21+page)));
            }
            // Direction and attack slots. Idle is the last frame before the terminator.
            for(int j=0;j<16;j++)Ptr(motion+j*4,j<6?seq+24:seq);
            int[] poses=[1,2,1,0];var times=Timing(i);
            for(int j=0;j<4;j++){Ptr(seq+8*j,frames+8*poses[j]);W(seq+8*j+4,(uint)times[j]);}
            W(seq+32,0);W(seq+36,0);Ptr(seq+40,frames);W(seq+44,255);
            Ptr(record+32,motion);Ptr(record+36,frames);
        }
        if(name>0x153f0)throw new InvalidDataException("Tràn bảng tên.");
        return sectors;
    }
}
