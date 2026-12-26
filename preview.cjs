const fs=require('fs');
const fd=fs.openSync(process.argv[2],"r");
function sector(n){
 const b=Buffer.alloc(2048);fs.readSync(fd,b,0,2048,n*2352+24);return b;
}
const dir=sector(22),base=dir.readUInt32LE(650),exe=Buffer.concat(Array.from({length:dir.readUInt32LE(658)/2048},(_,i)=>sector(base+i)));
const game=exe.subarray(2048),ext=game.subarray(0x97000);
// Pose n on a 64x48 cell, feet at the bottom centre: 16 colors, then 4-bit texels.
const POSES=0x9e000;
function pose(n){
 const packet=0x10000+n*1024,cell=Buffer.alloc(32+64*48/2);ext.copy(cell,0,packet+12,packet+44);
 let from=packet+56;
 for(const part of [POSES+16*n,POSES+16*n+8]){
  const w=ext[part+4],h=ext[part+5],x=32+ext.readInt8(part),y=48+ext.readInt8(part+1);
  for(let b=0;b<h;b++)for(let a=0;a<w;a++){
   const i=b*w+a,X=x+a,Y=y+b,v=(ext[from+(i>>1)]>>(4*(i%2)))&15;
   if(v&&X>=0&&X<64&&Y>=0&&Y<48)cell[32+((Y*64+X)>>1)]|=v<<(4*(X%2));
  }
  from+=w*h/2+12;
 }
 return cell.toString("base64");
}
let classes=[];
for(let i=0;i<34;i++){
 const p=(game.readUInt32LE(0x99960-65536+(112+i)*48)&0x1fffff)-65536;
 const name=game.toString("ascii",p,game.indexOf(0,p));
 const frames=Array.from({length:8},(_,j)=>pose(8*i+j));
 const actions=Array.from({length:5},(_,j)=>{
  let entries=[];
  for(let k=0x1000+512*i+64+64*j;ext.readUInt32LE(k);k+=8){
   entries.push([((ext.readUInt32LE(k)&0x1fffff)-POSES)/16-8*i,ext[k+4],0,0]);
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
   seq.push([frames.length,6,0,0]);
   frames.push(pose(272+n*3+z));
  }
  actions.push(seq);
 }
 classes.push({name,frames,actions,skills});
}
fs.closeSync(fd);
fs.writeFileSync(process.argv[3],fs.readFileSync('viewer-template.html','utf8').replace('/*ROSTER*/',JSON.stringify(classes).replaceAll("<","\\u003c")));
