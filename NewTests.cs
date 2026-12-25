static class NewTests {
 public static readonly Addition[] Example=[new(0,6,30,145),new(1,7,30,140),new(22,48,20,120),new(23,47,20,120),new(18,56,20,115)];
 public static void Check(string dest,bool all=false){
    byte[] b=new byte[2352*1800];
    using var src=File.OpenRead(Path.Combine(Disc.DefaultDir,Disc.FileName(1)));src.ReadExactly(b);
    if(all){
        var patched=(byte[])b.Clone();
        FullRoster.Apply(patched);
        foreach(var (a,z,length) in new[]{(0x999ec,FullRoster.Base,112*48),(0x9aeec,FullRoster.Summon,68*16),(0x9c5b4,FullRoster.Growth,112*5),(0x9b32c,FullRoster.Jobs,36),(0x9b4c0,0x9b4c0,0x1080)})
            for(int k=0;k<length;k++)if(b[Independent.Ram(a+k)]!=patched[Independent.Ram(z+k)])throw new Exception($"Original table {a:X}");
        HashSet<string> images=[];
        for(int i=0;i<34;i++)for(int f=0;f<3;f++){
            int addr=FullRoster.Motions+i*136+64+8*f;
            int page=(patched[Independent.Ram(addr+7)]>>1&31)-21;
            int x=patched[Independent.Ram(addr+2)],y=patched[Independent.Ram(addr+3)];
            var bytes=Enumerable.Range(0,72).Select(k=>patched[Independent.Spr(page,544+(y+k/6)*128+x/2+k%6)]).ToArray();
            if(!bytes.Any(v=>v!=0)||!images.Add(Convert.ToHexString(bytes)))throw new Exception($"Frame {i}/{f}");
        }
        Console.WriteLine("Original tables and 102 distinct frames OK");
    }else foreach(int art in Enumerable.Range(0,34)){
        var c=(byte[])b.Clone();
        int from=Independent.Templates[art];
        Independent.Apply(c,[new(art,from,20,128)]);
        if(!c.AsSpan(0xac644,0xadda4-0xac644).SequenceEqual(b.AsSpan(0xac644,0xadda4-0xac644)))throw new Exception("class");
    }
    Console.WriteLine("34 templates OK");
    if(dest=="quick")return;
    string folder=Disc.Export(Disc.DefaultDir,dest,[],[],null,all?null:Example,all);
    Console.WriteLine(folder);
    for(int d=1;d<=2;d++){
        using var input=File.OpenRead(Path.Combine(Disc.DefaultDir,Disc.FileName(d)));
        using var output=File.OpenRead(Path.Combine(folder,$"BGE-Mod-Disc{d}.bin"));
        byte[] result=new byte[b.Length];
        input.ReadExactly(b);output.ReadExactly(result);
        var sectors=all?FullRoster.Apply(b):Independent.Apply(b,Example);
        sectors.Add(Disc.SkipTextCheck(b));
        foreach(int s in sectors)Disc.Repair(b.AsSpan(s*2352,2352));
        if(!result.SequenceEqual(b)||input.Length!=output.Length)throw new Exception("patch");
        while(input.Position<input.Length){
            int n=input.Read(b);output.ReadExactly(result.AsSpan(0,n));
            if(!b.AsSpan(0,n).SequenceEqual(result.AsSpan(0,n)))throw new Exception("tail");
        }
        Console.WriteLine($"Disc {d} OK {sectors.Count} sectors");
    }
 }
}
