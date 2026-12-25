using System.Text;
using System.Text.Json;

record Route(int Level,int[] Targets);
record Variant(string Name,int Template);
record Mod(Dictionary<int,int> Edits,Dictionary<int,Route> Routes,Dictionary<int,Variant> Classes){
    public static Mod Parse(string json){
        using var doc=JsonDocument.Parse(json);
        var m=doc.RootElement.TryGetProperty("Edits",out _)?JsonSerializer.Deserialize<Mod>(json)!:
            new Mod(JsonSerializer.Deserialize<Dictionary<int,int>>(json)!,[],[]);
        m.Validate();
        return m;
    }
    public static bool Valid(int i)=>i is >=0 and <36 or >=44 and <=102;
    public static bool Same(int a,int b)=>Valid(a)&&Valid(b)&&(a<36)==(b<36);
    public void Validate(){
        if(Edits==null||Routes==null||Classes==null||Classes.Count>16)throw new InvalidDataException("Tối đa 16 biến thể.");
        foreach(var (i,c) in Classes)
            if(c==null||!Same(i,c.Template)||string.IsNullOrWhiteSpace(c.Name)||c.Name.Length>19||c.Name.Any(x=>x<32||x>126))
                throw new InvalidDataException("Tên cần 1–19 ký tự ASCII. Chọn mẫu cùng loại.");
        foreach(var (i,r) in Routes){
            if(r==null||!Valid(i)||r.Level<1||r.Level>30||r.Targets==null||(i<36?r.Targets.Length!=1:r.Targets.Length>5)||
                r.Targets.Distinct().Count()!=r.Targets.Length||r.Targets.Any(j=>!Same(i,j)||j==i))
                throw new InvalidDataException("Nhánh trùng, sai loại hoặc tự chuyển về chính mình.");
        }
        void Visit(int i,HashSet<int> path){
            if(!path.Add(i))throw new InvalidDataException("Có vòng lặp tiến hóa quái.");
            foreach(var j in Routes.TryGetValue(i,out var route)?route.Targets:DefaultTargets(i))Visit(j,path);
            path.Remove(i);
        }
        for(int i=44;i<=102;i++)Visit(i,[]);
    }
    public static int[] DefaultTargets(int i)=>i switch {
        44=>[45],45=>[51],46=>[48,47],49=>[50],53=>[54],54=>[59],55=>[56],56=>[61],57=>[58],
        62=>[63],63=>[64],65=>[66],67=>[68],68=>[85],69=>[70],71=>[72],73=>[74],75=>[76,83],
        76=>[82],77=>[78,79],80=>[81],83=>[84],86=>[87],90=>[91],92=>[93],93=>[94],94=>[95],
        96=>[97,98,99,100,101],_=>[]
    };

    // Two menu epilogues. Keep the original result for sources without a rule.
    // Instructions include R3000 load and branch delay slots.
    public const int MonsterHook=0x14e09c,KnightHook=0x14e838,Code=0x141a8;
    public static readonly uint[] Monster=[
        0x000650c0, // t2 = class * 8
        0x3c0b8001,0x014b5021,0x914b5090,0x908c0009, // threshold, level
        0x11600014,0x3c08800e, // 5 -> 26
        0x018b602b,0x11200002,0x00000000,0x00006021, // bypass requested
        0x914d5091,0x00000000,0x11800002,0x00000000,0x00006821,
        0x25a20001,0xad02c890,0x11a00007,0x250bc871,
        0x914c5092,0x254a0001,0xa16c0000,0x25adffff,0x15a0fffb,0x256b0001,
        0x8d02c890,0x00000000,0x03e00008,0x2442ffff
    ];
    public static readonly uint[] Knight=[
        0x920a0004,0x3c0b8001,0x000a5080,0x014b5021,
        0x914b5100,0x91465102,0x11600015,0x022b602b, // 6 -> 28
        0x15800013,0x3c0d800e,0x914c5101,0x8daec890,
        0x1180000f,0x25adc870, // 12 -> 28
        0x91af0000,0x25ceffff,0x11e6000b,0x25ad0001,
        0x1dc0fffb,0x00000000, // 18 -> 14
        0x03e04021,0x00c02021,0x0c033157,0x02002821,
        0x0100f821,0,0,0,
        0x3c02800e,0x8c42c644,0x08033150,0
    ];
    public Dictionary<int,byte> Compile(byte[] source){
        Validate();
        Dictionary<int,byte> patch=[];
        void Put(int p,byte[] bytes){
            for(int j=0;j<bytes.Length;j++)patch.Add(Disc.At(p,j),bytes[j]);
        }
        void Words(int p,params uint[] w)=>Put(p,w.SelectMany(BitConverter.GetBytes).ToArray());
        if(Routes.Count+Classes.Count==0)return patch;
        if(source.AsSpan(Code,1008).ContainsAnyExcept((byte)0)||source.AsSpan(0x14698,320).ContainsAnyExcept((byte)0))
            throw new InvalidDataException("Vùng dữ liệu mở rộng không trống.");
        foreach(var (id,r) in Routes){
            int pos=id<36?0x100+4*id:0x90+8*id;
            Put(Code+pos,[(byte)r.Level,(byte)r.Targets.Length,..r.Targets.Select(x=>(byte)x)]);
        }
        if(Routes.Keys.Any(i=>i>=44)){
            Words(MonsterHook,0x08005400,0);
            Words(Code,Monster);
        }
        if(Routes.Keys.Any(i=>i<36)){
            Words(KnightHook,0x08005420,0x8fbf0024);
            Words(Code+128,Knight);
        }
        int slot=0;
        foreach(var (id,v) in Classes.OrderBy(x=>x.Key)){
            int start=Disc.At(0xac644,id*48);
            Words(start,(uint)(0x800154f0+20*slot));
            Put(0x14698+20*slot++,Encoding.ASCII.GetBytes(v.Name+"\0"));
            // Preserve slot-specific graphics pointers and profession bookkeeping.
            foreach(int k in Enumerable.Range(4,28))
                patch[Disc.At(start,k)]=source[Disc.At(0xac644,v.Template*48+k)];
            for(int k=0;k<5;k++)patch[Disc.At(0xaf7fc,id*5+k)]=source[Disc.At(0xaf7fc,v.Template*5+k)];
        }
        return patch;
    }
}
