static class Checks {
    public static void Run(string dest){
        var b=Disc.Load(Disc.DefaultDir,1);
        var tables=Disc.Tables(b);
        Dictionary<int,Field> fields=[];
        Dictionary<int,int> changes=[];
        foreach(var t in tables){
            Console.WriteLine($"{t.Name} {t.Names.Length} {t.Names[0]} - {t.Names[^1]}");
            for(int i=0;i<t.Names.Length;i++)
                foreach(var f in t.Fields){
                    int p=t.Address(i,f), v=Disc.Read(b,p,f.Word);
                    fields.Add(p,f);
                    if(v>f.Max||v<f.Min)Console.WriteLine($"Range {t.Name} {i} {f.Label} {v}");
                }
            var field=t.Fields[^1];
            int last=t.Address(t.Names.Length-1,field);
            changes[last]=Disc.Read(b,last,field.Word)^1;
        }
        changes[0x1a628c]=69;
        if(b[0x1a628c]!=64||tables[0].Names[0]!="Lance")throw new Exception();
        foreach(int sector in fields.Keys.Select(p=>p/2352).Distinct()){
            var raw=b.AsSpan(sector*2352,2352);
            var copy=raw.ToArray();
            Disc.Repair(copy);
            if(!raw.SequenceEqual(copy))throw new Exception($"ECC {sector}");
        }
        Console.WriteLine($"Validated {fields.Count} fields");
        var project=Mod.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Rise-Variants.json")));
        var extra=project.Compile(b);
        Mod.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Rise-Branches.json"))).Compile(b);
        if(dest=="quick")return;
        string folder=Disc.Export(Disc.DefaultDir,dest,changes,fields,project);
        Console.WriteLine(folder);
        for(int d=1;d<=2;d++){
            using var src=File.OpenRead(Path.Combine(Disc.DefaultDir,Disc.FileName(d)));
            using var dst=File.OpenRead(Path.Combine(folder,$"BGE-Mod-Disc{d}.bin"));
            var a=new byte[2352*800];var c=new byte[a.Length];
            src.ReadExactly(a);dst.ReadExactly(c);
            Disc.Repair(a.AsSpan(Disc.SkipTextCheck(a)*2352,2352));
            foreach(int s in changes.Keys.Concat(extra.Keys).Select(k=>k/2352).Distinct()){
                var actual=c.AsSpan(s*2352,2352);
                var repaired=actual.ToArray(); Disc.Repair(repaired);
                if(!actual.SequenceEqual(repaired))throw new Exception("checksum");
            }
            foreach(var (p,v) in extra){
                if(!changes.ContainsKey(p)&&c[p]!=v)throw new Exception("patch");
                if(!changes.ContainsKey(p))c[p]=a[p];
            }
            foreach(var (p,v) in changes){
                if(Disc.Read(c,p,fields[p].Word)!=v)throw new Exception("value");
                c[p]=a[p];if(fields[p].Word)c[Disc.At(p,1)]=a[Disc.At(p,1)];
                int start=p/2352*2352;

                var check=c.AsSpan(start,2352);
                Disc.Repair(check);
            }
            foreach(int k in extra.Keys.Select(k=>k/2352).Distinct())Disc.Repair(c.AsSpan(k*2352,2352));
            if(!a.SequenceEqual(c)||src.Length!=dst.Length)throw new Exception("diff");
            while(src.Position<src.Length){
                int n=src.Read(a);dst.ReadExactly(c.AsSpan(0,n));
                if(!a.AsSpan(0,n).SequenceEqual(c.AsSpan(0,n)))throw new Exception("tail");
            }
        }
        Console.WriteLine("PASS");
    }
}
