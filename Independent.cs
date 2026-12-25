using System.Text;
using System.Text.Json;

record Addition(int Art,int From,int Level,int Defense);
static class Independent {
    public static readonly string[] Names=("Royal Knight|Dark Knight|Daimyo|Brigand|Griff Rider|Sword Master|Assassin|Lycanthrope|Pipe|Gunner|Pegasus Knight|Summoner|High Summoner|Arch Summoner|Rogue|Shooting Star|Komodo|Minotaur|Doppelganger|Champion Centaur|Centaur Warchief|Twin Head Wyvern|Holy Pegasus|Darkness|Ceberus|King Scorpion|Carnivore|Queenbird|Master Jinn|Orochi|Dryst|Godgriff|Darkgriff|Devilgriff").Split('|');
    public static readonly int[] Templates=[6,7,4,2,2,20,22,17,15,25,27,33,34,35,21,25,65,78,56,72,72,68,48,47,58,81,74,91,97,87,70,50,49,50];
    static readonly (int page,int x,int y)[] Tiles=[(1,160,224),(1,192,224),(1,224,224),(6,224,128),(8,0,152)];
    public static string Atlas=>Path.Combine(AppContext.BaseDirectory,"Rise.png");
    public static Rectangle Cell(int art){
        int[] x=[0,216,425,618,832,1045,1254], y=[0,210,425,627,831,1033,1254];
        int a=art%6,b=art/6;
        return Rectangle.FromLTRB(x[a],y[b],x[a+1],y[b+1]);
    }
    public static void Validate(Addition[] pack){
        if(pack==null||pack.Length is <1 or >5||pack.Any(c=>c==null||c.Art<0||c.Art>=Names.Length||
            !Mod.Same(Templates[c.Art],c.From)||c.Level is <1 or >30||c.Defense is <0 or >255)
            ||pack.DistinctBy(c=>c.Art).Count()!=pack.Length)throw new InvalidDataException("Chọn từ 1 đến 5 class khác nhau, cùng loại với nguồn.");
        foreach(var group in pack.GroupBy(c=>c.From)){
            if(group.Select(c=>c.Level).Distinct().Count()!=1||group.Count()+Mod.DefaultTargets(group.Key).Length>(group.Key<36?1:5))
                throw new InvalidDataException("Mỗi nghề chỉ thêm một đích. Mỗi quái tối đa 5 đích tính cả gốc, cùng cấp yêu cầu.");
        }
    }
    public static int Ram(int address)=>Disc.At(0xe5c8,address-0x10000);
    public static int Spr(int page,int offset)=>Disc.At(1434*2352+24,page*33312+offset);
    public static byte[] Pixels(Bitmap atlas,int art,byte[] data,int template,int side=32,int frame=0){
        var rect=frame==0?Cell(art):FullRoster.Cell(art,frame);
        int clut=BitConverter.ToUInt16(data,Disc.At(0xac644,template*48+40))-0x2834;
        int page=clut%4+(clut/1024)*4,row=(clut/64)%16;
        var colors=Enumerable.Range(0,16).Select(i=>{
            int v=BitConverter.ToUInt16(data,Spr(page,20+row*32+i*2));
            return Color.FromArgb((v&31)*8,(v>>5&31)*8,(v>>10&31)*8);
        }).ToArray();
        byte[] pixels=new byte[side*side/2];
        for(int i=0;i<side*side;i++){
            int r=0,g=0,b=0,n=0;
            for(int dy=0;dy<5;dy++)for(int dx=0;dx<5;dx++){
                var c=atlas.GetPixel(rect.X+(i%side*5+dx)*rect.Width/(side*5),rect.Y+(i/side*5+dy)*rect.Height/(side*5));
                if(c.A<128)continue;
                r+=c.R;g+=c.G;b+=c.B;n++;
            }
            if(n<8)continue;
            int best=1,min=int.MaxValue;
            for(int k=1;k<16;k++){
                var c=colors[k];int dr=r/n-c.R,dg=g/n-c.G,db=b/n-c.B;
                int d=dr*dr+dg*dg+db*db;
                if(d<min){best=k;min=d;}
            }
            pixels[i/2]|=(byte)(best<<((i%2)*4));
        }
        if(pixels.Count(v=>v!=0)<side*side/24)throw new InvalidDataException("Sprite trống.");
        return pixels;
    }
    public static HashSet<int> Apply(byte[] b,Addition[] pack){
        Validate(pack);
        HashSet<int> sectors=[];
        void Put(int p,params byte[] bytes){
            for(int k=0;k<bytes.Length;k++){
                int q=Disc.At(p,k);
                b[q]=bytes[k];sectors.Add(q/2352);
            }
        }
        byte[] Read(int p,int n)=>Enumerable.Range(0,n).Select(k=>b[Disc.At(p,k)]).ToArray();
        void Word(int p,uint value)=>Put(p,BitConverter.GetBytes(value));
        void Ptr(int p,int addr)=>Word(p,0x80000000u+(uint)addr);
        if(Read(Ram(0x13600),0x1df0).Any(x=>x!=0))throw new InvalidDataException("Vùng mở rộng đang sử dụng.");
        // Relocate all four indexed views before extending the 48-byte records.
        Put(Ram(0x13600),Read(0xadda4,68*16));
        Put(Ram(0x13b00),Read(0xaf7fc,112*5));
        Put(Ram(0x13e00),Read(Ram(0x9b32c),36));
        Relocate(b,Put,0x3600,0x3b00,0x3e00);
        // Separate the two menu tables so all new IDs fall on empty rows.
        var monster=Mod.Monster.ToArray();var knight=Mod.Knight.ToArray();
        monster[3]=0x914b4800;monster[11]=0x914d4801;monster[20]=0x914c4802;
        knight[4]=0x914b4c00;knight[5]=0x91464c02;knight[10]=0x914c4c01;
        foreach(var g in pack.Select((c,i)=>(c,id:i+112)).GroupBy(x=>x.c.From)){
            bool human=g.Key<36;
            int[] choices=[..Mod.DefaultTargets(g.Key),..g.Select(x=>x.id)];
            Put(Ram(human?0x14c00+4*g.Key:0x14800+8*g.Key),[(byte)g.First().c.Level,(byte)choices.Length,..choices.Select(v=>(byte)v)]);
            if(human){
                Word(Mod.KnightHook,0x08005420);Put(Mod.Code+128,knight.SelectMany(BitConverter.GetBytes).ToArray());
            }else{
                Word(Mod.MonsterHook,0x08005400);Word(Mod.MonsterHook+4,0);
                Put(Mod.Code,monster.SelectMany(BitConverter.GetBytes).ToArray());
            }
        }
        using var atlas=new Bitmap(Atlas);
        for(int i=0;i<pack.Length;i++){
            var c=pack[i];int id=112+i,t=Templates[c.Art],record=Disc.At(0xac644,id*48),zone=0x13f00+256*i;
            Put(record,Read(Disc.At(0xac644,t*48),48));
            Put(Disc.At(record,6),(byte)c.Defense);
            Put(Disc.At(record,23),(byte)Math.Min(3,b[Disc.At(record,23)]+1));
            Put(Ram(0x13b00+5*id),Read(Disc.At(0xaf7fc,5*t),5));
            if(t<36)Put(Ram(0x13e00+id),b[Ram(0x13e00+t)]);
            else{
                int m=Ram(0x13600+(id-44)*16);
                Put(m,Read(Ram(0x13600+(t-44)*16),16));Put(Disc.At(m,14),255);
            }
            Ptr(record,zone);Put(Ram(zone),Encoding.ASCII.GetBytes(Names[c.Art]+"\0"));
            var (page,x,y)=Tiles[i];
            byte[] pixels=Pixels(atlas,c.Art,b,t);
            for(int j=0;j<32;j++){
                int p=Spr(page,544+(y+j)*128+x/2);
                if(Read(p,16).Any(v=>v!=0))throw new InvalidDataException("Ô sprite không trống.");
                Put(p,pixels[(16*j)..(16*j+16)]);
            }
            int motion=(int)(BitConverter.ToUInt32(b,Disc.At(record,32))&0x1fffff);
            Put(Ram(zone+64),Read(Ram(motion),160));
            Put(Ram(zone+24),0xf0,0xe0,(byte)x,(byte)y,32,32,0,(byte)(0x40+2*(21+page)));
            Ptr(Ram(zone+32),zone+24);Word(Ram(zone+36),12);
            Ptr(Ram(zone+40),zone+24);Word(Ram(zone+44),12);
            Ptr(Ram(zone+64+12),zone+32);Ptr(Ram(zone+64+16),zone+32);
            Ptr(Disc.At(record,32),zone+64);Ptr(Disc.At(record,36),zone+24);
        }
        return sectors;
    }
    public static void Relocate(byte[] b,Action<int,byte[]> Put,int summon,int growth,int profession){
        void Redirect(int low,int replacement,params int[] sites){
            foreach(int p in sites){
                uint v=BitConverter.ToUInt32(b,p);
                if(v>>26!=9||(v&65535)!=low)throw new InvalidDataException($"Sai lệnh {p:X}");
                int k=1;
                while(k<=24&&BitConverter.ToUInt32(b,Disc.At(p,-4*k))!=(0x3c00800a|((v>>21&31)<<16)))k++;
                if(k>24)throw new InvalidDataException($"Thiếu LUI {p:X}");
                Put(Disc.At(p,-4*k),[1,128]);Put(p,BitConverter.GetBytes((ushort)replacement));
            }
        }
        Redirect(0xaeec,summon,0x2facc,0x32034,0x536e0,0x1453f4,0x14cf24,0x14f0a0,0x1539b0,0x1558f0,0x156d3c,0x156e40,0x157024,0x15728c,0x15740c,0x157690,0x158ba8,0x1647e8);
        Redirect(0xac2c,summon-44*16,0x2eef4,0x13d270,0x14df9c,0x15323c,0x1533e8,0x154624,0x154d00,0x15596c,0x16de2c);
        Redirect(0xc5b4,growth,0x397ec,0x39864,0x398ec);
        Redirect(0xb32c,profession,0x314c4,0x39dc8,0x14de90,0x16fd44,0x1a1d8c);
    }
}
