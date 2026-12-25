using System.Security.Cryptography;
using System.Text;

record Field(string Label,int Offset,int Max=255,int Min=0,bool Word=false);
record Table(string Name,int Start,int Size,string[] Names,Field[] Fields,string Help,int First=0)
{
    public int Address(int i,Field f)=>Disc.At(Start,i*Size+f.Offset);
}

static class Disc
{
    public static readonly string DefaultDir=Environment.GetEnvironmentVariable("BGE_DIR")??@"H:\PSP\BGE VH\BGE VH";
    public static string FileName(int d)=>$"Brigandine - Grand Edition (Japan) (Disc {d}).bin";
    static readonly string[] Hashes=["5D1BB2C696033AB8C9A81E563AF0B1533F4996673ABFDA0A872C1B33975B04F9","D0D18A89D6EFD9EDD3130B70BBF80FC3DB35581BE22673EDA67F5F352199F9FB"];
    public const int Sector=2352;
    // Offset within the contiguous 2048-byte payload stream.
    public static int At(int start,int delta) {
        int pos=start/Sector*2048+start%Sector-24+delta;
        return pos/2048*Sector+24+pos%2048;
    }
    public static byte[] Load(string dir,int d){
        using var file=File.OpenRead(Path.Combine(dir,FileName(d)));
        byte[] b=new byte[0x1aa000];
        file.ReadExactly(b);
        if(ReadName(b,0xa9a18)!="Lance" || ReadName(b,0xac644)!="Fighter" || ReadName(b,0xaf504)!="Heal")
            throw new InvalidDataException("Cần đúng bản BGE VH ban đầu.");
        return b;
    }
    static string ReadName(byte[] b,int p){
        int ptr=Read(b,p,true);
        int start=At(0x167c4,ptr-0x715c);
        StringBuilder s=new();
        for(int i=0;i<40;i++){
            byte c=b[At(start,i)];
            if(c==0 && i>0)return s.ToString();
            if(c<32||c>126)break;
            s.Append((char)c);
        }
        throw new InvalidDataException($"Tên không hợp lệ tại {p:X}");
    }
    public static int Read(byte[] b,int p,bool word)=>b[p]+(word?256*b[At(p,1)]:0);
    public static Table[] Tables(byte[] b){
        string[] Names(int start,int size,int count)=>Enumerable.Range(0,count).Select(i=>ReadName(b,At(start,i*size))).ToArray();
        var knights=Names(0xa9a18,40,114);
        var classes=Names(0xac644,48,112);
        Field[] stats=[new("Class ID",0,111),new("Cấp",1,31,1),new("EXP",2,65535,0,true),new("HP gốc",4,65535,0,true),new("MP gốc",6,65535,0,true),new("STR",8),new("INT",9),new("AGI",10),new("Rune",12,65535,0,true)];
        Table Knights(int i)=>new($"Tướng  •  Bảng {i+1}",At(0x1a6284,i*114*28),28,knights,stats,
            "Chỉ số đầu game. HP/MP chưa cộng class. ID thập phân theo bảng Class. Cấp và EXP chỉnh riêng.");
        return [Knights(0),Knights(1),Knights(2),
            new("Class",0xac644,48,classes,[new("Di chuyển",4,30),new("DEF",6),new("+ HP",20),new("+ MP",21),new("Focus",22)],
            "Áp dụng chung cho tất cả đơn vị thuộc class này. Di chuyển dùng giá trị lưu trong game."),
            new("Tăng trưởng",0xaf7fc,5,classes,[new("HP",0,5),new("MP",1,5),new("STR",2,5),new("INT",3,5),new("AGI",4,5)],
            "Mã 0–5 theo class. 0 = không tăng. Các mã 1–5 chọn khoảng tăng khi lên cấp."),
            new("Triệu hồi",0xadda0,16,classes[44..103],[new("Cấp",4,30,1),new("HP gốc",6,65535,0,true),new("MP gốc",8,65535,0,true),new("STR",10),new("INT",11),new("AGI",12),new("Rune phí",13),new("Mana phí",14,65535,0,true)],
            "Thông số khi triệu hồi quái. ID tương ứng bảng Class. Có cả những loài không bán ở thành.",44),
            new("Phép thuật",0xaf504,20,Names(0xaf504,20,30),[new("MP phí",8,65535,0,true),new("Tầm",10,15),new("Sức mạnh",11)],
            "Sức mạnh có thể không áp dụng cho phép hỗ trợ. Giữ nguyên hiệu ứng và vùng tác động.")];
    }

    // CD-ROM XA Mode 2 Form 1. P parity must be generated before Q.
    static readonly byte[] Forward=new byte[256], Backward=new byte[256];
    static Disc(){
        for(int i=0;i<256;i++){
            int x=(i<<1)^((i&128)!=0?0x11d:0);
            Forward[i]=(byte)x;
            Backward[i^x]=(byte)i;
        }
    }
    static void Parity(Span<byte> data,int major,int minor,int mult,int step){
        int size=major*minor;
        for(int i=0;i<major;i++){
            int index=(i/2)*mult+(i&1);
            byte a=0,b=0;
            for(int j=0;j<minor;j++){
                byte x=data[index];
                index=(index+step)%size;
                a=Forward[a^x]; b^=x;
            }
            a=Backward[Forward[a]^b];
            data[size+i]=a;
            data[size+i+major]=(byte)(a^b);
        }
    }
    public static void Repair(Span<byte> s){
        if(s[15]!=2||(s[18]&32)!=0)throw new InvalidDataException("Sector không phải Mode 2 Form 1.");
        uint crc=0;
        foreach(byte x in s[16..2072]){
            crc^=x;
            for(int j=0;j<8;j++)crc=(crc>>1)^((crc&1)!=0?0xd8018001u:0);
        }
        BitConverter.TryWriteBytes(s[2072..],crc);
        uint header=BitConverter.ToUInt32(s[12..]);
        s[12..16].Clear();
        Parity(s[12..],86,24,2,86);
        Parity(s[12..],52,43,86,88);
        BitConverter.TryWriteBytes(s[12..],header);
    }
    // The VH text routine (0x800320FC) detours into a checksum at 0x8006FA14.
    // It fails even on the untouched discs and then stores to 0x080Bxxxx, an
    // unmapped address: DuckStation raises a bus error and the game stays black.
    // Restore the detour's own final instruction, andi v1,s1,0xff, in its place.
    public const int TextCheck=0x35784;
    public static int SkipTextCheck(byte[] b){
        if(BitConverter.ToUInt32(b,TextCheck)!=0x0801be85||BitConverter.ToUInt32(b,TextCheck+8)!=0x2c620032)
            throw new InvalidDataException($"Sai lệnh kiểm tra chữ {TextCheck:X}");
        BitConverter.TryWriteBytes(b.AsSpan(TextCheck),0x322300ffu);
        return TextCheck/Sector;
    }
    public static string Export(string dir,string dest,Dictionary<int,int> edits,Dictionary<int,Field> fields,Mod? mod=null,Addition[]? pack=null,bool all=false,bool expanded=false,Skill[]? skills=null,Art[]? arts=null){
        string folder=Path.Combine(dest,"BGE-Mod-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
        Directory.CreateDirectory(folder);
        foreach(int d in new[]{1,2}){
            using var src=File.OpenRead(Path.Combine(dir,FileName(d)));
            string name=$"BGE-Mod-Disc{d}";
            using var output=new FileStream(Path.Combine(folder,name+".bin"),FileMode.CreateNew,FileAccess.ReadWrite);
            byte[] b=new byte[Sector*1800];
            src.ReadExactly(b);
            using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            hash.AppendData(b);
            HashSet<int> sectors=all?FullRoster.Apply(b):pack==null?[]:Independent.Apply(b,pack);
            if(mod!=null)foreach(var (p,v) in mod.Compile(b)){b[p]=v;sectors.Add(p/Sector);}
            foreach(var (p,v) in edits){
                b[p]=(byte)v; sectors.Add(p/Sector);
                if(fields[p].Word){int q=At(p,1); b[q]=(byte)(v>>8); sectors.Add(q/Sector);}
            }
            sectors.Add(SkipTextCheck(b));
            foreach(int i in sectors)Repair(b.AsSpan(i*Sector,Sector));
            output.Write(b);
            int n;
            while((n=src.Read(b))>0){hash.AppendData(b,0,n);output.Write(b,0,n);}
            if(Convert.ToHexString(hash.GetHashAndReset())!=Hashes[d-1])
                throw new InvalidDataException($"Disc {d} khác bản VH gốc. Bỏ qua thư mục xuất chưa hoàn tất.");
            if(expanded)Battle32.Install(output,skills,arts);
        }
        for(int d=1;d<=2;d++){
            string name=$"BGE-Mod-Disc{d}";
            using var cue=new StreamWriter(new FileStream(Path.Combine(folder,name+".cue"),FileMode.CreateNew));
            cue.Write($"FILE \"{name}.bin\" BINARY\r\n  TRACK 01 MODE2/2352\r\n    INDEX 01 00:00:00\r\n");
        }
        return folder;
    }
}
