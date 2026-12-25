using System.Text;
using System.Buffers.Binary;

// One data block per snapshot. The PS1 BIOS owns the directory and icon.
static class MasteryCard {
    public const int Rows=114, Size=69, Header=272;
    public const string Name="Rise-Mastery.mcd";
    public static readonly string[] Hidden={"Twilight Soul","Blade Saint","Phantom","Life and Death","Sky Dominator","Arcane Genius","Spirit Guardian"};
    public static readonly (int a,int b)[] Pairs=[(44,45),(3,49),(50,58),(14,12),(54,48),(10,32),(55,33)];
    public static readonly string[] Effects=[
      "Đồng minh trong 2 ô giảm 8% sát thương","Hút 12% sát thương vật lý","Chí mạng +10%","Hạ địch hồi 8% HP",
      "Tăng 12% sát thương lên mục tiêu mặt đất","Né vật lý 12%","Thêm 25% sát thương khi địch dưới 30% HP","Thêm 2% công mỗi 10% HP mất",
      "Đồng minh trong 2 ô giảm 8% sát thương phép","Đứng yên tăng 10 điểm chính xác","Thêm 3% sát thương mỗi ô, tối đa 18%","Quái dưới quyền tăng 5% công",
      "Quái dưới quyền hồi 3% HP mỗi lượt","Quái dưới quyền tăng 8% công và thủ","Thêm 15% sát thương lên địch bị debuff","Sau khi đánh tăng 1 MOVE tạm thời",
      "Giảm 20% sát thương Trắng và Đen","15% cơ hội phản công thêm một lần","Dưới 50% HP tăng 15% né","Hồi 10% MP khi đơn vị chết trong 2 ô",
      "Tăng 1 MOVE khi bay","Giảm 15% chi phí MP","Quái dưới quyền giảm 10% sát thương"];
    public static int Index(int slot,int knight)=>8192*(1+slot)+Header+knight*Size;
    public static int Get(byte[] data,int row,int col){
        int bit=col<60?col*9:540+5*(col-60),p=row+bit/8;
        return (data[p]|(col==61?0:data[p+1]<<8))>>(bit%8)&(col<60?511:31);
    }
    public static void Set(byte[] data,int row,int col,int val){
        int bit=col<60?col*9:540+5*(col-60),p=row+bit/8,n=bit%8;
        int v=((data[p]|(col==61?0:data[p+1]<<8))&~((col<60?511:31)<<n))|val<<n;
        data[p]=(byte)v;if(col!=61)data[p+1]=(byte)(v>>8);
    }
    public static bool Learned(byte[] data,int row,int id){
        if(id==0)return true;
        if(id<=16)return Get(data,row,43+id)==300;
        var (a,b)=Pairs[id-17];return Get(data,row,a)==300&&Get(data,row,b)==300;
    }
    static uint Check(byte[] data,int block){
        uint v=1;
        for(int i=block+Header;i<block+Header+Rows*Size;i++)v=unchecked(v*31+data[i]);
        return v;
    }
    static string FileName(int s)=>"BISLPS-02661RD"+(s==0?"A":"B");
    public static void Seal(byte[] data,int slot){
        int p=8192*(slot+1);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(p+260),Check(data,p));
    }
    public static void Validate(byte[] data,int s){
        int p=(s+1)*8192,dir=(s+1)*128;
        if(data.Length!=131072||data[0]!=77||data[1]!=67||data[dir]!=81||
           !data.AsSpan(dir+10,16).SequenceEqual(Encoding.ASCII.GetBytes(FileName(s)+"\0"))||
           !data.AsSpan(p+256,4).SequenceEqual("RDM1"u8)||Check(data,p)!=BitConverter.ToUInt32(data,p+260))
            throw new InvalidDataException("Sai định dạng thẻ Mastery hoặc bản ghi bị hỏng. Hãy chọn bản còn lại.");
        for(int i=0;i<Rows;i++){
            int r=Index(s,i);
            for(int j=0;j<62;j++)if(Get(data,r,j)>(j<60?300:23))throw new InvalidDataException("Giá trị Mastery không hợp lệ.");
            int a=Get(data,r,60),b=Get(data,r,61);
            if((a!=0&&a==b)||!Learned(data,r,a)||!Learned(data,r,b))throw new InvalidDataException("Passive chưa học hoặc bị trùng.");
        }
    }
    public static byte[] Create(){
        byte[] data=new byte[131072];data[0]=77;data[1]=67;
        void Xor(int p){for(int j=0;j<127;j++)data[p+127]^=data[p+j];}
        Xor(0);
        for(int i=1;i<=15;i++){
            int dir=i*128,p=i*8192;
            data[dir]=(byte)(i<=2?81:160);data[dir+8]=data[dir+9]=255;
            if(i<=2){
                data[dir+5]=32;Encoding.ASCII.GetBytes(FileName(i-1)).CopyTo(data,dir+10);
                data[p]=83;data[p+1]=67;data[p+2]=17;data[p+3]=1;
                Encoding.ASCII.GetBytes("Rise Mastery "+(i==1?"A":"B")).CopyTo(data,p+4);
                data[p+98]=255;data[p+99]=3;
                for(int y=1;y<15;y++)for(int x=1;x<15;x++)
                    if(Math.Abs(x-7)+Math.Abs(y-7)==6||x==7||y==7)data[p+128+y*8+x/2]|=(byte)(1<<(4*(x%2)));
                "RDM1"u8.CopyTo(data.AsSpan(p+256));Seal(data,i-1);
            }
            Xor(dir);
        }
        for(int i=16;i<36;i++){int p=i*128;Array.Fill(data,(byte)255,p,4);data[p+8]=data[p+9]=255;Xor(p);}
        Array.Copy(data,0,data,63*128,128);
        Validate(data,0);Validate(data,1);return data;
    }
    public static void NewFile(string path,byte[] data){
        using var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write);
        stream.Write(data);
    }
}
