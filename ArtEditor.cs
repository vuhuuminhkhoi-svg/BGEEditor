partial class Editor {
    // Edits a private copy. Returns the accepted rows, or the input when cancelled.
    Art[] ArtEditor(Art[] input,bool smoke=false){
        var rows=input.Select(a=>a.Copy()).ToArray();var defs=Art.Defaults();Art[] result=input;
        using Form win=new(){Text="Unique và Ultimate  •  Rise of Darkness",Font=Font,BackColor=BackColor,ForeColor=ForeColor,
            ClientSize=new(1000,650),StartPosition=FormStartPosition.CenterParent,AutoScroll=true,AutoScaleMode=AutoScaleMode.Dpi,AutoScaleDimensions=new(96,96)};
        T Add<T>(T c,int x,int y,int w,int h) where T:Control{c.SetBounds(x,y,w,h);win.Controls.Add(c);return c;}
        var search=Add(new TextBox{PlaceholderText="Tìm tướng, quái hoặc kỹ năng…"},18,18,420,32);
        var list=Add(new ListBox{IntegralHeight=false,BorderStyle=BorderStyle.None},18,56,420,520);
        var title=Add(new Label{Font=new(Font.FontFamily,14,FontStyle.Bold),AutoEllipsis=true},458,16,385,34);
        var info=Add(new Label(),458,54,382,88);
        var view=Add(new PictureBox{BackColor=Color.FromArgb(24,34,48)},850,12,130,130);int tick=0;
        using var timer=new System.Windows.Forms.Timer{Interval=165};timer.Tick+=(_,_)=>{tick++;view.Invalidate();};
        var grid=Add(new PropertyGrid{ToolbarVisible=false,PropertySort=PropertySort.Categorized},458,146,525,430);
        Button Btn(string s,int x,int w,Action act){
            var b=Add(new Button{Text=s},x,592,w,42);
            b.Click+=(_,_)=>{try{act();}catch(Exception ex){MessageBox.Show(win,ex.Message);}};return b;
        }
        string Owner(Art a)=>a.Monster?a.Owner>=112?Independent.Names[a.Owner-112]:tables[3].Names[a.Owner]:tables[0].Names[a.Owner];
        string Title(Art a)=>$"{(a.Monster?"Quái":"Tướng")} {a.Owner:000}  {Owner(a)}  /  {(a.Ultimate?"ULT":"UNI")}  {a.Name}";
        int Index()=>list.SelectedItem is int i?i:-1;
        void Info(){
            int i=Index();if(i<0){title.Text="Không tìm thấy";info.Text="";grid.SelectedObject=null;return;}
            var a=rows[i];title.Text=$"{Owner(a)}   /   {a.Name}";
            info.Text=(a.Ultimate?"Ultimate  •  Rune Gauge 100%"+(a.Monster||a.Owner<Art.Kings?"":"  •  cấp 10"):$"Unique  •  {a.MP} MP")+$"  •  {a.Points():0} điểm cân bằng\n"+a.Describe();
        }
        view.Paint+=(_,e)=>{int i=Index();if(i<0)return;var a=rows[i];if(a.Style is <0 or >7)return;
            e.Graphics.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;e.Graphics.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
            ArtFrames.Draw(e.Graphics,a.Style,a.Ultimate?tick%6:6+tick%3,new(1,1,128,128));};
        void Filter(){
            list.BeginUpdate();list.Items.Clear();
            for(int i=0;i<rows.Length;i++)if(Title(rows[i]).Contains(search.Text.Trim(),StringComparison.OrdinalIgnoreCase))list.Items.Add(i);
            list.EndUpdate();if(list.Items.Count>0)list.SelectedIndex=0;else Info();
        }
        list.DrawMode=DrawMode.OwnerDrawFixed;list.ItemHeight=28;
        list.DrawItem+=(_,e)=>{
            if(e.Index<0||e.Index>=list.Items.Count)return;
            var a=rows[(int)list.Items[e.Index]];e.DrawBackground();
            TextRenderer.DrawText(e.Graphics,Title(a),Font,e.Bounds,a.Enabled?e.ForeColor:Color.Gray,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);
        };
        list.SelectedIndexChanged+=(_,_)=>{if(Index()>=0)grid.SelectedObject=rows[Index()];Info();};
        grid.PropertyValueChanged+=(_,_)=>{Info();list.Invalidate();};
        search.TextChanged+=(_,_)=>Filter();
        Btn("Đặt lại",18,95,()=>{int i=Index();if(i<0)return;rows[i]=defs[i].Copy();grid.SelectedObject=rows[i];Info();list.Invalidate();});
        Btn("Mở JSON",120,110,()=>{
            using var dlg=new OpenFileDialog{Filter="Arts JSON|*.json"};
            if(dlg.ShowDialog(win)==DialogResult.OK){rows=Art.Parse(File.ReadAllText(dlg.FileName));Filter();}
        });
        Btn("Lưu JSON",237,110,()=>{
            string json=Art.Json(rows);using var dlg=new SaveFileDialog{FileName="Rise-Arts.json",Filter="Arts JSON|*.json"};
            if(dlg.ShowDialog(win)==DialogResult.OK)File.WriteAllText(dlg.FileName,json);
        });
        var accept=Btn("Dùng cho lần xuất tiếp theo",690,293,()=>{Art.Validate(rows);result=rows;win.Close();});
        accept.BackColor=Color.Teal;accept.ForeColor=Color.White;accept.FlatStyle=FlatStyle.Flat;
        Filter();
        if(!smoke){timer.Start();win.ShowDialog(this);return result;}
        for(int i=0;i<rows.Length;i++){list.SelectedIndex=i;if(info.Text.Length<20)throw new Exception("Art UI");}
        search.Text="zzz";search.Text="Lance";if(list.Items.Count==0)throw new Exception("Art search");
        if(Art.Json(Art.Parse(Art.Json(rows)))!=Art.Json(defs))throw new Exception("Art JSON");
        // Exactly the monsters without a further evolution own an Ultimate.
        // 103-111 are story classes outside the evolution trees.
        var last=Enumerable.Range(44,59).Concat(Enumerable.Range(128,18))
            .Where(i=>(i>102||Mod.DefaultTargets(i).Length==0)&&!FullRoster.Parents.Contains(i)&&i is not (>=97 and <=101)).ToArray();
        var owners=rows.Where(a=>a.Monster).Select(a=>a.Owner).Order().ToArray();
        if(!owners.SequenceEqual(last))throw new Exception("Final tier "+string.Join(",",last.Except(owners).Concat(owners.Except(last))));
        // Balance: equal budgets within a group, and MP that follows the budget.
        foreach(var a in Art.Defaults()){
            double points=a.Points(),low,high;
            if(a.Ultimate&&a.Damage)(low,high)=(Art.Target(a)*.85,Art.Target(a)*1.15);
            else if(a.Ultimate)(low,high)=(150,500);
            else (low,high)=(80,a.Owner<Art.Kings?310:260);
            if(points<low||points>high)throw new Exception($"Balance {a.Name}: {points:0} outside {low:0}-{high:0}");
            if(!a.Ultimate&&Math.Abs(a.MP-Math.Clamp((points-90)/1.8,15,120))>2.6)throw new Exception($"MP {a.Name}");
        }
        var bad=Art.Parse(Art.Json(rows));bad[0].Range=9;
        try{Art.Validate(bad);throw new Exception("Art range");}catch(InvalidDataException){}
        Console.WriteLine($"Art editor {rows.Count(a=>!a.Ultimate)} unique, {rows.Count(a=>a.Ultimate&&!a.Monster)} knight ultimates, {rows.Count(a=>a.Monster)} monster ultimates OK");
        return rows;
    }
}
