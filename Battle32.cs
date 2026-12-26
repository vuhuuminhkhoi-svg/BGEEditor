using System.Buffers.Binary;
using static Independent;

// R3000 emitter for the expanded-memory edition. All addresses here are physical.
static class Battle32 {
    const int Ext=0x200000,Blob=0xa7000,Size=0xe6000;
    const int Boot=0xa6800, Frames=Ext+0x8000, Motion=Ext+0x1000, Draw=Ext+0x700;
    // Poses 0..271 and the skill frames after them. Each has two parts of 8 bytes, bottom rows first.
    const int Poses=Ext+0x9e000, Bottom=31;
    const int NewSectors=303+Size/2048;
    public const int OffsetFromEnd=1000;
    static uint Jump(int address)=>0x08000000u|(uint)(address>>2);
    sealed class Code(int address){
        readonly List<uint> body=[];
        readonly Dictionary<string,int> labels=[];
        readonly List<(int,string)> refs=[];
        public void Emit(params uint[] words)=>body.AddRange(words);
        public void Label(string key)=>labels.Add(key,body.Count);
        public void Branch(uint op,string dest,uint delay=0){refs.Add((body.Count,dest));Emit(op,delay);}
        public void Set(int reg,uint value)=>Emit((uint)(0x3c000000|reg<<16)|(value>>16),
            (uint)(0x34000000|reg<<21|reg<<16)|(value&65535));
        public void Save(){Emit(0x27bdffe0);for(int r=8;r<=15;r++)Emit(0xafa00000u+(uint)(r<<16)+(uint)(r-8)*4);}
        public void Restore(){for(int r=8;r<=15;r++)Emit(0x8fa00000u+(uint)(r<<16)+(uint)(r-8)*4);Emit(0x27bd0020);}
        public void Write(byte[] target,int start,int max){
            if(body.Count*4>max)throw new InvalidDataException($"Code size {address:X}");
            foreach(var (i,key) in refs)body[i]|=unchecked((ushort)(labels[key]-i-1));
            Buffer.BlockCopy(body.ToArray(),0,target,address-start,body.Count*4);
        }
    }
    static readonly int[] Hooks=[0x1e7e8,0x1ea94,0x1ee64];

    // Copy the expansion after BIOS load, before the game's BSS clear. A 2MB
    // machine mirrors the probe into an unused word and retains the 0.4 tables.
    static void Start(byte[] exe,bool skills){
        var c=new Code(Boot);
        c.Set(8,0x80210630);c.Set(9,0x80010630);
        c.Emit(0xad080000,0x8d2a0000,0,0xad000000);
        c.Branch(0x11480000,"launch");
        c.Set(8,0x80000000+Blob);c.Set(9,0x80000000+Ext);c.Set(10,0x80000000+Blob+Size);
        c.Label("copy");c.Emit(0x8d0b0000,0x25080004,0xad2b0000);
        c.Branch(0x150a0000,"copy",0x25290004);
        for(int j=0;j<3;j++){
            c.Set(8,0x80000000u+(uint)Hooks[j]);c.Set(9,Jump(Draw+j*0x200));
            c.Emit(0xad090000,0xad000004);
        }
        if(skills){
            int[] sites=[0x36ed4,0x386ec,0x390a8,0x367ac,0x3a6d0,0x3c068,0x36434,0x15520,0x15528,0x15530,0x15538,0x15540,0x15548,0x3f904,0x3f8cc,0x3f8e8,0x364c0,0x382d4,0x389d0];
            uint[] expected=[0x0c00dea5,0x0c00dea5,0x0c00dea5,0x0c00ddf3,0x9603003c,0x0c00f045,0x0c00e573,0,0,0,0,0,0,0x0c00d8e6,0x0c00e255,0x0c00e096,0x0c00d9c8,0x0c00ddbd,0x0c00ddbd];
            for(int j=0;j<sites.Length;j++){
                if(BitConverter.ToUInt32(exe,sites[j]-0xf800)!=expected[j])throw new InvalidDataException($"Sai vị trí {sites[j]:X}");
                c.Set(8,0x80000000u+(uint)sites[j]);c.Set(9,Jump(Ext+0x90000+j*8)|(j>=7&&j<=12?0u:0x04000000u));
                c.Emit(0xad090000);
                if(j==4)c.Emit(0xad000004);
            }
            // Original classes show art effects too, so drop the class guard.
            c.Set(8,0x800154f0);c.Set(9,Jump(Ext+0x500));c.Emit(0xad090000,0xad000004);
        }
        // Update only class records 112..145. The unextended pointers remain
        // available in the executable in case the memory probe fails.
        c.Set(8,0x80000000u+FullRoster.Base+112*48);
        c.Set(9,0x80000000u+Motion);c.Set(10,0x80000000u+Poses);
        c.Emit(0x240b0022,0x240c781b);
        c.Label("links");c.Emit(0xad090020,0xad0a0024,0xa50c0028,0x25290200,0x254a0080,0x256bffff);
        c.Branch(0x15600000,"links",0x25080030);
        c.Label("launch");c.Emit(Jump(0x6c4ec),0);
        c.Write(exe,0xf800,2048);
    }
    // The order table is a linked list. Prepend the texture and palette
    // transfer immediately before the quad that consumes them.
    static void Renderer(byte[] ext,int index){
        var c=new Code(Draw+index*0x200);
        c.Save();
        c.Emit(index==2?0x01e04021u:0x02804021u); // descriptor + 7
        c.Set(9,0x80000000+Frames+7);
        c.Emit(0x01094023);
        c.Set(9,Poses-Frames);c.Emit(0x01094823,0x2d2a2000); // offset in the pose table
        c.Branch(0x15400000,"pose",0x2d0a3000);
        c.Branch(0x11400000,"pass");
        // Entries 512..527 are the chain built by overlay(). A parallel table
        // names the frame behind each entry, 0x4000 and up for a pose part,
        // 0xffff for a stock sprite.
        c.Emit(0x2509f000,0x2d2a0080);
        c.Branch(0x11400000,"direct",0x00094882);
        c.Emit(0x3c0a8021,0x012a4821,0x95299200,0,0x000940c0,0x252ac000,0x2d4b0400);
        c.Branch(0x15600000,"pose",0x000a48c0);
        c.Emit(0x2d093000);
        c.Branch(0x11200000,"pass");
        c.Label("direct");
        c.Emit(0x2d091400);
        c.Branch(0x15200000,"pass");
        // Art frames bring their own palette, whatever class is being drawn.
        c.Emit(0x00034a00,0x00094a02,0x3c0a8000,0x012a4825,0x340a781b,0xa52a000e);
        c.Branch(0x10000000,"packet");
        // Parts of one unit share an order table entry, where the last one added
        // is drawn first. So the second part carries the texture of both.
        c.Label("pose");
        c.Emit(0x312a0008);
        c.Branch(0x11400000,"pass",0x00094102);
        c.Emit(0x000840c0);
        c.Label("packet");
        c.Emit(0x000841c0,0x3c098021,0x01094021); // packet = base + frame * 1024
        c.Emit(0x3c098020,0x8d2a0ffc,0,0x254a0001,0x314a03ff,0xad2a0ffc,0x000a5280,
            0x3c0b8030,0x014b5025,0x01406021);
        // Preserve the original low 24-bit link to the polygon and its OT tag.
        // The low byte of the first word is the packet length, which the GPU ignores.
        c.Emit(0x910b0000,0x3c0dff00,0x006d7024,0x00037a00,0x000f7a02,0x000b6e00,0x01ed7825,
            0xad4f0000,0x000c6200,0x000c6202,0x018e1825);
        c.Label("words");c.Emit(0x8d0d0000,0x25080004,0xad4d0004,0x256bffff);
        c.Branch(0x15600000,"words",0x254a0004);
        c.Label("pass");c.Restore();
        c.Emit(0xaca30070,Jump(Hooks[index]+8),index==2?0x91e20000u:0x92820000u);
        c.Write(ext,Ext,0x200);
    }
    // OVER2 draws a unit with s0 pointing to its live 0x60-byte record.
    static void Reactions(byte[] ext,bool skills){
        var c=new Code(Ext+0x500);c.Save();
        c.Emit(0x92080029,0x9609002a,0x2508ff90,0x2d0a0022);
        c.Branch(0x11400000,"done");
        c.Emit(0x320b1fff,0x3c0c8020,0x016c5821,0x916d6000,0x960e0038,
            0x000841c0,0x3c0c8000|(Poses>>16),0x358c0000|(Poses&0xffff),0x010c4021);
        c.Branch(0x11200000,"death");
        // One frame per six draws. Skill frames 272..511 follow the poses.
        c.Emit(0x916a6001,0xa1606000);
        c.Branch(0x11400000,"normal");
        c.Emit(0x254affff,0xa16a6001,0x916d6002,0x916e6003);
        c.Branch(0x15400000,"frame");
        c.Branch(0x11c00000,"frame");
        c.Emit(0x25ceffff,0xa16e6002,0xa1606003,0x240f0012,0xa16f6001);
        c.Label("frame");
        c.Emit(0x2d4e000c,0x2d4f0006,
            0x000d6040,0x018d6021,0x018e6021,0x018f6021,0x000c6100);
        c.Set(4,0x80000000u+Poses+272*16);c.Branch(0x10000000,"done",0x008c2021);
        c.Label("normal");c.Emit(0x8e0a0000,0,0x314a8000);
        c.Branch(0x11400000,"done");
        c.Emit(0x012e502b);
        c.Branch(0x11400000,"done");
        c.Emit(0x920a0048,0,0x2d4a000c);
        c.Branch(0x11400000,"done");
        c.Branch(0x10000000,"done",0x25040050);
        c.Label("death");
        c.Emit(0x2daa0010);
        c.Branch(0x11400000,"done",0x25040070);
        c.Emit(0x25ad0001,0xa16d6000,0x2daa0006);
        c.Branch(0x11400000,"done",0x25040060);
        c.Emit(0x25040050);
        c.Label("done");c.Restore();
        c.Emit(Jump(skills?Ext+0x90000+19*8:0x1e264),0x02c03821);c.Write(ext,Ext,0x200);
    }
    static void Word(byte[] bytes,int pos,uint value)=>BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(pos),value);
    // One packet of at most 255 words. CLUT at (432,480), 4bpp texture in the free strip below
    // the frame buffers at (256,480), page 20. The strip has 32 rows, so taller frames continue beside it.
    static void Pose(byte[] ext,int n,Sprites32.Frame f,Point shift){
        int bottom=Math.Min(Bottom,f.Height-4),top=f.Height-bottom,line=f.Width/2;
        if(f.Width%8!=0||f.Width>64||top>Bottom||f.Width*f.Height>Sprites32.Capacity)throw new InvalidDataException($"Khung {n}: {f.Width}x{f.Height}");
        int p=0x10000+n*1024,q=p;
        void Put(uint v){Word(ext,q,v);q+=4;}
        void Load(int x,int width,int height,ReadOnlySpan<byte> data){
            Put(0xa0000000);Put((uint)(480<<16|x));Put((uint)(height<<16|width));data.CopyTo(ext.AsSpan(q));q+=data.Length;
        }
        Load(432,16,1,System.Runtime.InteropServices.MemoryMarshal.AsBytes<ushort>(f.Palette));
        Load(256,f.Width/4,bottom,f.Texels.AsSpan(top*line));
        Load(256+f.Width/4,f.Width/4,top,f.Texels.AsSpan(0,top*line));
        Put(0x01000000);
        int words=(q-p)/4;if(words>255)throw new InvalidDataException($"Khung {n}: {words}");
        ext[p]=(byte)words;
        int d=Poses-Ext+n*16,x=f.X+shift.X,y=f.Y+shift.Y;
        byte[] parts=[(byte)x,(byte)(y+top),0,224,(byte)f.Width,(byte)bottom,0,0x69,(byte)x,(byte)y,(byte)f.Width,224,(byte)f.Width,(byte)top,0,0x68];
        parts.CopyTo(ext,d);
    }
    static byte[] Extension(Skill[]? skills,Art[]? arts){
        byte[] ext=new byte[Size];
        for(int i=0;i<3;i++)Renderer(ext,i);
        Reactions(ext,skills!=null);
        for(int i=0;i<34;i++){
            int m=Motion-Ext+512*i;
            void Link(int pos,int offset)=>Word(ext,pos,0x80200000u+(uint)offset);
            for(int j=0;j<16;j++)Link(m+j*4,m+64+64*(j<3?1:j<6?0:2));
            for(int s=0;s<5;s++){
                int pos=m+64+s*64;
                int[] sequence=Sprites32.Sequences[s],ticks=Sprites32.Times(i,s);
                for(int j=0;j<sequence.Length;j++){
                    Link(pos,Poses-Ext+i*128+16*sequence[j]);Word(ext,pos+4,(uint)ticks[j]);pos+=8;
                }
                Link(pos+8,Poses-Ext+i*128+(s==4?112:0));Word(ext,pos+12,255);
            }
            for(int f=0;f<8;f++)Pose(ext,8*i+f,Sprites32.Frames[8*i+f],Sprites32.Shift(f));
        }
        if(skills!=null){
            var code=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"skills.mips"));
            if(code.Length is <128 or >0xe000)throw new InvalidDataException("skills.mips");
            code.CopyTo(ext,0x90000);
            for(int j=0;j<ArtFrames.Count;j++){
                int n=ArtFrames.First+j,p=0x10000+n*1024;var frame=ArtFrames.All[j];
                // CLUT at (432,480) and 4bpp texture at (424,480), page 22.
                Word(ext,p,0xa000008f);Word(ext,p+4,0x01e001b0);Word(ext,p+8,0x00010010);
                Buffer.BlockCopy(frame.Palette,0,ext,p+12,32);
                Word(ext,p+44,0xa0000000);Word(ext,p+48,0x01e001a8);Word(ext,p+52,0x00200008);
                frame.Texels.CopyTo(ext,p+56);Word(ext,p+568,0x01000000);
                ArtFrames.Descriptor(j).CopyTo(ext,0x8000+n*8);
            }
            Skill.Validate(skills);Art.Write(ext,0xa0000,arts??Art.Defaults());
            foreach(var s in skills){
                int slot=(s.Id-112)*3+s.Kind;
                int pos=0xe000+slot*12;
                Word(ext,pos,(uint)(s.Power|s.Extra<<16));
                Word(ext,pos+4,(uint)(s.MP|s.Turns<<16|s.Index<<24));
                Word(ext,pos+8,(uint)((s.Enabled?1:0)|(s.Magic?256:0)));
                System.Text.Encoding.ASCII.GetBytes(s.Name).CopyTo(ext,0xe500+s.Index*32);
                for(int j=0;j<3;j++)Pose(ext,272+s.Index*3+j,s.Frame(j),Point.Empty);
            }
        }
        return ext;
    }
    public static void Install(FileStream file,Skill[]? skills,Art[]? arts=null){
        int lba=checked((int)(file.Length/2352))-OffsetFromEnd;
        byte[] sector=new byte[2352];
        void Read(int n){file.Position=(long)n*2352;file.ReadExactly(sector);}
        void Write(int n){Disc.Repair(sector);file.Position=(long)n*2352;file.Write(sector);}
        byte[] exe=new byte[NewSectors*2048];
        for(int j=0;j<302;j++){Read(24+j);Buffer.BlockCopy(sector,24,exe,j*2048,2048);}
        if(BitConverter.ToUInt32(exe,16)!=0x8006c4ec||BitConverter.ToUInt32(exe,28)!=0x96800)throw new InvalidDataException("Sai PS-X EXE");
        Word(exe,16,0x80000000u+Boot);Word(exe,28,(uint)exe.Length-2048);
        // Guard dispatch by the motion pointer. Works on the original RAM size too.
        uint[] guard=[0x8e020010,0,0x00021402,0x34038020,0x14430003,0,Jump(Ext+0x500),0,Jump(0x1e264),0x02c03821];
        Buffer.BlockCopy(guard,0,exe,0x154f0-0xf800,guard.Length*4);
        Start(exe,skills!=null);Extension(skills,arts).CopyTo(exe,Blob-0xf800);
        if(skills!=null){
            // On 2 MB each trampoline simply resumes the original subroutine.
            void Redirect(int target,int original,int stub){
                int pos=stub-0xf800;
                if(BitConverter.ToUInt32(exe,pos+4)!=0)throw new InvalidDataException("Trùng mã menu");
                Word(exe,pos,Jump(original));
                Read(target/2352);
                if(BitConverter.ToUInt32(sector,target%2352)!=(Jump(original)|0x04000000))
                    throw new InvalidDataException($"Sai lệnh OVER2 {target:X}");
                Word(sector,target%2352,Jump(stub)|0x04000000);Write(target/2352);
            }
            Redirect(0x1727b0,0xc976c,0x15520);
            Redirect(0x17234c,0xc49dc,0x15528);
            Redirect(0x1729dc,0x36398,0x15530);
            Redirect(0x171438,0xc43dc,0x15538);
            Redirect(0x1715b8,0xc43dc,0x15538);
            Redirect(0x172954,0xc48d4,0x15540);
            Redirect(0x172818,0xcdb94,0x15548);
        }
        for(int j=0;j<NewSectors;j++){
            Read(lba+j);
            if(sector[18]!=8||sector.AsSpan(24,2048).ContainsAnyExcept((byte)48,(byte)0))throw new InvalidDataException("Vùng đệm không trống");
            Buffer.BlockCopy(exe,j*2048,sector,24,2048);Write(lba+j);
        }
        int call=0x17c264/2352,site=0x17c264%2352;
        Read(call);
        if(BitConverter.ToUInt32(sector,site)!=0x8e040018)throw new InvalidDataException("Sai OVER2");
        Word(sector,site,0x0c00553c);Word(sector,site+4,0x8e040018);Word(sector,site+8,0);Write(call);
        Read(22);
        void Both(int offset,int value){
            Word(sector,24+offset,(uint)value);
            BinaryPrimitives.WriteInt32BigEndian(sector.AsSpan(28+offset),value);
        }
        int filler=BitConverter.ToInt32(sector,24+96+2);
        if(filler>lba||BitConverter.ToInt32(sector,24+650)!=24||BitConverter.ToInt32(sector,24+658)!=302*2048)
            throw new InvalidDataException("Sai thư mục ISO");
        Both(106,(lba-filler)*2048);Both(650,lba);Both(658,exe.Length);Write(22);
    }
}
