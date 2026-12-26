using System.Text.Json;

sealed record Skill(int Index,int Id,int Kind,bool Magic,string Name,int MP,int Power,int Extra,int Turns,string Note,string Style,int Color,bool Enabled=true){
    public static string[] Styles=["Royal Guard","Slash","Soul","Storm","Star","Bolt","Arrow","Flame","Heal"];
    public static string[] Colors=["Vàng","Tím","Đỏ","Lam","Lục","Hồng","Trắng","Cam"];
    static readonly ushort[] Ink=[0x137f,0x7815,0x109f,0x7ee5,0x2be9,0x5d5f,0x7fff,0x021f];
    public static Skill[] Defaults(){
        var lines=File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,"Skills.txt"));
        var rows=lines.Select(s=>s.Split('|')).ToArray();
        var group=rows.GroupBy(r=>r[0]).ToDictionary(g=>g.Key,g=>g.Count());
        int last=0,kind=0;
        return rows.Select((r,i)=>{
            int id=int.Parse(r[0]);kind=id==last?kind+1:0;last=id;
            int color=id switch{
                112 or 120 or 122 or 127 or 134 or 143=>0,
                113 or 118 or 130 or 135 or 144 or 145=>1,
                114=>5,126 or 128 or 137 or 138 or 142=>4,
                123 or 136 or 139=>7,125 or 140=>3,_=>i%8
            };
            return new Skill(i,id,kind,group[r[0]]==3,r[1],int.Parse(r[2]),int.Parse(r[3]),int.Parse(r[4]),int.Parse(r[5]),r[6],r[7],color);
        }).ToArray();
    }
    public static void Validate(Skill[] rows){
        var defs=Defaults();
        if(rows.Length!=80||defs.Length!=80||rows.Any(s=>s==null)||rows.Select(s=>s.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=80)
            throw new InvalidDataException("Cần 80 skill, tên riêng biệt.");
        for(int i=0;i<80;i++){
            Skill s=rows[i],d=defs[i];
            if(s.Index!=i||s.Id!=d.Id||s.Kind!=d.Kind||s.Magic!=d.Magic||s.Note!=d.Note||
               string.IsNullOrWhiteSpace(s.Name)||s.Name.Length>31||s.Name.Any(c=>c<32||c>126)||
               s.Color is <0 or >7||!Styles.Contains(s.Style)||s.MP<0||s.MP>(s.Kind==0?0:999)||
               s.Power<1||s.Power>s.MaxPower||s.Extra<0||s.Extra>s.MaxExtra||s.Turns<0||s.Turns>9||
               (d.Turns>0&&s.Turns==0)||(d.Extra==0&&s.Extra!=0)||(d.Turns==0&&s.Turns!=0))
                throw new InvalidDataException($"Kiểm tra skill #{i+1} • {d.Name} • tên ASCII tối đa 31 ký tự và thông số hợp lệ.");
        }
    }
    [System.Text.Json.Serialization.JsonIgnore] public int MaxPower=>Kind==1?999:100;
    [System.Text.Json.Serialization.JsonIgnore] public int MaxExtra=>Kind==1&&Id is 117 or 136?8:100;
    public static string Json(Skill[] rows){Validate(rows);return JsonSerializer.Serialize(rows,new JsonSerializerOptions{WriteIndented=true});}
    public static Skill[] Parse(string content){
        Skill[] rows=JsonSerializer.Deserialize<Skill[]>(content)??[];
        Validate(rows);return rows;
    }
    public string Parameters(){
        string p=Kind==1?(Magic?"Sức phép":"% sát thương"):(Id,Kind) switch{
            (131,0) or (127,0)=>"Số ô (thử nghiệm)",_=>"Tỷ lệ %"};
        string q=(Id,Kind) switch{
            (112 or 120 or 132 or 134 or 135,0) or (114 or 120 or 125 or 139 or 142 or 145,1)=>"Bán kính",
            (117 or 136,1)=>"Số đòn",(141,1)=>"Số mục tiêu",(125 or 142,2)=>"Thêm ô di chuyển",
            (116 or 127 or 131,1)=>"Tầm thử nghiệm",(121 or 132,1)=>"Chiều dài",
            (112 or 119 or 124 or 126 or 128 or 129 or 133 or 137 or 144,1)=>"Xác suất %",
            _=>"Tỷ lệ phụ %"};
        return "Chính • "+p+(DefaultsForExtra()?"     Phụ • "+q:"");
    }
    bool DefaultsForExtra()=>Extra!=0;
    public Sprites32.Frame Frame(int phase){
        int pose=Kind==1?(phase==1?2:1):phase==1?1:0;
        var source=Sprites32.Frames[8*(Id-112)+pose];
        var tex=(byte[])source.Texels.Clone();var pal=(ushort[])source.Palette.Clone();
        pal[14]=Ink[Color];pal[15]=0x7fff;
        // The effect is drawn on the 32x32 square at the feet.
        int wide=source.Width,left=-16-source.X,top=source.Height-32;
        for(int i=0;i<wide*source.Height;i++){
            int shift=4*(i%2),px=(tex[i/2]>>shift)&15;
            if(px>=14)Set(i,13);
        }
        void Set(int i,int v){int k=4*(i%2);tex[i/2]=(byte)((tex[i/2]&~(15<<k))|v<<k);}
        void Dot(double x,double y,int v=14){
            int a=(int)Math.Round(x),b=(int)Math.Round(y);
            if(a<0||a>=32||b<0||b>=32)return;
            a+=left;b+=top;
            if(a>=0&&a<wide&&b>=0&&b<source.Height)Set(a+b*wide,v);
        }
        void Line(double x,double y,double a,double b,int v){
            for(int j=0;j<=32;j++)Dot(x+(a-x)*j/32,y+(b-y)*j/32,v);
        }
        int r=7+4*phase;
        double spin=Index*2.4+phase*.58;
        for(int j=0;j<5+Index%5;j++){
            double a=spin+j*2*Math.PI/(5+Index%5),x=15+r*Math.Cos(a),y=15+r*Math.Sin(a);
            Dot(x,y,15);Dot(x+1,y);Dot(x,y-1);
            switch(Style){
                case "Royal Guard":case "Storm":
                    for(int k=1;k<29;k++)Dot(15+r*Math.Cos(a+k*.025),15+r*Math.Sin(a+k*.025)*(Style=="Storm"?.52:1));
                    break;
                case "Star":Line(x,y,15+4*Math.Cos(a),15+4*Math.Sin(a),14);break;
                case "Soul":Line(x,y,x-4*Math.Cos(a+.7),y-4*Math.Sin(a+.7),14);break;
                case "Flame":Line(x,29,x+2*Math.Sin(a),y,14);Line(x,29,x-1,(y+29)/2,15);break;
                case "Heal":Dot(x-1,y);Dot(x,y+1);Dot(x,y-2);break;
            }
        }
        for(int j=0;j<1+Index%3;j++){
            int x=4+phase*7+j*4;
            if(Style=="Slash"){
                for(int i=0;i<28;i++){double u=x+7-i*i*.022;Dot(u,i+2);Dot(u-1,i+2,15);}
            }else if(Style=="Arrow"){
                int y=8+j*6;Line(x,y,31,y-4,14);Line(x,y,x+5,y-5,15);Line(x,y,x+5,y+3,15);
            }else if(Style=="Bolt"){
                Line(x,0,x-5,13,14);Line(x-5,13,x+5,10,15);Line(x+5,10,x-2,30,14);
            }
        }
        if(Kind==1&&Id is 123 or 124 or 125){
            // Spirit silhouette during the cast. Orochi represents Tiamat.
            var spirit=Sprites32.Frames[8*(Id==123?16:Id==124?17:29)+(phase==1?2:0)];
            for(int y=0;y<16;y++)for(int x=0;x<16;x++){
                int pixel=spirit[x*spirit.Width/16,y*spirit.Height/16];
                if(pixel>0)Dot(x+phase*2,y+2,pixel%3==0?15:14);
            }
        }
        return source with{Palette=pal,Texels=tex};
    }
}
