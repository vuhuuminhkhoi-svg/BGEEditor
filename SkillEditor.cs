partial class Editor {
    void SkillEditor(bool smoke=false){
        Skill[] defs=Skill.Defaults(),rows=defs.ToArray();Art[] arts=Art.Defaults();
        using Form win=new(){Text="Skill Editor 1.7.2  •  Rise of Darkness",Font=Font,BackColor=BackColor,ForeColor=ForeColor,
            ClientSize=new(976,638),AutoScroll=true,StartPosition=FormStartPosition.CenterParent,AutoScaleMode=AutoScaleMode.Dpi,AutoScaleDimensions=new(96,96)};
        T Add<T>(T c,int x,int y,int w,int h) where T:Control{c.SetBounds(x,y,w,h);win.Controls.Add(c);return c;}
        Label L(string s,int x,int y,int w=125,int h=26)=>Add(new Label{Text=s},x,y,w,h);
        Button Btn(string s,int x,int y,int w)=>Add(new Button{Text=s},x,y,w,42);
        var search=Add(new TextBox{PlaceholderText="Tìm class, ID hoặc skill…"},18,18,345,32);
        var list=Add(new ListBox{IntegralHeight=false,BorderStyle=BorderStyle.None},18,56,345,509);
        var heading=L("",390,15,565,36);heading.Font=new(Font.FontFamily,14,FontStyle.Bold);
        var note=L("",390,55,560,47);
        var preview=Add(new PictureBox{BackColor=Color.FromArgb(17,32,51)},390,104,243,210);
        L("Tên ASCII • tối đa 31 ký tự",650,104,304);
        var name=Add(new TextBox{MaxLength=31},650,131,300,32);
        var on=Add(new CheckBox{Text="Bật skill"},650,170,250,32);
        ComboBox Choices(string[] values,int x,int w){
            var c=Add(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},x,249,w,34);c.Items.AddRange(values);return c;
        }
        L("Hoạt ảnh",650,222);L("Màu",825,222);
        var style=Choices(Skill.Styles,650,163);var color=Choices(Skill.Colors,825,125);
        NumericUpDown Number(string s,int x){
            L(s,x,335,139);return Add(new NumericUpDown{Maximum=999},x,365,123,34);
        }
        var mp=Number("MP",390);var power=Number("Mức chính",535);var extra=Number("Mức phụ",680);var turns=Number("Số lượt",825);
        var help=L("",390,408,565,63);
        L("RAM 8 MB • AI dùng skill. Tấn công → chọn skill → ↑ ↓ chọn mục tiêu hỗ trợ. Xem vùng tác dụng trước khi xác nhận. Nội tại tự kích hoạt.",390,481,558,82);
        var restore=Btn("Đặt lại skill",18,579,155);var open=Btn("Mở JSON",185,579,178);
        var save=Btn("Lưu bộ 80 skill",375,579,145);var special=Btn("Unique / Ultimate…",530,579,165);var export=Btn("Xuất hai đĩa  •  BIN/CUE",705,579,245);
        special.Click+=(_,_)=>arts=ArtEditor(arts);
        export.BackColor=Color.Teal;export.ForeColor=Color.White;export.FlatStyle=FlatStyle.Flat;
        using var timer=new System.Windows.Forms.Timer{Interval=135};
        Bitmap[] frames=[];int frame=0,index=-1;bool loading=false,writing=false;
        void Draw(){
            foreach(var f in frames)f.Dispose();
            frames=Enumerable.Range(0,3).Select(j=>rows[index].Frame(j).Cell(64,48)).ToArray();preview.Invalidate();
        }
        preview.Paint+=(_,e)=>{
            if(frames.Length==0)return;
            int size=Math.Min(preview.ClientSize.Width,preview.ClientSize.Height)/64*64;
            e.Graphics.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
            e.Graphics.DrawImage(frames[frame],new Rectangle((preview.Width-size)/2,(preview.Height-size*3/4)/2,size,size*3/4),0,0,64,48,GraphicsUnit.Pixel);
        };
        timer.Tick+=(_,_)=>{frame=(frame+1)%3;preview.Invalidate();};
        string Title(Skill s)=>$"{s.Id}  {Independent.Names[s.Id-112]}  /  {s.Name}";
        void SelectRow(){
            if(list.SelectedItem is not int i)return;
            loading=true;index=i;var s=rows[i];var d=defs[i];
            heading.Text=Independent.Names[s.Id-112]+"   /   "+(s.Kind==0?"Nội tại":s.Kind==2?"Hỗ trợ":s.Magic?"Sát thương phép":"Vật lý");
            note.Text=s.Note;name.Text=s.Name;on.Checked=s.Enabled;style.SelectedItem=s.Style;color.SelectedIndex=s.Color;
            mp.Enabled=s.Kind!=0;mp.Value=s.MP;power.Minimum=1;power.Maximum=s.MaxPower;power.Value=s.Power;
            extra.Enabled=d.Extra>0;extra.Maximum=s.MaxExtra;extra.Value=s.Extra;
            turns.Minimum=d.Turns==0?0:1;turns.Enabled=d.Turns>0;turns.Value=s.Turns;
            help.Text=$"Mặc định   •   {d.Name}   /   {d.MP} MP   /   {d.Power} + {d.Extra}   /   {d.Turns} lượt\n"+s.Parameters();
            loading=false;Draw();
        }
        void UpdateRow(object? sender,EventArgs ev){
            if(loading||index<0)return;
            rows[index]=rows[index] with{Name=name.Text,Enabled=on.Checked,Style=Skill.Styles[style.SelectedIndex],Color=color.SelectedIndex,
                MP=(int)mp.Value,Power=(int)power.Value,Extra=(int)extra.Value,Turns=(int)turns.Value};
            list.Invalidate();if(sender==style||sender==color)Draw();
        }
        list.DrawMode=DrawMode.OwnerDrawFixed;list.ItemHeight=29;
        list.DrawItem+=(_,e)=>{
            if(e.Index<0||e.Index>=list.Items.Count)return;
            var s=rows[(int)list.Items[e.Index]];e.DrawBackground();
            TextRenderer.DrawText(e.Graphics,Title(s),Font,e.Bounds,s.Enabled?e.ForeColor:Color.Gray,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);
        };
        void Filter(){
            list.Items.Clear();
            foreach(var s in rows)if(Title(s).Contains(search.Text.Trim(),StringComparison.OrdinalIgnoreCase))list.Items.Add(s.Index);
            if(list.Items.Count>0)list.SelectedIndex=0;
            else{index=-1;heading.Text="Không tìm thấy";note.Text=help.Text="";foreach(var f in frames)f.Dispose();frames=[];preview.Invalidate();}
            foreach(Control c in new Control[]{name,style,color,on,restore})c.Enabled=index>=0;
            if(index<0)mp.Enabled=power.Enabled=turns.Enabled=extra.Enabled=false;else power.Enabled=true;
        }
        name.TextChanged+=UpdateRow;on.CheckedChanged+=UpdateRow;style.SelectedIndexChanged+=UpdateRow;color.SelectedIndexChanged+=UpdateRow;
        foreach(var n in new[]{mp,power,extra,turns})n.ValueChanged+=UpdateRow;
        search.TextChanged+=(_,_)=>Filter();list.SelectedIndexChanged+=(_,_)=>SelectRow();Filter();
        restore.Click+=(_,_)=>{rows[index]=defs[index];SelectRow();list.Invalidate();};
        Skill[] saved=defs;
        bool Discard()=>rows.SequenceEqual(saved)||MessageBox.Show(win,"Bỏ thay đổi chưa lưu?","Skill Editor",MessageBoxButtons.YesNo)==DialogResult.Yes;
        open.Click+=(_,_)=>{
            using var dlg=new OpenFileDialog{Filter="Skills JSON|*.json"};
            if(dlg.ShowDialog(win)!=DialogResult.OK||!Discard())return;
            try{rows=Skill.Parse(File.ReadAllText(dlg.FileName));saved=rows.ToArray();search.Clear();Filter();}
            catch(Exception ex){MessageBox.Show(win,ex.Message);}
        };
        save.Click+=(_,_)=>{
            using var dlg=new SaveFileDialog{FileName="Rise-80.skills.json",Filter="Skills JSON|*.json"};
            try{string json=Skill.Json(rows);if(dlg.ShowDialog(win)==DialogResult.OK){File.WriteAllText(dlg.FileName,json);saved=rows.ToArray();}}
            catch(Exception ex){MessageBox.Show(win,ex.Message);}
        };
        export.Click+=async (_,_)=>{
            using var dlg=new FolderBrowserDialog{Description="Thư mục xuất hai đĩa • trống ít nhất 1,6 GB",UseDescriptionForTitle=true};
            if(dlg.ShowDialog(win)!=DialogResult.OK)return;
            writing=true;win.Enabled=false;
            try{
                string json=Skill.Json(rows),artJson=Art.Json(arts),dest=dlg.SelectedPath;
                string folder=await Task.Run(()=>Disc.Export(dir,dest,[],[],all:true,expanded:true,skills:rows,arts:arts));
                MasteryCard.NewFile(Path.Combine(folder,MasteryCard.Name),MasteryCard.Create());
                File.WriteAllText(Path.Combine(folder,"Rise-80.skills.json"),json);File.WriteAllText(Path.Combine(folder,"Rise-Arts.json"),artJson);
                saved=rows.ToArray();MessageBox.Show(win,"Đã xuất hai đĩa, cấu hình và thẻ Rise-Mastery.mcd cho khe 2 tại "+folder);
            }catch(Exception ex){MessageBox.Show(win,ex.Message);}
            finally{win.Enabled=true;writing=false;}
        };
        win.FormClosing+=(_,e)=>e.Cancel=writing||!Discard();
        try{
            if(smoke){
                for(int i=0;i<80;i++){list.SelectedIndex=i;on.Checked=false;on.Checked=true;}
                search.Text="zzz";search.Clear();
                if(!Skill.Parse(Skill.Json(rows)).SequenceEqual(defs))throw new Exception("Skill UI");
                return;
            }
            timer.Start();win.ShowDialog(this);
        }finally{foreach(var f in frames)f.Dispose();}
    }
}
