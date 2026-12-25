using System.Text.Json;

partial class Editor {
    void NewWindow(bool check=false){
        using var atlas=new Bitmap(Independent.Atlas);
        using var w=new Form{Text="Rise of Darkness    /    ID độc lập    •    Thử nghiệm",Font=Font,StartPosition=FormStartPosition.CenterParent,
            AutoScroll=true,ClientSize=new(980,646),BackColor=BackColor,AutoScaleMode=AutoScaleMode.Dpi,AutoScaleDimensions=new(96,96)};
        T Place<T>(T item,int x,int y,int width,int height) where T:Control{
            item.SetBounds(x,y,width,height);w.Controls.Add(item);return item;
        }
        void Caption(string text,int x,int y,int width,int height=28)=>Place(new Label{Text=text},x,y,width,height);
        Caption("RISE OF DARKNESS    /    CLASS MỚI     •     112–116",24,18,920);
        Caption("Xuất riêng từ hai BIN gốc. Không áp dụng mod ở màn hình chính. Giữ ID 0–111. Quái dùng chung cấp mở với các nhánh cũ của cùng nguồn.",24,52,925,45);
        Caption("ID",24,105,55); Caption("Sprite",93,105,90);Caption("Class mới",195,105,228);
        Caption("Chuyển từ",440,105,220);Caption("Cấp",684,105,70);Caption("DEF",766,105,72);Caption("Mẫu",855,105,100);
        var arts=new ComboBox[5];var parents=new ComboBox[5];var levels=new NumericUpDown[5];var defs=new NumericUpDown[5];
        bool pending=false,writing=false;
        ComboBox Choice(int x,int y)=>Place(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,MaxDropDownItems=16,IntegralHeight=false,DropDownHeight=360},x,y,222,32);
        for(int row=0;row<5;row++){
            int i=row,y=148+row*75;
            Caption((112+i).ToString(),24,y,58);
            var preview=Place(new Panel{BackColor=Color.FromArgb(25,40,58)},88,y-16,70,66);
            var art=arts[i]=Choice(195,y);var parent=parents[i]=Choice(440,y);
            var level=levels[i]=Place(new NumericUpDown{Minimum=1,Maximum=30},684,y,69,32);
            var def=defs[i]=Place(new NumericUpDown{Maximum=255},766,y,70,32);
            var template=Place(new Label(),855,y,120,48);
            art.Items.Add("— Bỏ trống —");art.Items.AddRange(Independent.Names);
            preview.Paint+=(_,e)=>{
                if(art.SelectedIndex>0)e.Graphics.DrawImage(atlas,new Rectangle(1,1,66,64),Independent.Cell(art.SelectedIndex-1),GraphicsUnit.Pixel);
            };
            art.SelectedIndexChanged+=(_,_)=>{
                pending=true;preview.Invalidate();parent.Items.Clear();template.Text="";
                parent.Enabled=level.Enabled=def.Enabled=art.SelectedIndex>0;
                if(!parent.Enabled)return;
                int t=Independent.Templates[art.SelectedIndex-1];
                foreach(int j in Enumerable.Range(0,103).Where(j=>Mod.Same(j,t)))parent.Items.Add($"{j}   {tables[3].Names[j]}");
                parent.SelectedIndex=t<36?t:t-44;
                level.Value=Math.Min(30,10*(data[Disc.At(0xac644,t*48+23)]+1));
                def.Value=Math.Min(255,data[Disc.At(0xac644,t*48+6)]+10);
                template.Text=tables[3].Names[t];
            };
            parent.SelectedIndexChanged+=(_,_)=>pending=true;
            level.ValueChanged+=(_,_)=>pending=true;def.ValueChanged+=(_,_)=>pending=true;
        }
        void Fill(Addition[] entries){
            Independent.Validate(entries);
            for(int i=0;i<5;i++){
                if(i>=entries.Length){arts[i].SelectedIndex=0;continue;}
                var c=entries[i];arts[i].SelectedIndex=c.Art+1;
                parents[i].SelectedIndex=c.From<36?c.From:c.From-44;
                levels[i].Value=c.Level;defs[i].Value=c.Defense;
            }
            pending=false;
        }
        Addition[] Pack(){
            List<Addition> pack=[];
            for(int i=0;i<5;i++){
                int a=arts[i].SelectedIndex-1;if(a<0)continue;
                if(i!=pack.Count)throw new InvalidDataException("Chọn liên tục từ ID 112. Chỉ để trống các hàng cuối.");
                pack.Add(new(a,parents[i].SelectedIndex+(Independent.Templates[a]<36?0:44),(int)levels[i].Value,(int)defs[i].Value));
            }
            Independent.Validate(pack.ToArray());return pack.ToArray();
        }
        bool CanClose()=>!pending||MessageBox.Show(w,"Bỏ phần chưa lưu của gói class?","Rise",MessageBoxButtons.YesNo)==DialogResult.Yes;
        w.FormClosing+=(_,e)=>e.Cancel=writing||!CanClose();
        Caption("Xem trước từ ảnh nguồn. Trong game dùng 32×32 và bảng màu có sẵn. Hoạt ảnh mượn từ mẫu.\nChưa thử trên giả lập. Hãy dùng save riêng và giữ nguyên thứ tự ID nếu tiếp tục save.",24,519,940,54);
        void Btn(string text,int x,int width,Func<Task> action){
            var button=Place(new Button{Text=text,FlatStyle=FlatStyle.Flat,BackColor=Color.White},x,583,width,40);
            button.Click+=async (_,_)=>{try{await action();}catch(Exception ex){MessageBox.Show(w,ex.Message);}};
        }
        Btn("Gói mẫu",24,135,()=>{if(CanClose())Fill(NewTests.Example);return Task.CompletedTask;});
        Btn("Mở gói",175,135,()=>{
            using var dlg=new OpenFileDialog{Filter="Rise |*.rise.json"};
            if(dlg.ShowDialog(w)==DialogResult.OK&&CanClose())Fill(JsonSerializer.Deserialize<Addition[]>(File.ReadAllText(dlg.FileName))!);
            return Task.CompletedTask;
        });
        Btn("Lưu gói",326,135,()=>{
            var pack=Pack();
            using var dlg=new SaveFileDialog{Filter="Rise |*.rise.json",FileName="Class.rise.json"};
            if(dlg.ShowDialog(w)==DialogResult.OK){
                if(!dlg.FileName.EndsWith(".rise.json",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Dùng đuôi .rise.json");
                File.WriteAllText(dlg.FileName,JsonSerializer.Serialize(pack,new JsonSerializerOptions{WriteIndented=true}));pending=false;
            }
            return Task.CompletedTask;
        });
        Btn("Xuất hai đĩa với ID mới",669,280,async ()=>{
            var pack=Pack();
            using var dlg=new FolderBrowserDialog{Description="Chọn thư mục còn ít nhất 1,6 GB",UseDescriptionForTitle=true};
            if(dlg.ShowDialog(w)!=DialogResult.OK)return;
            string dest=dlg.SelectedPath,old=w.Text;
            writing=true;w.Enabled=false;w.Text="Đang kiểm tra và tạo 2 đĩa…";
            try{
                string result=await Task.Run(()=>Disc.Export(dir,dest,[],[],null,pack));
                File.WriteAllText(Path.Combine(result,"Class.rise.json"),JsonSerializer.Serialize(pack));
                pending=false;
                MessageBox.Show($"Đã tạo gói và hai đĩa tại\n{result}");
            }finally{writing=false;w.Enabled=true;w.Text=old;}
        });
        Fill(NewTests.Example);
        if(check){
            if(!Pack().SequenceEqual(NewTests.Example))throw new Exception("Default selection");
            for(int j=0;j<34;j++){arts[0].SelectedIndex=j+1;if(parents[0].SelectedIndex<0)throw new Exception("source");}
            Console.WriteLine("New ID form OK");return;
        }
        w.ShowDialog(this);
    }
}
