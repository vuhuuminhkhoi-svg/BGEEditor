const fs=require('fs');
const fd=fs.openSync(process.argv[2],"r");
function sector(n){
 const b=Buffer.alloc(2048);fs.readSync(fd,b,0,2048,n*2352+24);return b;
}
const dir=sector(22),base=dir.readUInt32LE(650),exe=Buffer.concat(Array.from({length:dir.readUInt32LE(658)/2048},(_,i)=>sector(base+i)));
const game=exe.subarray(2048),ext=game.subarray(0x97000);
let classes=[];
for(let i=0;i<34;i++){
 const p=(game.readUInt32LE(0x99960-65536+(112+i)*48)&0x1fffff)-65536;
 const name=game.toString("ascii",p,game.indexOf(0,p));
 const frames=Array.from({length:8},(_,j)=>{
  const packet=0x10000+(8*i+j)*1024;
  return Buffer.concat([ext.subarray(packet+12,packet+44),ext.subarray(packet+56,packet+568)]).toString("base64")
 });
 const actions=Array.from({length:5},(_,j)=>{
  let entries=[];
  for(let k=0x1000+512*i+64+64*j;ext.readUInt32LE(k);k+=8){
   const ptr=(ext.readUInt32LE(k)&65535);
   entries.push([(ptr%64)/8,ext[k+4],ext.readInt8(ptr)+16,ext.readInt8(ptr+1)+32]);
  }
  return entries
 });
 const skills=[];
 for(let j=0;j<3;j++){
  const pos=0xe000+(3*i+j)*12;
  if(!ext[pos+8])continue;
  let n=ext[pos+7],p=0xe500+n*32;
  skills.push(ext.toString("ascii",p,ext.indexOf(0,p)));
  const seq=[];
  for(let z=0;z<3;z++){
   let packet=0x10000+(272+n*3+z)*1024;
   seq.push([frames.length,6,0,0]);
   frames.push(Buffer.concat([ext.subarray(packet+12,packet+44),ext.subarray(packet+56,packet+568)]).toString("base64"));
  }
  actions.push(seq);
 }
 classes.push({name,frames,actions,skills});
}
fs.closeSync(fd);
fs.writeFileSync(process.argv[3],fs.readFileSync('viewer-template.html','utf8').replace('/*ROSTER*/',JSON.stringify(classes).replaceAll("<","\\u003c")));
