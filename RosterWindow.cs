partial class Editor {
    void ShowRoster(bool smoke=false){
        var pictures=Sprites32.Frames.Select(x=>x.Preview()).ToArray();
        try{
        using var window=new Form{Text="Rise of Darkness  /  34 class • 32×32",Font=Font,AutoScaleMode=AutoScaleMode.Dpi,
            AutoScaleDimensions=new(96,96),StartPosition=FormStartPosition.CenterParent,ClientSize=new(905,616),AutoScroll=true,BackColor=BackColor};
        T Place<T>(T control,int x,int y,int width,int height) where T:Control{
            control.SetBounds(x,y,width,height);window.Controls.Add(control);return control;
        }
        Place(new Label{Text="RISE OF DARKNESS     /     ID 112 – 145   •   32×32",Font=new Font(Font.FontFamily,16,FontStyle.Bold)},22,16,800,44);
        var list=Place(new ListBox{IntegralHeight=false,BorderStyle=BorderStyle.None},22,72,278,515);
        var title=Place(new Label{Font=new Font(Font.FontFamily,14,FontStyle.Bold)},325,72,560,38);
        var info=Place(new Label(),325,112,560,52);
        var canvas=Place(new Panel{BackColor=Color.FromArgb(19,32,48)},325,161,550,220);
        var toggle=Place(new Button{Text="Tạm dừng"},325,391,105,36);
        var step=Place(new Label{TextAlign=ContentAlignment.MiddleLeft},664,391,220,36);
        var mode=Place(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},444,395,205,34);
        mode.Items.AddRange(Sprites32.Labels);
        Place(new Label{Text="Xem trước 32×32 từ dữ liệu xuất. Chọn RAM 8 MB trên giả lập để dùng hoạt ảnh mới. RAM 2 MB dùng lại 12×12. Chưa thử trận thật, hãy dùng save riêng.\nXuất từ hai đĩa VH gốc. Không áp dụng chỉnh sửa ở cửa sổ chính."},325,447,555,86);
        var export=Place(new Button{Text="Xuất 34 class 32×32   •   BIN/CUE",BackColor=Color.Teal,ForeColor=Color.White,FlatStyle=FlatStyle.Flat},325,541,550,46);
        using var timer=new System.Windows.Forms.Timer();
        int stage=0,modeIndex=1;
        int[] poses=Sprites32.Sequences[1];
        string Name(int id)=>id<112?tables[3].Names[id]:Independent.Names[id-112];
        void ShowFrame(){
            int i=list.SelectedIndex;
            if(i<0)return;
            int ticks=Sprites32.Times(i,modeIndex)[stage];
            timer.Interval=ticks*24;
            step.Text=$"Khung {stage+1} / {poses.Length}   •   ID {112+i}";
            canvas.Invalidate();
        }
        mode.SelectedIndexChanged+=(_,_)=>{
            modeIndex=mode.SelectedIndex;poses=Sprites32.Sequences[modeIndex];stage=0;ShowFrame();
        };
        mode.SelectedIndex=1;
        canvas.Paint+=(_,e)=>{
            int i=list.SelectedIndex;if(i<0)return;
            int f=poses[stage],h=canvas.ClientSize.Height,w=canvas.ClientSize.Width;
            int scale=Math.Max(1,(h-12)/32),span=scale*32;
            int dx=f==1?2:f==2?-4:f==5?3:0,dy=f==4?-2:0;
            int x=(w-span)/2+dx*scale;
            if(modeIndex==1)x+=(3-2*stage)*scale*4;
            var g=e.Graphics;
            g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
            g.DrawImage(pictures[8*i+f],new Rectangle(x,h-span-6+dy*scale,span,span),0,0,32,32,GraphicsUnit.Pixel);
        };
        timer.Tick+=(_,_)=>{stage=(stage+1)%poses.Length;ShowFrame();};
        toggle.Click+=(_,_)=>{timer.Enabled=!timer.Enabled;toggle.Text=timer.Enabled?"Tạm dừng":"Phát tiếp";};
        list.SelectedIndexChanged+=(_,_)=>{
            int i=list.SelectedIndex;
            title.Text=Name(i+112);
            int t=Independent.Templates[i],p=FullRoster.Parents[i];
            string origin=i==28?"5 nhánh Jinn":Name(p);
            info.Text=$"Từ {origin} ở cấp {FullRoster.Level(i)}   •   Mẫu {Name(t)}\nDEF {Math.Min(255,data[Disc.At(0xac644,t*48+6)]+10)}   •   {(i<16?"Rune Knight":"Monster")}";
            stage=0;ShowFrame();
        };
        for(int i=0;i<34;i++)list.Items.Add($"{112+i}    {Name(112+i)}");
        list.SelectedIndex=0;
        if(smoke){
            for(int i=0;i<34;i++){list.SelectedIndex=i;for(int s=0;s<5;s++){mode.SelectedIndex=s;for(stage=0;stage<poses.Length;stage++)ShowFrame();stage=0;}}
            return;
        }
        timer.Start();
        bool writing=false;
        window.FormClosing+=(_,e)=>e.Cancel=writing;
        export.Click+=async (_,_)=>{
            using var pick=new FolderBrowserDialog{Description="Chọn thư mục còn ít nhất 1,6 GB",UseDescriptionForTitle=true};
            if(pick.ShowDialog(window)!=DialogResult.OK)return;
            string parent=pick.SelectedPath;
            writing=true;export.Enabled=false;export.Text="Đang xuất và kiểm tra hai đĩa…";
            try{
                string path=await Task.Run(()=>Disc.Export(dir,parent,[],[],all:true,expanded:true));
                MessageBox.Show(window,$"Đã xuất 34 class tại\n{path}");
            }catch(Exception ex){MessageBox.Show(window,ex.Message);}
            finally{writing=false;export.Enabled=true;export.Text="Xuất 34 class 32×32   •   BIN/CUE";}
        };
        window.ShowDialog(this);
        }finally{foreach(var image in pictures)image.Dispose();}
    }
}
