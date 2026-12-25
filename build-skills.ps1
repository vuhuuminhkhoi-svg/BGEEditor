param([string]$z=(Resolve-Path ../.tools/zig*/zig.exe).Path)
$ErrorActionPreference="Stop"
New-Item -ItemType Directory -Force obj | Out-Null
$env:ZIG_GLOBAL_CACHE_DIR="$PWD/obj/zig"
foreach($f in "skills.S","skills.c"){
 & $z clang -target mipsel-none-elf -march=mips1 -msoft-float -mno-abicalls -fno-pic -G0 -mno-check-zero-division -Os -fno-builtin -ffreestanding -Wall -c $f -o "obj/$f.o"
 if($LASTEXITCODE){throw $f}
}
& $z ld.lld -T skills.ld --oformat=binary obj/skills.S.o obj/skills.c.o -o skills.mips
if($LASTEXITCODE -or (Get-Item skills.mips).Length -gt 32768){throw "skills.mips"}
Get-Item skills.mips
