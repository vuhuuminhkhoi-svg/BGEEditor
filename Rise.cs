partial class Editor {
    TreeView BuildTree(){
        var tree=new TreeView{Dock=DockStyle.Fill,HideSelection=false,ItemHeight=28,Indent=24,BorderStyle=BorderStyle.None};
        TreeNode? group=null;
        foreach(string line in File.ReadLines(Path.Combine(AppContext.BaseDirectory,"RiseOfDarkness.txt"))){
            if(line.StartsWith("# ")){group=tree.Nodes.Add(line[2..]); continue;}
            if(string.IsNullOrWhiteSpace(line))continue;
            var parent=group!;
            foreach(string token in line.Split('>',StringSplitOptions.TrimEntries)){
                string[] split=token.TrimStart('*','!').Split('=');
                string name=split[0];
                var existing=parent.Nodes[name];
                if(existing!=null){parent=existing;continue;}
                int id=split.Length==2?int.Parse(split[1]):Array.IndexOf(tables[3].Names,name);
                string flag=token.StartsWith('!')?"   [khóa]":token.StartsWith('*')?"   [bình]":"";
                string source=id<0?"ý tưởng":split.Length==2?$"gợi ý {id} · {tables[3].Names[id]}":$"ID {id}";
                parent=parent.Nodes.Add(name,$"{name}{flag}     —     {source}");
                parent.ForeColor=id<0?Color.SaddleBrown:split.Length==2?Color.SlateBlue:Color.Teal;
                parent.Tag=id;
            }
        }
        foreach(TreeNode root in tree.Nodes)root.Expand();
        return tree;
    }
    void Rise(){
        try{
            using var window=new Form{Text="Rise of Darkness   /   Sơ đồ ý tưởng",Size=new(770,720),Font=Font,
                StartPosition=FormStartPosition.CenterParent,MinimizeBox=false,MinimumSize=new(540,440)};
            var tree=BuildTree();
            var header=new Label{Dock=DockStyle.Top,Height=84,Padding=new(12,8,8,4),
                Text="Nhấp đúp vào class có ID để mở bảng chỉ số. Màu tím là tên đối chiếu dự kiến.\nKhóa và bình là ký hiệu trong ảnh, chưa rõ điều kiện.\nSơ đồ chỉ để tra cứu. Các nhánh mới chưa được ghi vào game."};
            tree.NodeMouseDoubleClick+=(_,e)=>{
                if(e.Node?.Tag is int id&&id>=0){
                    category.SelectedIndex=3;
                    search.Text=id.ToString();
                    window.Close();
                }
            };
            window.Controls.Add(tree);window.Controls.Add(header);
            window.ShowDialog(this);
        }catch(Exception ex){MessageBox.Show(ex.Message);}
    }
    public void Smoke(){
        foreach(var t in tables){
            category.SelectedIndex=Array.IndexOf(tables,t);
            if(grid.Rows.Count!=t.Names.Length)throw new Exception("rows");
        }
        category.SelectedIndex=0;
        search.Text="Lance";
        if(grid[1,0].Value?.ToString()!="Lance")throw new Exception("filter");
        grid.CurrentCell=grid[8,0];
        if(!grid.BeginEdit(false))throw new Exception("edit");
        grid.EditingControl!.Text="69";
        grid.EndEdit();
        if(Value(0x1a628c)!=69)throw new Exception("STR");
        Undo();
        if(edits.Count!=0)throw new Exception("undo");
        using var tree=BuildTree();
        var sample=Mod.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Rise-Variants.json")));
        Replace(sample);
        if(ClassName(7)!="Royal Knight"||Value(706458)!=148||routes.Count!=5)throw new Exception("project");
        Replace(Mod.Parse(System.Text.Json.JsonSerializer.Serialize(Project)));
        if(ClassName(83)!="Holy Pegasus")throw new Exception("JSON");
        Replace(new Mod([],[],[]));
        if(HasChanges||ClassName(7)!="Black Knight")throw new Exception("reset");
        NewWindow(true);ShowRoster(true);
        Console.WriteLine($"UI PASS {tree.GetNodeCount(true)} nodes");
    }
}
