param([string]$disc,[string]$z=(Resolve-Path ../.tools/zig*/zig.exe).Path,[switch]$scenes,[switch]$battles)
$ErrorActionPreference='Stop'
$env:ZIG_GLOBAL_CACHE_DIR="$PWD/obj/zig"
$def=if($scenes){'-DSCENES'}elseif($battles){'-DBATTLES'}else{'-DCARDS'}
foreach($f in 'duck-test.S','duck-test.c'){
 & $z clang -target mipsel-none-elf -march=mips1 -msoft-float -mno-abicalls -fno-pic -G0 -mno-check-zero-division -Os -fno-builtin -ffreestanding $def -Wall -c $f -o "obj/$f.o"
 if($LASTEXITCODE){throw $f}
}
(Get-Content skills.ld) -replace 'ENTRY\(impact\)','ENTRY(start)' -replace '0x80290000','0x801c0000' | Set-Content obj/duck.ld
& $z ld.lld -T obj/duck.ld --oformat=binary obj/duck-test.S.o obj/duck-test.c.o -o obj/duck-test.bin
if($LASTEXITCODE){throw 'driver'}
node duck-test.cjs $disc
if($LASTEXITCODE){throw 'fixture'}
