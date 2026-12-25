const fs=require('fs'),assert=require('assert');
const file=fs.openSync(process.argv[2],'r');
function read(lba,len){
 const out=Buffer.alloc(len);
 for(let i=0;i<len;i+=2048)assert.equal(fs.readSync(file,out,i,2048,(lba+i/2048)*2352+24),2048);
 return out;
}
const dir=read(22,2048),exe=read(dir.readUInt32LE(650),dir.readUInt32LE(658)),out=Buffer.alloc(0x1d0000-0xf800);
assert.equal(exe.readUInt32LE(16),0x800a6800);
exe.copy(out);
const test=fs.readFileSync('obj/duck-test.bin');
assert(test.length<65536&&exe.length<=0x18e000-0xf800);
read(616,204800).copy(out,0x18e000-0xf800);
test.copy(out,0x1c0000-0xf800);
let patches=0;
for(let p=0xa6800-0xf800;p<0xa7000-0xf800;p+=4)if(out.readUInt32LE(p)==0x0801b13b){
 out.writeUInt32LE(0x08070000,p);patches++;
}
assert.equal(patches,1);
out.writeUInt32LE(out.length-2048,28);
fs.writeFileSync('obj/duck-test.exe',out);
