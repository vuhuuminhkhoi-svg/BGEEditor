using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Text;

// Rebuilds the class and skill catalogue in README.md, with its pictures in docs/img.
// Every number comes from the tables that the exporter writes to disc.
static class Docs {
    const string Start="<!-- catalog:start -->",End="<!-- catalog:end -->";
    // What skills.c does, in Skills.txt order. {p} main value, {q} extra value, {t} turns.
    static readonly string[] Notes=[
        "Bản thân và đồng minh trong {q} ô nhận ít hơn {p}% sát thương",
        "{p}% sát thương hệ Trắng, {q}% gây choáng {t} lượt",
        "Đòn vật lý hút {p}% sát thương gây ra thành HP",
        "{p}% sát thương hệ Đen, tự mất {q}% HP hiện tại",
        "{p}% cơ hội chí mạng (+50% sát thương), +{q} chính xác",
        "{p}% sát thương lên mọi địch trong {q} ô quanh mình",
        "Hạ địch hồi {p}% HP và {q}% MP",
        "{p}% sát thương, mục tiêu nhận thêm {q}% sát thương trong {t} lượt",
        "+{p}% sát thương lên địch không bay",
        "{p}% sát thương, tầm {q} ô",
        "{p}% cơ hội né đòn vật lý, trừ Ultimate",
        "{q} nhát, mỗi nhát {p}%, gộp thành một lần sát thương",
        "+{p}% sát thương khi địch dưới {q}% HP",
        "{p}% sát thương hệ Đen, bỏ qua {q}% DEF, không bị phản công",
        "+{p}% sát thương cho mỗi {q}% HP đã mất",
        "2 đòn, mỗi đòn {p}%, {q}% gây độc {t} lượt",
        "Bản thân và đồng minh trong {q} ô nhận ít hơn {p}% sát thương phép",
        "Phép sức mạnh {p} hệ Trắng, lan {q} ô quanh mục tiêu",
        "Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: hồi {p}% HP, giải độc và choáng, giảm {q}% sát thương nhận trong {t} lượt",
        "Nếu chưa di chuyển: +{p} chính xác, {q}% chí mạng (+50% sát thương)",
        "{p}% sát thương, xuyên đường thẳng {q} ô",
        "+{p}% sát thương cho mỗi ô đã đi, tối đa +{q}%",
        "{p}% sát thương hệ Trắng, thêm {q}% lên địch hệ Đen",
        "Quái dưới quyền +{p}% công",
        "Phép sức mạnh {p} hệ Lửa lên một mục tiêu",
        "Một quái đồng minh trong 3 ô: +{p}% công, giảm {q}% sát thương nhận trong {t} lượt",
        "Quái dưới quyền hồi {p}% HP mỗi lượt",
        "Phép sức mạnh {p}, lan 1 ô quanh mục tiêu, {q}% gây choáng {t} lượt",
        "Chọn quái đồng minh trong 2 ô, tác dụng lên quái trong 2 ô quanh đó: +{p}% công, giảm {q}% sát thương nhận trong {t} lượt",
        "Quái dưới quyền +{p}% công, giảm {p}% sát thương nhận, hồi {q}% HP mỗi lượt",
        "Phép sức mạnh {p} hệ Đen và Nước, lan {q} ô quanh mục tiêu",
        "Chọn quái đồng minh trong 3 ô, tác dụng lên quái trong 3 ô quanh đó: +{p}% công, giảm {p}% sát thương nhận, +{q} MOVE trong {t} lượt",
        "+{p}% sát thương lên địch có trạng thái xấu hoặc đang bị suy yếu",
        "{p}% sát thương, {q}% gây độc {t} lượt",
        "Sau khi đánh trúng +{p} MOVE đến lượt kế tiếp",
        "{p}% sát thương hệ Trắng, tầm {q} ô",
        "Giảm {p}% sát thương vật lý nhận vào",
        "{p}% sát thương, {q}% gây độc {t} lượt",
        "+{p}% sát thương khi dưới {q}% HP",
        "{p}% sát thương lên mọi địch trong 1 ô quanh mình, {q}% gây choáng {t} lượt",
        "Phản lại {p}% sát thương phép, không hạ gục kẻ đánh",
        "Phép sức mạnh {p} hệ Đen lên một mục tiêu",
        "Một địch trong 3 ô giảm {p}% công, bản thân +{q}% công trong {t} lượt",
        "+{p} tầm đánh, +{q} chính xác",
        "{p}% sát thương, tầm {q} ô, lan 1 ô quanh mục tiêu",
        "Bản thân và đồng minh trong {q} ô +{p}% công",
        "{p}% sát thương, xuyên đường thẳng {q} ô",
        "Đòn vật lý có {p}% cơ hội gây thêm {q}% sát thương",
        "2 luồng, mỗi luồng {p}%, {q}% gây độc {t} lượt",
        "Bản thân và đồng minh trong {q} ô hồi {p}% HP mỗi lượt",
        "Phép sức mạnh {p} hệ Trắng lên một mục tiêu",
        "Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: giải độc và choáng, giảm {p}% sát thương phép trong {t} lượt",
        "Địch trong {q} ô giảm {p}% công",
        "Phép sức mạnh {p} hệ Đen lên một mục tiêu",
        "Một địch trong 3 ô giảm {p}% công và nhận thêm {p}% sát thương trong {t} lượt",
        "+{p}% sát thương lên địch trúng độc hoặc choáng",
        "{q} lần cắn, mỗi lần {p}%, hệ Lửa và Đen",
        "Kẻ đánh kề bên có {p}% bị độc {t} lượt",
        "{p}% sát thương, {q}% gây độc {t} lượt, độc này trừ thêm 10% HP tối đa mỗi lượt",
        "Không di chuyển thì hồi {p}% HP mỗi lượt",
        "{p}% sát thương, hút {q}% thành HP",
        "Hồi sinh với {p}% HP, một lần mỗi trận",
        "Phép sức mạnh {p} hệ Lửa, lan {q} ô quanh mục tiêu",
        "Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: hồi {p}% HP, +{q}% công trong {t} lượt",
        "Giảm {p}% MP của skill class",
        "Phép sức mạnh {p}, tự chọn hệ có lợi nhất với mục tiêu",
        "Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: giảm {p}% sát thương phép trong {t} lượt",
        "Hồi {p}% HP mỗi lượt",
        "{p}% sát thương lên tối đa {q} địch: mục tiêu chính và địch trong 2 ô quanh mình",
        "Hồi {p}% MP mỗi lượt",
        "Phép sức mạnh {p} hệ Lục, lan {q} ô quanh mục tiêu",
        "Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: +{p}% AGI, +{q} MOVE trong {t} lượt",
        "Giảm {p}% mọi sát thương nhận vào",
        "Phép sức mạnh {p} hệ Trắng và Lục lên một mục tiêu",
        "Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: giảm {p}% sát thương nhận trong {t} lượt",
        "Địch đánh vào mình giảm {p} chính xác, {q}% chí mạng (+50% sát thương)",
        "{p}% sát thương hệ Đen, {q}% làm địch giảm 25 chính xác trong {t} lượt",
        "Hạ địch hồi {p}% HP và {q}% MP",
        "Phép sức mạnh {p} hệ Đen, lan {q} ô quanh mục tiêu",
        "Một địch trong 3 ô nhận thêm {p}% sát thương trong {t} lượt"];
    static readonly string[] Styles=["Holy","Dark","Flame","Frost","Thunder","Blade","Star","Life"];
    static readonly string[] Files=["holy","dark","flame","frost","thunder","blade","star","life"];

    static Bitmap Strip(int count,int side,Color back,Action<Graphics,int,Rectangle> paint,int high=0){
        if(high==0)high=side;
        Bitmap bmp=new(count*side,high,PixelFormat.Format32bppArgb);
        using var g=Graphics.FromImage(bmp);
        g.Clear(back);g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
        for(int i=0;i<count;i++)paint(g,i,new(i*side,0,side,high));
        return bmp;
    }
    static void Sprite(Graphics g,Sprites32.Frame f,Rectangle r,int scale){using var b=f.Cell(r.Width/scale,r.Height/scale);g.DrawImage(b,r,0,0,b.Width,b.Height,GraphicsUnit.Pixel);}
    static void Save(string path,Bitmap bmp){using(bmp)bmp.Save(path,ImageFormat.Png);}

    static void Pictures(string dir,Skill[] skills){
        Directory.CreateDirectory(dir);
        var night=Color.FromArgb(24,34,48);
        int[] poses=[1,2,3,5,7];
        for(int i=0;i<34;i++){
            int n=i;
            Save(Path.Combine(dir,$"class-{112+i}.png"),Strip(1,160,Color.Transparent,(g,_,r)=>Sprite(g,Sprites32.Frames[8*n],r,4)));
            Save(Path.Combine(dir,$"class-{112+i}-poses.png"),Strip(5,112,Color.Transparent,(g,k,r)=>Sprite(g,Sprites32.Frames[8*n+poses[k]],r,2),88));
        }
        foreach(var s in skills)Save(Path.Combine(dir,$"skill-{s.Id}-{s.Kind}.png"),Strip(3,112,night,(g,k,r)=>Sprite(g,s.Frame(k),r,2),88));
        for(int s=0;s<8;s++){
            int n=s;
            Save(Path.Combine(dir,$"unique-{Files[s]}.png"),Strip(3,64,night,(g,k,r)=>ArtFrames.Draw(g,n,6+k,r)));
            Save(Path.Combine(dir,$"unique-{Files[s]}-icon.png"),Strip(1,64,night,(g,_,r)=>ArtFrames.Draw(g,n,7,r)));
            Save(Path.Combine(dir,$"ultimate-{Files[s]}-icon.png"),Strip(1,64,night,(g,_,r)=>ArtFrames.Draw(g,n,2,r)));
            Save(Path.Combine(dir,$"ultimate-{Files[s]}.png"),Strip(6,64,night,(g,k,r)=>ArtFrames.Draw(g,n,k,r)));
        }
    }
    // GitHub shrinks table images to fit, so the header keeps the picture column open.
    static readonly string Wide=string.Concat(Enumerable.Repeat("&nbsp;",16));
    static string Img(string file,string alt,int width)=>$"<img src=\"docs/img/{file}.png\" alt=\"{alt}\" width=\"{width}\">";
    static string Note(Skill s)=>Notes[s.Index].Replace("{p}",$"{s.Power}").Replace("{q}",$"{s.Extra}").Replace("{t}",$"{s.Turns}");
    static string Effect(Art a)=>a.Describe().Replace("  •  ","; ");

    static string Catalog(Table[] tables,Skill[] skills,Art[] arts){
        var knights=tables[0].Names;var stats=tables[3];
        byte[] disc=Disc.Load(Disc.DefaultDir,1);
        string Class(int id)=>id<112?stats.Names[id]:Independent.Names[id-112];
        int Stat(int id,int field)=>Disc.Read(disc,stats.Address(id,stats.Fields[field]),false);
        StringBuilder s=new();
        void L(string text="")=>s.Append(text).Append('\n');
        L(Start);
        L("<!-- Tự tạo bằng BGEEditor.dll --docs. Sửa dữ liệu nguồn rồi chạy lại, không sửa tay phần này. -->");
        L();L("## Class và skill mới");L();
        L("Số liệu là giá trị mặc định, có thể đổi trong Skill Editor. Hình được dựng từ đúng khung hình trong mod.");L();
        L("- **Đòn vật lý** ghi % so với đòn đánh thường. **Phép** gây sát thương gốc bằng sức mạnh + INT người dùng − nửa INT mục tiêu, tầm ít nhất 3 ô.");
        L("- **Nội tại** tự kích hoạt. **Active** và **Support** chọn trong lệnh tấn công, tốn MP. Đòn lan của skill class gây đủ sát thương lên mọi mục tiêu.");
        L("- Chỉ số class lấy theo class mẫu, riêng DEF cộng 10. Di chuyển là giá trị lưu trong dữ liệu game. Class mới cũng giữ kỹ năng gốc của class mẫu.");
        L("- **Kế thừa**: đạt 300 XP với class đó thì mang nội tại này sang class khác. Mở ô ở cấp 10 và 20.");L();
        void Classes(int from,int to){
            L("| | Class | Lên từ | Cấp |");L("|---|---|---|---|");
            for(int i=from;i<to;i++)L($"| {Img($"class-{112+i}",Independent.Names[i],48)} | [{Independent.Names[i]}](#{Independent.Names[i].ToLower().Replace(' ','-')}) | {From(i)} | {FullRoster.Level(i)} |");
            L();
            for(int i=from;i<to;i++){
                int id=112+i,t=Independent.Templates[i];string name=Independent.Names[i];
                L($"#### {name}");L();
                L($"{Img($"class-{id}",name,96)} {Img($"class-{id}-poses",$"{name}: lấy đà, ra đòn, bước, trúng đòn, gục",560)}");L();
                var next=Enumerable.Range(0,34).Where(j=>FullRoster.Parents[j]==id).Select(j=>$"{Independent.Names[j]} (cấp {FullRoster.Level(j)})").ToArray();
                L($"ID {id} · lên từ **{From(i)}** ở cấp **{FullRoster.Level(i)}** · {(next.Length>0?"lên tiếp "+string.Join(", ",next):"class cuối")}  ");
                L($"Di chuyển {Stat(t,0)} · DEF {Math.Min(255,Stat(t,1)+10)} · HP +{Stat(t,2)} · MP +{Stat(t,3)} · mẫu {Class(t)}"+(i<16?"  ":""));
                if(i<16)L($"Kế thừa: {MasteryCard.Effects[i]}");
                L();
                L($"| Hiệu&nbsp;ứng{Wide} | Skill | Loại | MP | Tác dụng |");L("|---|---|---|---|---|");
                foreach(var k in skills.Where(k=>k.Id==id))
                    L($"| {Img($"skill-{id}-{k.Kind}",k.Name,168)} | **{k.Name}** | {(k.Kind==0?"Nội tại":k.Kind==2?"Support":k.Magic?"Active, phép":"Active, vật lý")} | {(k.Kind==0?"–":k.MP)} | {Note(k)} |");
                var top=arts.FirstOrDefault(a=>a.Monster&&a.Owner==id);
                if(top!=null)L($"| {Img("ultimate-"+Files[top.Style],top.Name,144)} | **{top.Name}** | Ultimate | 100% gauge | {Effect(top)} |");
                L();
            }
        }
        string From(int i)=>i==28?string.Join(", ",new[]{97,98,99,100,101}.Select(Class)):Class(FullRoster.Parents[i]);
        L("### Class tướng");L();L("16 class. Đây là class của Rune Knight nên có thêm Unique, Ultimate và Class Mastery của tướng.");L();Classes(0,16);
        L("### Class quái");L();L("18 class. Quái ở class cuối của nhánh có Ultimate riêng, không có Unique.");L();Classes(16,34);

        L("### Nội tại ẩn");L();L("Đạt 300 XP ở cả hai class để mở. Mỗi nội tại dùng một ô kế thừa.");L();
        L("| Nội tại | Cặp class | Tác dụng |");L("|---|---|---|");
        for(int i=0;i<7;i++){
            string Job(int c)=>c<44?Class(c):Class(c+68);
            L($"| **{MasteryCard.Hidden[i]}** | {Job(MasteryCard.Pairs[i].a)} + {Job(MasteryCard.Pairs[i].b)} | {MasteryCard.Effects[16+i]} |");
        }
        L();L("### Unique và Ultimate của tướng");L();
        L("Mỗi Rune Knight có một Unique (tốn MP) và một Ultimate (tốn 100% Rune Gauge), giữ nguyên khi chuyển class. Sáu vị vua dùng Ultimate từ đầu, tướng khác cần cấp 10. Đòn lan gây 75% sát thương lên mục tiêu phụ. Ultimate không trượt.");L();
        L("261 kỹ năng dùng chung tám kiểu hiệu ứng, nên hình trong bảng là hình của kiểu mà kỹ năng đó dùng.");L();
        L("| Kiểu | Unique | Ultimate |");L("|---|---|---|");
        for(int k=0;k<8;k++)L($"| {Styles[k]} | {Img("unique-"+Files[k],Styles[k]+" Unique",192)} | {Img("ultimate-"+Files[k],Styles[k]+" Ultimate",384)} |");
        L();
        void Fold(string title,Action body){L("<details>");L($"<summary><b>{title}</b></summary>");L();body();L();L("</details>");L();}
        void Heroes(int from,int to){
            L("| Tướng | Hiệu&nbsp;ứng | Kỹ năng | MP | Tác dụng |");L("|---|---|---|---|---|");
            for(int i=from;i<to;i++)foreach(var a in arts.Where(a=>!a.Monster&&a.Owner==i))
                L($"| {(a.Ultimate?"":$"**{knights[i]}**")} | {Img((a.Ultimate?"ultimate-":"unique-")+Files[a.Style]+"-icon",Styles[a.Style],64)} | {(a.Ultimate?"Ultimate":"Unique")}: **{a.Name}** | {(a.Ultimate?"–":a.MP)} | {Effect(a)} |");
        }
        Fold("Sáu vị vua",()=>Heroes(0,6));
        for(int i=6;i<114;i+=18){int a=i,b=i+18;Fold($"Tướng {a}–{b-1}: {knights[a]} đến {knights[b-1]}",()=>Heroes(a,b));}
        L("### Ultimate của quái class gốc");L();L("Quái class cuối có sẵn trong game gốc. Ultimate của quái class mới nằm trong bảng của từng class ở trên.");L();
        Fold("Xem danh sách",()=>{
            L("| Class | Hiệu&nbsp;ứng | Ultimate | Tác dụng |");L("|---|---|---|---|");
            foreach(var a in arts.Where(a=>a.Monster&&a.Owner<112))L($"| **{Class(a.Owner)}** | {Img("ultimate-"+Files[a.Style]+"-icon",Styles[a.Style],64)} | **{a.Name}** | {Effect(a)} |");
        });
        s.Append(End);
        return s.ToString();
    }
    public static void Build(string repo){
        string path=Path.Combine(repo,"README.md");
        string text=File.ReadAllText(path).Replace("\r\n","\n");
        int a=text.IndexOf(Start),b=text.IndexOf(End);
        if(a<0||b<a)throw new InvalidDataException("README.md thiếu dấu catalog:start / catalog:end.");
        var skills=Skill.Defaults();
        if(Notes.Length!=skills.Length||skills.Any(k=>Notes[k.Index].Contains("{q}")!=(k.Extra!=0)||Notes[k.Index].Contains("{t}")!=(k.Turns!=0)))
            throw new InvalidDataException("Mô tả không khớp Skills.txt: "+string.Join(", ",skills.Where(k=>Notes[k.Index].Contains("{q}")!=(k.Extra!=0)||Notes[k.Index].Contains("{t}")!=(k.Turns!=0)).Select(k=>k.Name)));
        string catalog=Catalog(Disc.Tables(Disc.Load(Disc.DefaultDir,1)),skills,Art.Defaults());
        Pictures(Path.Combine(repo,"docs","img"),skills);
        File.WriteAllText(path,text[..a]+catalog+text[(b+End.Length)..]);
        Console.WriteLine($"README {catalog.Length} chars, {Directory.GetFiles(Path.Combine(repo,"docs","img")).Length} pictures");
    }
}
