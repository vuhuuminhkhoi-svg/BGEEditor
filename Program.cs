using System.Text.Json;

partial class Editor:Form
{
    readonly string dir;
    readonly byte[] data;
    readonly Table[] tables;
    readonly Dictionary<int,Field> fields=[];
    readonly Dictionary<int,int> edits=[];
    readonly Stack<(int p,int v)> history=[];
    readonly ComboBox category=new(){DropDownStyle=ComboBoxStyle.DropDownList,Width=190};
    readonly TextBox search=new(){PlaceholderText="Tìm tên hoặc ID",Width=160};
    readonly Label note=new(){Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft};
    readonly Label status=new(){AutoSize=true,Padding=new(10,10,0,0)};
    readonly DataGridView grid=new(){Dock=DockStyle.Fill,AllowUserToAddRows=false,AllowUserToDeleteRows=false,
        AllowUserToResizeRows=false,RowHeadersVisible=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor=Color.White,BorderStyle=BorderStyle.None,CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal,
        GridColor=Color.FromArgb(225,232,237),EnableHeadersVisualStyles=false,ColumnHeadersHeight=38,MultiSelect=false};
    Table Current=>tables[category.SelectedIndex];
    bool rendering,busy,dirty;
    int Original(int p)=>overlay.TryGetValue(p,out byte v)?v:Disc.Read(data,p,fields[p].Word);
    int Value(int p)=>edits.GetValueOrDefault(p,Original(p));
    public Editor(string folder){
        dir=folder;
        data=Disc.Load(dir,1);
        var other=Disc.Load(dir,2);
        tables=Disc.Tables(data);
        foreach(var t in tables)
            for(int i=0;i<t.Names.Length;i++)
                foreach(var f in t.Fields){
                    int p=t.Address(i,f);
                    fields.Add(p,f);
                    if(Original(p)!=Disc.Read(other,p,f.Word))throw new InvalidDataException($"Hai đĩa khác nhau tại {p:X}");
                }
        Text="Brigandine GE   /   Mod Editor 1.7.2     •     BGE VH";
        AutoScaleMode=AutoScaleMode.Dpi; AutoScaleDimensions=new SizeF(96,96);
        Font=new Font("Segoe UI",10);
        Size=new Size(1240,760);MinimumSize=new Size(960,540);
        StartPosition=FormStartPosition.CenterScreen;
        BackColor=Color.FromArgb(243,246,249); ForeColor=Color.FromArgb(26,45,65);
        var layout=new TableLayoutPanel{Dock=DockStyle.Fill,RowCount=5,ColumnCount=1,Padding=new(16,12,16,12)};
        foreach(int h in new[]{48,46,42,0,58})layout.RowStyles.Add(h==0?new(SizeType.Percent,100):new(SizeType.Absolute,h));
        layout.ColumnStyles.Add(new(SizeType.Percent,100));
        Controls.Add(layout);
        var top=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,AutoScroll=true};
        var bottom=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,AutoScroll=true,Padding=new(0,7,0,0)};
        layout.Controls.Add(new Label{Text="BRIGANDINE   /   Grand Edition     •     VH",Font=new Font("Segoe UI",16,FontStyle.Bold),Dock=DockStyle.Fill});
        layout.Controls.Add(top);layout.Controls.Add(note);layout.Controls.Add(grid);layout.Controls.Add(bottom);
        Button ActionButton(string title,EventHandler action,bool primary=false){
            var button=new Button{Text=title,AutoSize=true,Height=34,Padding=new(6,1,6,1),FlatStyle=FlatStyle.Flat,
                BackColor=primary?Color.Teal:Color.White,ForeColor=primary?Color.White:ForeColor};
            button.FlatAppearance.BorderSize=0;
            button.Click+=action;return button;
        }
        top.Controls.AddRange([category,search,ActionButton("Passive Manager",(_,_)=>PassiveManager(),true),ActionButton("Skill Editor",(_,_)=>SkillEditor(),true),ActionButton("34 class + hoạt ảnh",(_,_)=>ShowRoster(),true),ActionButton("Gói 5 class",(_,_)=>NewWindow()),ActionButton("Hoàn tác",(_,_)=>Undo()),ActionButton("Khôi phục ô",(_,_)=>{
            if(grid.CurrentCell?.Tag is int p){Change(p,Original(p));Render();}
        }),ActionButton("Đặt lại tất cả",(_,_)=>{if(HasChanges&&Confirm("Xóa mọi thay đổi đang mở?"))Replace(new Mod([],[],[]));})]);
        bottom.Controls.AddRange([ActionButton("Mở mod",(_,_)=>OpenMod()),ActionButton("Lưu mod JSON",(_,_)=>SaveMod()),
            ActionButton("Xuất 2 đĩa BIN/CUE",async (_,_)=>await Export(),true),ActionButton("Evolution / Class Expansion",(_,_)=>Evolution()),status]);
        grid.ColumnHeadersDefaultCellStyle=new(){BackColor=ForeColor,ForeColor=Color.White};
        grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(28,112,128);
        grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(245,249,251);
        grid.RowTemplate.Height=32;
        category.Items.AddRange(tables.Select(t=>t.Name).ToArray());
        category.SelectedIndexChanged+=(_,_)=>{search.Clear();Render();};
        search.TextChanged+=(_,_)=>Render();
        grid.CellEndEdit+=(_,e)=>{
            if(rendering||e.RowIndex<0)return;
            var cell=grid[e.ColumnIndex,e.RowIndex];
            if(cell.Tag is not int p)return;
            var f=fields[p];
            if(int.TryParse(cell.Value?.ToString(),out int v)&&v>=f.Min&&v<=f.Max)Change(p,v);
            else MessageBox.Show($"Nhập số nguyên từ {f.Min} đến {f.Max}.");
            PaintCell(cell,p);
            if(f.Label=="Class ID")grid[2,e.RowIndex].Value=ClassName(Value(p));
        };
        category.SelectedIndex=0;
        FormClosing+=(_,e)=>e.Cancel=busy||(dirty&&!Confirm("Đóng và bỏ phần chưa lưu thành JSON?"));
        KeyPreview=true;
        KeyDown+=(_,e)=>{if(e.Control&&e.KeyCode==Keys.Z&&!grid.IsCurrentCellInEditMode&&!search.Focused){Undo();e.Handled=true;}};
    }
    bool Confirm(string s)=>MessageBox.Show(this,s,Text,MessageBoxButtons.YesNo)==DialogResult.Yes;
    void UpdateCount()=>status.Text=$"{edits.Count} ô đã sửa   •   {routes.Count} nhánh   •   {variants.Count} biến thể";
    void Change(int p,int v,bool remember=true){
        if(Value(p)==v)return;
        if(remember)history.Push((p,Value(p)));
        if(v==Original(p))edits.Remove(p);else edits[p]=v;
        dirty=true;UpdateCount();
    }
    void Undo(){if(history.TryPop(out var item)){Change(item.p,item.v,false);Render();}}
    void PaintCell(DataGridViewCell c,int p){
        c.Value=Value(p).ToString();c.Tag=p;
        c.Style.BackColor=edits.ContainsKey(p)?Color.FromArgb(255,225,156):Color.Empty;
        c.ToolTipText=$"Gốc {Original(p)}   •   {fields[p].Min}–{fields[p].Max}   •   0x{p:X}";
    }
    void Render(){
        rendering=true;
        int row=grid.CurrentCell?.RowIndex??0,col=grid.CurrentCell?.ColumnIndex??0;
        bool same=note.Text==Current.Help;
        grid.Rows.Clear();grid.Columns.Clear();note.Text=Current.Help;
        bool knight=category.SelectedIndex<3;
        void Column(string label,int width,bool locked){
            grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=label,FillWeight=width,ReadOnly=locked,
                SortMode=DataGridViewColumnSortMode.NotSortable,MinimumWidth=55});
        }
        Column("ID",50,true);Column("Tên",155,true);if(knight)Column("Class",135,true);
        foreach(var f in Current.Fields)Column(f.Label,80,false);
        for(int i=0;i<Current.Names.Length;i++){
            string name=category.SelectedIndex is 3 or 4 or 5?ClassName(i+Current.First):Current.Names[i],id=(i+Current.First).ToString();
            if(!name.Contains(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)&&id!=search.Text.Trim())continue;
            int r=grid.Rows.Add(id,name);
            if(knight)grid[2,r].Value=ClassName(Value(Current.Address(i,Current.Fields[0])));
            int j=knight?3:2;
            foreach(var f in Current.Fields)PaintCell(grid[j++,r],Current.Address(i,f));
        }
        if(same&&row<grid.Rows.Count&&col<grid.Columns.Count)grid.CurrentCell=grid[col,row];
        rendering=false;UpdateCount();
    }
    void Replace(Mod m){
        Configure(m);var values=m.Edits;
        edits.Clear();history.Clear();
        foreach(var (p,v) in values)Change(p,v,false);
        dirty=false;Render();
    }
    void OpenMod(){
        using var dlg=new OpenFileDialog{Filter="BGE VH |*.json"};
        if(dlg.ShowDialog()!=DialogResult.OK||dirty&&!Confirm("Thay các chỉnh sửa chưa lưu bằng mod đã chọn?"))return;
        try{
            var m=Mod.Parse(File.ReadAllText(dlg.FileName));var values=m.Edits;
            if(values==null||values.Any(x=>!fields.TryGetValue(x.Key,out var f)||x.Value<f.Min||x.Value>f.Max))throw new InvalidDataException("Mod không hợp lệ.");
            Replace(m);
        }catch(Exception e){MessageBox.Show(e.Message);}
    }
    void SaveMod(){
        using var dlg=new SaveFileDialog{Filter="BGE VH |*.json",FileName="BGE-Mod.json"};
        if(dlg.ShowDialog()!=DialogResult.OK)return;
        try{
            if(!dlg.FileName.EndsWith(".json",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Chỉ lưu file .json");
            File.WriteAllText(dlg.FileName,JsonSerializer.Serialize(Project,new JsonSerializerOptions{WriteIndented=true}));
            dirty=false;status.Text="Đã lưu JSON";
        }catch(Exception e){MessageBox.Show(e.Message);}
    }
    async Task Export(){
        if(!HasChanges){MessageBox.Show("Chưa có chỉnh sửa.");return;}
        using var dlg=new FolderBrowserDialog{Description="Chọn nơi tạo thư mục mới cho 2 đĩa (~1,5 GB)",UseDescriptionForTitle=true};
        if(dlg.ShowDialog()!=DialogResult.OK)return;
        busy=true;Enabled=false;status.Text="Đang kiểm tra và xuất 2 đĩa…";
        try{
            string result=await Task.Run(()=>Disc.Export(dir,dlg.SelectedPath,edits,fields,Project));
            MessageBox.Show($"Đã tạo hai đĩa tại\n{result}\nMở BGE-Mod-Disc1.cue và thử game mới.");
        }catch(Exception e){MessageBox.Show(e.Message);}
        finally{Enabled=true;busy=false;UpdateCount();}
    }
    [STAThread]
    static int Main(string[] args){
        try{
            if(args.Length==2&&args[0]=="--check-card"){
                var card=File.ReadAllBytes(args[1]);
                for(int i=0;i<2;i++){
                    MasteryCard.Validate(card,i);
                    int r=MasteryCard.Index(i,0);
                    Console.WriteLine($"Mastery {(i==0?"A":"B")} OK   Knight 0   Daimyo {MasteryCard.Get(card,r,46)} XP   slots {MasteryCard.Get(card,r,60)}, {MasteryCard.Get(card,r,61)}");
                }
                return 0;
            }
            if(args.Length==2&&args[0]=="--art-sheet"){using var sheet=ArtFrames.Sheet(2);sheet.Save(args[1]);return 0;}
            if(args.Length==2&&args[0]=="--check-skills"){Console.WriteLine($"Skill JSON {Skill.Parse(File.ReadAllText(args[1])).Length} OK");return 0;}
            if(args.Length==2&&args[0]=="--docs"){Docs.Build(args[1]);return 0;}
            if(args.Length==2&&args[0]=="--new-card"){MasteryCard.NewFile(args[1],MasteryCard.Create());return 0;}
            if(args.Length==1&&args[0]=="--ui-test"){ApplicationConfiguration.Initialize();using var app=new Editor(Disc.DefaultDir);app.Smoke();app.PassiveManager(true);return 0;}
            if(args.Length==2&&args[0]=="--skills"){
                ApplicationConfiguration.Initialize();using var app=new Editor(Disc.DefaultDir);app.SkillEditor(true);
                var skills=Skill.Defaults();var json=Skill.Json(skills);
                Console.WriteLine("UI + JSON 80 OK");var arts=app.ArtEditor(Art.Defaults(),true);
                if(args[1]=="quick")return 0;
                var resultPath=Disc.Export(Disc.DefaultDir,args[1],[],[],all:true,expanded:true,skills:skills,arts:arts);
                MasteryCard.NewFile(Path.Combine(resultPath,MasteryCard.Name),MasteryCard.Create());
                File.WriteAllText(Path.Combine(resultPath,"Rise-80.skills.json"),json);File.WriteAllText(Path.Combine(resultPath,"Rise-Arts.json"),Art.Json(arts));Console.WriteLine(resultPath);return 0;
            }
            if(args.Length==2&&args[0]=="--32-test"){Console.WriteLine(Disc.Export(Disc.DefaultDir,args[1],[],[],all:true,expanded:true));return 0;}
            if(args.Length==2&&args[0]=="--all-test"){NewTests.Check(args[1],true);return 0;}
            if(args.Length==2&&args[0]=="--new-test"){NewTests.Check(args[1]);return 0;}
            if(args.Length==2&&args[0]=="--test"){Checks.Run(args[1]);return 0;}
            ApplicationConfiguration.Initialize();
            string folder=Disc.DefaultDir;
            if(!File.Exists(Path.Combine(folder,Disc.FileName(1)))){
                using var pick=new FolderBrowserDialog{Description="Chọn thư mục BIN gốc BGE VH"};
                if(pick.ShowDialog()!=DialogResult.OK)return 0;
                folder=pick.SelectedPath;
            }
            Application.Run(new Editor(folder));return 0;
        }catch(Exception e){if(args.Length>0)Console.Error.WriteLine(e);else MessageBox.Show(e.Message);return 1;}
    }
}
