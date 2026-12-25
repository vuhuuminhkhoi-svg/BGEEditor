using static MasteryCard;

partial class Editor {
    void PassiveManager(bool test=false){
        using Form win=new(){Text="Passive Manager  •  Rise of Darkness 1.1",Font=Font,BackColor=BackColor,ForeColor=ForeColor,
            ClientSize=new(1020,622),AutoScroll=true,StartPosition=FormStartPosition.CenterParent,AutoScaleMode=AutoScaleMode.Dpi,AutoScaleDimensions=new(96,96)};
        T Add<T>(T c,int x,int y,int w,int h) where T:Control{c.SetBounds(x,y,w,h);win.Controls.Add(c);return c;}
        Label Caption(string s,int x,int y,int width)=>Add(new Label{Text=s,AutoEllipsis=true},x,y,width,28);
        ComboBox Combo(int x,int y,int width)=>Add(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},x,y,width,32);
        var open=Add(new Button{Text="Mở thẻ…"},18,14,125,38);
        var save=Add(new Button{Text="Lưu bản mới…",BackColor=Color.Teal,ForeColor=Color.White,FlatStyle=FlatStyle.Flat},152,14,150,38);
        var copy=Combo(316,18,112);copy.Items.AddRange(["Bản A","Bản B"]);
        var path=Caption("Thẻ trống  •  Hãy đóng giả lập trước khi mở thẻ",450,22,550);
        Caption("Rune Knight",18,72,180);Caption("Class    /    XP    /    Bậc",244,72,304);
        Caption("Passive kế thừa và Hidden Mastery",576,72,420);
        ListBox List(int x,int width)=>Add(new ListBox{IntegralHeight=false,BorderStyle=BorderStyle.None,HorizontalScrollbar=true},x,102,width,359);
        var knights=List(18,210);var jobs=List(244,314);var skills=List(576,425);
        var detail=Add(new Label(),576,471,425,62);
        var xp=Add(new NumericUpDown{Maximum=300},244,474,95,32);
        var change=Add(new Button{Text="Đặt XP"},345,471,103,35);
        var master=Add(new Button{Text="Master"},453,471,105,35);
        Caption("Ô 1  •  Lv10",18,524,215);Caption("Ô 2  •  Lv20",244,524,250);
        ComboBox[] slots=[Combo(18,552,210),Combo(244,552,314)];
        Add(new Label{Text="Chỉ chọn được passive đã học. Game kiểm tra cấp thực tế và bỏ qua passive trùng class hiện tại."},576,540,425,72);
        var classes=tables[3].Names.Take(44).Concat(Independent.Names.Take(16)).ToArray();
        var names=new[]{"Không dùng"}.Concat(Skill.Defaults().Where(s=>s.Id<128&&s.Kind==0).Select(s=>s.Name)).Concat(Hidden).ToArray();
        byte[] card=Create();bool refresh=false,changed=false;
        int Row()=>Index(copy.SelectedIndex,knights.SelectedIndex);
        string Rank(int n)=>n>=300?"Master":n>=200?"Elite":n>=120?"Expert":n>=50?"Apprentice":"Novice";
        void Info(){
            int i=skills.SelectedIndex;if(i<0)return;
            string need=i<16?classes[44+i]:classes[Pairs[i-16].a]+" + "+classes[Pairs[i-16].b];
            detail.Text=need+"  •  300 XP mỗi class\n"+Effects[i];
        }
        void RenderProfile(){
            refresh=true;
            int row=Row(),job=Math.Max(0,jobs.SelectedIndex),item=Math.Max(0,skills.SelectedIndex);
            jobs.BeginUpdate();skills.BeginUpdate();jobs.Items.Clear();skills.Items.Clear();
            for(int i=0;i<60;i++){
                int n=Get(card,row,i);jobs.Items.Add($"{classes[i]}    {n}    {Rank(n)}");
            }
            for(int i=1;i<=23;i++)skills.Items.Add((Learned(card,row,i)?"✓  ":"–  ")+names[i]);
            jobs.SelectedIndex=job;skills.SelectedIndex=item;
            jobs.EndUpdate();skills.EndUpdate();xp.Value=Get(card,row,job);Info();
            for(int k=0;k<2;k++){
                var box=slots[k];box.Items.Clear();
                for(int i=0;i<=23;i++)if(Learned(card,row,i)&&(i==0||i!=Get(card,row,61-k)))box.Items.Add(names[i]);
                box.SelectedItem=names[Get(card,row,60+k)];
            }
            refresh=false;
        }
        void Edit(int c,int n){
            int row=Row();Set(card,row,c,n);
            for(int i=60;i<=61;i++)if(!Learned(card,row,Get(card,row,i)))Set(card,row,i,0);
            Seal(card,copy.SelectedIndex);changed=true;RenderProfile();
        }
        for(int k=0;k<2;k++){
            int i=k;slots[i].SelectedIndexChanged+=(_,_)=>{
                if(!refresh&&slots[i].SelectedItem is string name)Edit(60+i,Array.IndexOf(names,name));
            };
        }
        change.Click+=(_,_)=>Edit(jobs.SelectedIndex,(int)xp.Value);
        master.Click+=(_,_)=>Edit(jobs.SelectedIndex,300);
        jobs.SelectedIndexChanged+=(_,_)=>{if(!refresh&&jobs.SelectedIndex>=0)xp.Value=Get(card,Row(),jobs.SelectedIndex);};
        skills.SelectedIndexChanged+=(_,_)=>Info();
        knights.Items.AddRange(tables[0].Names.Select((n,i)=>$"{i:000}   {n}").ToArray());
        copy.SelectedIndex=knights.SelectedIndex=0;
        knights.SelectedIndexChanged+=(_,_)=>RenderProfile();
        copy.SelectedIndexChanged+=(_,_)=>RenderProfile();
        bool Discard()=>!changed||MessageBox.Show(win,"Bỏ thay đổi chưa lưu?",win.Text,MessageBoxButtons.YesNo)==DialogResult.Yes;
        win.FormClosing+=(_,e)=>e.Cancel=!Discard();
        open.Click+=(_,_)=>{
            using var dlg=new OpenFileDialog{Filter="Rise Mastery|*.mcd"};
            if(dlg.ShowDialog(win)!=DialogResult.OK||!Discard())return;
            try{
                var bytes=File.ReadAllBytes(dlg.FileName);
                bool Valid(int i){try{MasteryCard.Validate(bytes,i);return true;}catch(InvalidDataException){return false;}}
                bool a=Valid(0),b=Valid(1);
                if(!a&&!b)throw new InvalidDataException("Không có bản Mastery hợp lệ.");
                if(!a||!b){
                    var fresh=Create();
                    for(int i=0;i<2;i++){
                        Array.Copy(bytes,Index(a?0:1,0),fresh,Index(i,0),Rows*MasteryCard.Size);
                        Seal(fresh,i);
                    }
                    bytes=fresh;
                    MessageBox.Show(win,"Đã phục hồi cả hai bản từ bản "+(a?"A":"B")+". Chỉ dữ liệu Mastery được phục hồi.");
                }
                card=bytes;changed=!a||!b;path.Text=dlg.FileName;RenderProfile();
            }catch(Exception ex){MessageBox.Show(win,ex.Message);}
        };
        save.Click+=(_,_)=>{
            using var dlg=new SaveFileDialog{Filter="Rise Mastery|*.mcd",FileName="Rise-Mastery-new.mcd",OverwritePrompt=false};
            if(dlg.ShowDialog(win)!=DialogResult.OK)return;
            try{
                MasteryCard.Validate(card,0);MasteryCard.Validate(card,1);NewFile(dlg.FileName,card);changed=false;path.Text=dlg.FileName;
            }catch(Exception ex){MessageBox.Show(win,ex.Message+"\nChọn tên tệp mới để giữ thẻ cũ.");}
        };
        RenderProfile();
        if(!test){win.ShowDialog(this);return;}
        knights.SelectedIndex=113;copy.SelectedIndex=1;
        for(int i=0;i<60;i++)Edit(i,300);
        slots[0].SelectedItem=names[2];slots[1].SelectedItem=names[23];MasteryCard.Validate(card,1);
        if(Get(card,Row(),61)!=23||Get(card,Row(),60)!=2||Get(card,Index(0,113),59)!=0||slots[0].Items.Count!=23)throw new Exception("Slots");
        Edit(33,299);if(Get(card,Row(),61)!=0)throw new Exception("Hidden");
        card[Row()]^=1;MasteryCard.Validate(card,0);
        try{MasteryCard.Validate(card,1);throw new Exception("Checksum");}catch(InvalidDataException){}
        Console.WriteLine("Passive Manager 114 / 60 / 23 + A/B OK");
    }
}
