partial class Editor {
    Dictionary<int,Route> routes=[];
    Dictionary<int,Variant> variants=[];
    Dictionary<int,byte> overlay=[];
    Mod Project=>new(edits,routes,variants);
    bool HasChanges=>edits.Count+routes.Count+variants.Count>0;
    string ClassName(int id)=>variants.TryGetValue(id,out var v)?v.Name:tables[3].Names[id];
    void Configure(Mod m){
        overlay=m.Compile(data);
        routes=m.Routes;variants=m.Classes;
        history.Clear();
    }
    void Evolution(){
        using var win=new Form{Text="Evolution Editor  /  Class Expansion   •   Thử nghiệm",Size=new(1000,720),
            StartPosition=FormStartPosition.CenterParent,Font=Font,AutoScaleMode=AutoScaleMode.Dpi,AutoScaleDimensions=new(96,96),AutoScroll=true};
        T Add<T>(T c,int x,int y,int w,int h) where T:Control{
            c.SetBounds(x,y,w,h);win.Controls.Add(c);return c;
        }
        void LabelAt(string s,int y)=>Add(new Label{Text=s},338,y,600,30);
        void ButtonAt(string s,int x,int y,int w,Action act){
            var btn=Add(new Button{Text=s},x,y,w,38);
            btn.Click+=(_,_)=>{try{act();}catch(Exception ex){MessageBox.Show(win,ex.Message);}};
        }
        var ids=Enumerable.Range(0,103).Where(Mod.Valid).ToArray();
        var list=Add(new ListBox{IntegralHeight=false},16,48,300,558);
        Add(new Label{Text="Class nguồn    •    + nhánh    ◆ biến thể"},16,16,320,28);
        var title=Add(new Label{Font=new Font(Font,FontStyle.Bold)},338,16,600,30);
        var info=Add(new Label(),338,50,600,66);
        LabelAt("Cấp yêu cầu                       ID đích theo thứ tự, ngăn cách bằng dấu phẩy",119);
        var level=Add(new NumericUpDown{Minimum=1,Maximum=30},338,150,140,30);
        var targets=Add(new TextBox(),520,150,405,30);
        var help=Add(new Label(),338,186,603,28);
        LabelAt("CLASS EXPANSION    /    Tạo biến thể trên ID đang chọn",312);
        LabelAt("Tên mới (ASCII)                               Mẫu chỉ số và kỹ năng",354);
        var name=Add(new ComboBox{MaxLength=19,DropDownWidth=270},338,386,240,30);
        using var ideas=BuildTree();
        IEnumerable<string> Names(TreeNode root){
            foreach(TreeNode node in root.Nodes){
                if(node.Tag is -1)yield return node.Name;
                foreach(string s in Names(node))yield return s;
            }
        }
        var preview=Add(new Label{ForeColor=Color.Teal},338,216,610,30);
        targets.TextChanged+=(_,_)=>{
            preview.Text=string.Join("  /  ",targets.Text.Split(',').Where(s=>int.TryParse(s,out int j)&&Mod.Valid(j)).Select(s=>ClassName(int.Parse(s))));
        };
        var template=Add(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},600,386,325,30);
        Add(new Label{Text="Dùng lại ID và đồ họa của class đang chọn. Mọi đơn vị dùng ID này đều bị ảnh hưởng. Chỉ số sửa thủ công ưu tiên hơn mẫu. Tối đa 16 biến thể."},338,432,600,65);
        Add(new Label{Text="Bấm Áp dụng từng mục trước khi đổi dòng. Lưu JSON ở màn hình chính.\nCác nhánh tùy chỉnh chưa được kiểm chứng trên giả lập."},338,570,615,70);
        int Id()=>ids[list.SelectedIndex];
        void SelectRow(){
            if(list.SelectedIndex<0)return;
            int id=Id();
            bool knight=id<36;
            title.Text=$"{id}   {ClassName(id)}    /    {(knight?"Rune Knight":"Monster")}";
            var defaults=Mod.DefaultTargets(id);
            int lv=Math.Min(30,10*(1+data[Disc.At(0xac644,id*48+23)]));
            info.Text=knight?"Game gốc xét nghề, chỉ số và độ thành thạo. Nhánh mới thêm một lựa chọn khi đang ở class này và đạt cấp yêu cầu.":
                "Gốc   "+(defaults.Length==0?"Không có tiến hóa thông thường":$"Cấp {lv} → "+string.Join(", ",defaults.Select(t=>$"{t} {tables[3].Names[t]}")));
            var route=routes.GetValueOrDefault(id);
            level.Value=route?.Level??lv;
            targets.Text=string.Join(", ",route?.Targets??defaults);
            help.Text=knight?"Một ID tướng 0–35. Không xét vật phẩm hay khóa trong ảnh.":
                "Quái 44–102 • Tối đa 5 đích. Để trống để kết thúc nhánh.";
            var variant=variants.GetValueOrDefault(id);
            name.Items.Clear();
            name.Items.AddRange(ideas.Nodes.Cast<TreeNode>().Where(n=>knight!=(n.Text=="Monster")).SelectMany(Names).Distinct().Order().ToArray());
            name.Text=variant?.Name??tables[3].Names[id];
            template.Items.Clear();
            foreach(int j in ids.Where(j=>Mod.Same(id,j)))template.Items.Add($"{j}   {tables[3].Names[j]}");
            template.SelectedIndex=(variant?.Template??id)-(knight?0:44);
        }
        void RefreshList(int index){
            list.BeginUpdate();list.Items.Clear();
            foreach(int i in ids)list.Items.Add($"{i:00}   {ClassName(i)}  {(routes.ContainsKey(i)?"+":"")} {(variants.ContainsKey(i)?"◆":"")}");
            list.SelectedIndex=index;list.EndUpdate();
        }
        void Apply(Action<Mod,int> edit){
            var m=new Mod(edits,new(routes),new(variants));
            edit(m,Id());
            Configure(m);dirty=true;Render();RefreshList(list.SelectedIndex);
        }
        ButtonAt("Áp dụng nhánh",338,248,180,()=>Apply((m,i)=>{
            int[] dest=targets.Text.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Select(int.Parse).ToArray();
            m.Routes[i]=new((int)level.Value,dest);
        }));
        ButtonAt("Bỏ nhánh tùy chỉnh",535,248,200,()=>Apply((m,i)=>m.Routes.Remove(i)));
        ButtonAt("Áp dụng biến thể",338,508,180,()=>{
            if(MessageBox.Show(win,$"Thay class {Id()} {tables[3].Names[Id()]} trên bản mod?","Class Expansion",MessageBoxButtons.YesNo)==DialogResult.Yes)
                Apply((m,i)=>m.Classes[i]=new(name.Text.Trim(),template.SelectedIndex+(i<36?0:44)));
        });
        ButtonAt("Bỏ biến thể",535,508,200,()=>Apply((m,i)=>m.Classes.Remove(i)));
        ButtonAt("Xem sơ đồ Rise of Darkness",16,615,300,Rise);
        list.SelectedIndexChanged+=(_,_)=>SelectRow();
        RefreshList(0);
        win.ShowDialog(this);
    }
}
