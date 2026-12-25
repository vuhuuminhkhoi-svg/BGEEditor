using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;

enum ArtKind { VậtLý, Phép, HỗTrợ, SuyYếu }
enum ArtShape { MộtMụcTiêu, QuanhMụcTiêu, QuanhNgườiDùng, ĐườngThẳng }
enum ArtElement { Không, Trắng, Đen, Lửa, Nước, Lục }

// One Unique or Ultimate. Owner is a Rune Knight ID 0..113, or a monster class ID.
sealed class Art {
    const string A="1  Chung",B="2  Tác dụng lên địch",C="3  Tác dụng lên đồng minh";
    [Browsable(false)] public int Owner{get;set;}
    [Browsable(false)] public bool Monster{get;set;}
    [Browsable(false)] public bool Ultimate{get;set;}
    [Category(A),DisplayName("Bật")] public bool Enabled{get;set;}=true;
    [Category(A),DisplayName("Tên ASCII"),Description("Từ 1 đến 22 ký tự ASCII.")] public string Name{get;set;}="";
    [Category(A),DisplayName("Loại")] public ArtKind Kind{get;set;}
    [Category(A),DisplayName("MP"),Description("Ultimate dùng Rune Gauge nên MP luôn là 0.")] public int MP{get;set;}
    [Category(A),DisplayName("Sức mạnh"),Description("Vật lý: % sát thương. Phép: sức phép. Tối đa 500.")] public int Power{get;set;}
    [Category(A),DisplayName("Tầm")] public int Range{get;set;}=1;
    [Category(A),DisplayName("Vùng")] public ArtShape Shape{get;set;}
    [Category(A),DisplayName("Bán kính")] public int Radius{get;set;}
    [Category(A),DisplayName("Hệ")] public ArtElement Element{get;set;}
    [Category(A),DisplayName("Số lượt")] public int Turns{get;set;}
    [Category(A),DisplayName("Kiểu hoạt ảnh"),Description("0 Thánh, 1 Bóng tối, 2 Lửa, 3 Băng, 4 Sét, 5 Kiếm, 6 Sao, 7 Sinh khí.")] public int Style{get;set;}
    [Category(B),DisplayName("Choáng %")] public int Stun{get;set;}
    [Category(B),DisplayName("Độc %")] public int Poison{get;set;}
    [Category(B),DisplayName("Giảm công %")] public int Weak{get;set;}
    [Category(B),DisplayName("Tăng sát thương nhận %")] public int Vuln{get;set;}
    [Category(B),DisplayName("Giảm chính xác")] public int Blind{get;set;}
    [Category(B),DisplayName("Đốt MP %")] public int Burn{get;set;}
    [Category(B),DisplayName("Hút máu %")] public int Drain{get;set;}
    [Category(B),DisplayName("Chí mạng %")] public int Crit{get;set;}
    [Category(B),DisplayName("Xuyên DEF %")] public int Pierce{get;set;}
    [Category(B),DisplayName("Kết liễu %"),Description("Cộng thêm khi địch dưới 30% HP.")] public int Exec{get;set;}
    [Category(B),DisplayName("Xóa buff địch")] public bool Dispel{get;set;}
    [Category(B),DisplayName("Không bị phản công")] public bool NoCounter{get;set;}
    [Category(C),DisplayName("Tăng công %")] public int Atk{get;set;}
    [Category(C),DisplayName("Giảm sát thương nhận %")] public int Def{get;set;}
    [Category(C),DisplayName("Giảm sát thương phép %")] public int Ward{get;set;}
    [Category(C),DisplayName("Tăng AGI %")] public int Agi{get;set;}
    [Category(C),DisplayName("Hồi HP %")] public int Heal{get;set;}
    [Category(C),DisplayName("Hồi MP %")] public int Mana{get;set;}
    [Category(C),DisplayName("Thêm MOVE")] public int Step{get;set;}
    [Category(C),DisplayName("Giải độc và choáng")] public bool Cure{get;set;}

    public const int Knights=114,Kings=6,Size=56;
    [Browsable(false),JsonIgnore] public bool Damage=>Kind is ArtKind.VậtLý or ArtKind.Phép;
    [Browsable(false),JsonIgnore] public bool Blesses=>Cure||Atk+Def+Ward+Agi+Heal+Mana+Step>0;
    [Browsable(false),JsonIgnore] public bool Timed=>Stun+Poison+Weak+Vuln+Blind+Atk+Def+Ward+Agi+Step>0;
    // Record number in the disc table. Monster ultimates follow the knights.
    public static int Slot(Art a,IReadOnlyList<int> monsters)=>a.Monster?2*Knights+monsters.ToList().IndexOf(a.Owner):a.Owner+(a.Ultimate?Knights:0);

    // Balance points. Power is weighed by area, every rider has a fixed price.
    double Area()=>Shape switch{
        ArtShape.QuanhMụcTiêu=>Radius switch{0=>0,1=>.5,2=>.9,_=>1.2},
        ArtShape.QuanhNgườiDùng=>Radius switch{0=>0,1=>.35,2=>.75,_=>1},
        ArtShape.ĐườngThẳng=>.05+.1*Radius,_=>0};
    double AllySide()=>Atk+Def+Ward*.6+Agi*.4+Heal*1.4+Mana*1.6+Step*15+(Cure?10:0);
    double EnemySide()=>Stun*.9+Poison*.4+(Weak+Vuln)*.6+Blind*.5+Burn*.5+(Dispel?15:0);
    double Riders()=>AllySide()+EnemySide()+Drain*.6+Crit*.5+Pierce*.3+Exec*.4+(NoCounter?10:0)+(Range-1)*6;
    public double Points()=>Kind switch{
        ArtKind.HỗTrợ=>AllySide()*(1+.5*Radius)*1.3+Range*4+75,
        ArtKind.SuyYếu=>EnemySide()*(1+.5*Radius)*2.4+Range*4+75,
        _=>Power*(1+Area())*(Kind==ArtKind.Phép?1.1:1)+Riders()};
    public static double Target(Art a)=>a.Monster?330:a.Owner<Kings?390:320;
    void Balance(){
        if(!Ultimate)MP=Math.Clamp((int)Math.Round((Points()-90)/1.8/5)*5,15,120);
        else if(Damage)Power=Math.Clamp((int)Math.Round((Target(this)-Riders())/(1+Area())/(Kind==ArtKind.Phép?1.1:1)/5)*5,130,330);
    }
    static Art Read(int owner,bool monster,bool ultimate,string name,string spec){
        var a=new Art{Owner=owner,Monster=monster,Ultimate=ultimate,Name=name};
        var words=spec.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        a.Kind=words[0][0] switch{'P'=>ArtKind.VậtLý,'M'=>ArtKind.Phép,'S'=>ArtKind.HỗTrợ,'C'=>ArtKind.SuyYếu,_=>throw new InvalidDataException(spec)};
        if(words[0].Length>1)a.Power=int.Parse(words[0][1..]);
        foreach(string w in words.Skip(1)){
            int cut=w.TakeWhile(char.IsLetter).Count(),v=cut<w.Length?int.Parse(w[cut..]):0;
            switch(w[..cut]){
                case "white":a.Element=ArtElement.Trắng;break;case "black":a.Element=ArtElement.Đen;break;
                case "fire":a.Element=ArtElement.Lửa;break;case "water":a.Element=ArtElement.Nước;break;case "green":a.Element=ArtElement.Lục;break;
                case "r":a.Range=v;break;case "d":a.Turns=v;break;
                case "t":a.Shape=ArtShape.QuanhMụcTiêu;a.Radius=v;break;
                case "a":a.Shape=ArtShape.QuanhNgườiDùng;a.Radius=v;break;
                case "l":a.Shape=ArtShape.ĐườngThẳng;a.Radius=v;break;
                case "stun":a.Stun=v;break;case "poison":a.Poison=v;break;case "weak":a.Weak=v;break;case "vuln":a.Vuln=v;break;
                case "blind":a.Blind=v;break;case "burn":a.Burn=v;break;case "drain":a.Drain=v;break;case "crit":a.Crit=v;break;
                case "pierce":a.Pierce=v;break;case "exec":a.Exec=v;break;case "dispel":a.Dispel=true;break;case "nocounter":a.NoCounter=true;break;
                case "atk":a.Atk=v;break;case "def":a.Def=v;break;case "ward":a.Ward=v;break;case "agi":a.Agi=v;break;
                case "heal":a.Heal=v;break;case "mana":a.Mana=v;break;case "step":a.Step=v;break;case "cure":a.Cure=true;break;
                default:throw new InvalidDataException($"{name}: {w}");
            }
        }
        if(a.Timed&&a.Turns==0)a.Turns=1;
        a.Style=a.Kind==ArtKind.HỗTrợ?7:a.Element!=ArtElement.Không?(int)a.Element-1:a.Kind==ArtKind.VậtLý?5:a.Kind==ArtKind.SuyYếu?1:6;
        a.Balance();return a;
    }
    public static Art[] Defaults(){
        List<Art> unique=[],top=[],monsters=[];
        foreach(string line in File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Arts.txt"))){
            var p=line.Split('|');bool monster=p[0][0]=='M';int id=int.Parse(monster?p[0][1..]:p[0]);
            if(!monster)unique.Add(Read(id,false,false,p[1],p[2]));
            if(p.Length>4)(monster?monsters:top).Add(Read(id,monster,true,p[3],p[4]));
        }
        return [..unique,..top,..monsters];
    }
    public static void Validate(Art[] rows){
        var defs=Defaults();
        if(rows.Length!=defs.Length||rows.Any(a=>a==null))throw new InvalidDataException($"Cần đủ {defs.Length} kỹ năng.");
        for(int i=0;i<rows.Length;i++){
            Art a=rows[i],d=defs[i];
            void Need(bool good,string why){if(!good)throw new InvalidDataException($"{a.Name} ({(a.Monster?"quái":"tướng")} {a.Owner}): {why}");}
            if(a.Owner!=d.Owner||a.Monster!=d.Monster||a.Ultimate!=d.Ultimate)throw new InvalidDataException("Thứ tự kỹ năng trong JSON không đúng.");
            Need(!string.IsNullOrWhiteSpace(a.Name)&&a.Name.Length<=22&&a.Name.All(c=>c is >=' ' and <='~'),"tên cần 1–22 ký tự ASCII.");
            Need(Enum.IsDefined(a.Kind)&&Enum.IsDefined(a.Shape)&&Enum.IsDefined(a.Element)&&a.Style is >=0 and <=7,"sai loại, vùng, hệ hoặc hoạt ảnh.");
            Need(a.Ultimate?a.MP==0:a.MP is >=0 and <=999,"MP từ 0 đến 999, Ultimate dùng 0.");
            Need(a.Damage?a.Power is >=1 and <=500:a.Power==0,"sức mạnh 1–500, hỗ trợ và suy yếu dùng 0.");
            Need(a.Range is >=1 and <=8,"tầm 1–8.");
            Need(a.Shape==ArtShape.MộtMụcTiêu?a.Radius==0:a.Radius is >=1 and <=4,"bán kính 1–4, một mục tiêu dùng 0.");
            Need(a.Damage||a.Shape is ArtShape.MộtMụcTiêu or ArtShape.QuanhMụcTiêu,"hỗ trợ và suy yếu chỉ dùng vùng quanh mục tiêu.");
            Need(a.Turns is >=0 and <=9&&(!a.Timed||a.Turns>0),"cần 1–9 lượt cho hiệu ứng kéo dài.");
            Need(new[]{a.Stun,a.Poison,a.Weak,a.Vuln,a.Blind,a.Burn,a.Drain,a.Crit,a.Pierce,a.Exec,a.Atk,a.Def,a.Ward,a.Agi,a.Heal,a.Mana}.All(v=>v is >=0 and <=100)&&a.Step is >=0 and <=3,"tỷ lệ 0–100, MOVE 0–3.");
            Need(a.Stun==0||a.Poison==0||a.Stun==a.Poison,"choáng và độc dùng chung một xác suất.");
            Need(a.Kind!=ArtKind.HỗTrợ||a.Blesses&&a.EnemySide()==0,"hỗ trợ cần tác dụng lên đồng minh.");
            Need(a.Kind!=ArtKind.SuyYếu||a.EnemySide()>0&&!a.Blesses,"suy yếu cần tác dụng lên địch.");
        }
        foreach(var g in rows.GroupBy(a=>a.Name,StringComparer.OrdinalIgnoreCase))if(g.Count()>1)throw new InvalidDataException("Trùng tên "+g.Key);
    }
    static readonly JsonSerializerOptions Options=new(){WriteIndented=true,Converters={new JsonStringEnumConverter()},Encoder=System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping};
    public static string Json(Art[] rows){Validate(rows);return JsonSerializer.Serialize(rows,Options);}
    public static Art[] Parse(string json){var rows=JsonSerializer.Deserialize<Art[]>(json,Options)??[];Validate(rows);return rows;}
    public Art Copy()=>(Art)MemberwiseClone();

    public byte[] Pack(){
        byte[] b=new byte[Size];
        b[0]=(byte)MP;b[1]=(byte)(MP>>8);b[2]=(byte)Power;b[3]=(byte)(Power>>8);
        int ops=(Stun>0?1:0)|(Poison>0?2:0)|(Cure?4:0)|(NoCounter?8:0)|(Dispel?16:0);
        int[] rest=[(int)Kind,Enabled?1:0,Range,(int)Shape,Radius,(int)Element,Math.Max(Stun,Poison),Turns,ops,0,Drain,Crit,
            Atk,Def,Ward,Agi,Heal,Mana,Step,Weak,Vuln,Blind,Burn,Pierce,Exec,Style];
        for(int i=0;i<rest.Length;i++)b[4+i]=(byte)rest[i];
        System.Text.Encoding.ASCII.GetBytes(Name).CopyTo(b,32);
        return b;
    }
    public static void Write(byte[] ext,int at,Art[] rows){
        Validate(rows);
        var monsters=rows.Where(a=>a.Monster).Select(a=>a.Owner).ToList();
        for(int i=0;i<monsters.Count;i++)ext[at+monsters[i]]=(byte)(i+1);
        foreach(var a in rows)a.Pack().CopyTo(ext,at+256+Size*Slot(a,monsters));
    }
    public string Describe(){
        List<string> s=[];
        s.Add(Kind switch{ArtKind.VậtLý=>$"{Power}% sát thương vật lý",ArtKind.Phép=>$"Phép sức mạnh {Power}",ArtKind.HỗTrợ=>"Hỗ trợ đồng minh",_=>"Làm suy yếu địch"}+(Element==ArtElement.Không?"":$" hệ {Element}"));
        s.Add($"tầm {Range}"+(Shape==ArtShape.MộtMụcTiêu?"":Shape==ArtShape.QuanhMụcTiêu?$", lan {Radius} ô quanh mục tiêu":Shape==ArtShape.QuanhNgườiDùng?$", lan {Radius} ô quanh người dùng":$", xuyên thẳng {Radius} ô"));
        void Add(int v,string text){if(v>0)s.Add(string.Format(text,v));}
        Add(Stun,"{0}% choáng");Add(Poison,"{0}% độc");Add(Weak,"giảm {0}% công địch");Add(Vuln,"địch nhận thêm {0}% sát thương");Add(Blind,"giảm {0} chính xác");
        Add(Burn,"đốt {0}% MP");Add(Drain,"hút {0}% máu");Add(Crit,"chí mạng +{0}%");Add(Pierce,"xuyên {0}% DEF");Add(Exec,"+{0}% lên địch dưới 30% HP");
        if(Dispel)s.Add("xóa buff");if(NoCounter)s.Add("không bị phản công");
        string who=Damage&&Blesses?"đồng minh trong 2 ô ":"";
        Add(Atk,who+"tăng {0}% công");Add(Def,who+"giảm {0}% sát thương nhận");Add(Ward,who+"giảm {0}% sát thương phép nhận");Add(Agi,who+"tăng {0}% AGI");
        Add(Heal,who+"hồi {0}% HP");Add(Mana,who+"hồi {0}% MP");Add(Step,who+"+{0} MOVE");if(Cure)s.Add(who+"giải độc, choáng và suy yếu");
        if(Timed)s.Add($"{Turns} lượt");
        return string.Join("  •  ",s);
    }
}
