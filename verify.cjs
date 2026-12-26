// Limited R3000 test harness for the two menu routines in --test output.
const fs=require('node:fs'), assert=require('node:assert/strict');
const bin=Buffer.alloc(2000000);
fs.readSync(fs.openSync(process.argv[2],'r'),bin);
const mem=Buffer.alloc(0x200000);
function load(start,addr,n){
  for(let i=0;i<n;i++)mem[addr+i]=bin[start+i+304*Math.floor((start%2352-24+i)/2048)];
}
load(0x141a8,0x15000,2048);
load(0x14e85c,0xcc55c,0x100);
load(0x14df80,0xcbdb0,0x128);
load(0x14e838,0xcc538,36);
load(0xac644,0x999ec,112*48);
load(0xadda4,0x9aeec,68*16);
function run(id,level,existing=[id],ignore=0){
 const monster=id>=44&&!(id>=112&&id<=127),r=new Int32Array(32);
 r[4]=r[16]=0x1000;r[5]=ignore;r[17]=level;r[29]=0x2000;
 mem[0x1004]=mem[0x1008]=id;mem[0x1009]=level;
 mem.writeUInt32LE(existing.length,0xdc890);
 mem.set(existing,0xdc870);
 let pc=monster?0xcbdb0:0xcc538,next=pc+4,delayed;
 for(let count=0;pc&&count<500;count++){
  const v=mem.readUInt32LE(pc),op=v>>>26,s=r[v>>>21&31],t=v>>>16&31,d=v>>>11&31,imm=v<<16>>16,a=(s+imm)&0x1fffff;
  const u=r[t];let jump=next+4;
  if(delayed){r[delayed[0]]=delayed[1];delayed=null;}
  switch(op){
   case 0:switch(v&63){
    case 0:r[d]=u<<(v>>>6&31);break;
    case 8:jump=s&0x1fffff;break;
    case 33:r[d]=s+u;break;
    case 42:r[d]=s<u?1:0;break;case 43:r[d]=(s>>>0)<(u>>>0)?1:0;break;
    default:throw Error(v.toString(16));
   }break;
   case 2:case 3:if(op===3)r[31]=pc+8;jump=v*4&0x1fffff;break;
   case 4:case 5:case 7:if(op===4?s===u:op===5?s!==u:s>0)jump=pc+4+imm*4;break;
   case 9:r[t]=s+imm;break;
   case 10:r[t]=s<imm?1:0;break;
   case 13:r[t]=s|(v&65535);break;
   case 15:r[t]=imm<<16;break;
   case 35:case 36:delayed=[t,op===35?mem.readInt32LE(a):mem[a]];break;
   case 40:mem[a]=u;break;
   case 43:mem.writeInt32LE(u,a);break;
   default:throw Error(pc.toString(16)+' '+v.toString(16));
  }
  r[0]=0;pc=next;next=jump;
 }
 assert.equal(pc,0);
 const n=mem.readUInt32LE(0xdc890);
 if(monster)assert.equal(r[2],n-1);
 return Array.from(mem.subarray(0xdc870,0xdc870+n));
}
if(process.argv[3]==="full"){
 // The class screen must tell knights from monsters by the kind byte, not by class ID.
 const at=539*2352+24+Math.floor((0xcaf04-0xb6838)/2048)*2352+(0xcaf04-0xb6838)%2048;
 assert.equal(bin.toString("hex",at,at+12),"04008290010003240100422c");
 load(0xe5c8,0x10000,0x96800);
 const parents=[6,7,4,2,115,20,22,17,15,25,27,33,123,124,18,24,65,77,56,72,72,68,48,47,58,81,74,91,97,87,70,50,49,144];
 const frames=new Set(), motion=new Set(), names=new Set();
 const ptr=p=>mem.readUInt32LE(p)-0x80000000;
 for(let i=0;i<34;i++){
  const id=i+112,p=parents[i],lvl=[3,11,14,16,17,32].includes(i)?10:i<16&&i!==12&&i!==15?30:20;
  assert(run(p,lvl).includes(id),"missing "+id);
  assert(!run(p,lvl-1).includes(id),"early "+id);
  const rec=0x99960+48*id,base=ptr(rec+32),name=ptr(rec);
  names.add(mem.toString("ascii",name,mem.indexOf(0,name)));
  const attack=ptr(base+24);motion.add(attack);
  assert.equal(ptr(attack+24),ptr(rec+36));
  assert.equal(mem.readUInt32LE(attack+32),0);
  for(let k=0;k<4;k++){
    const fr=ptr(attack+8*k);
    assert.equal(mem.readUInt16LE(fr+4),0x0c0c);
    const page=(mem[fr+7]>>1&31)-21,x=mem[fr+2],y=mem[fr+3];
    assert(page>=0&&page<9&&x<=244&&y<=244); frames.add([page,x,y].join("/"));
  }
 }
 assert.equal(names.size,34);assert.equal(frames.size,102);assert.equal(motion.size,34);
 for(let i=98;i<=101;i++)assert(run(i,20).includes(140));
 assert.deepEqual(run(56,20),[56,61,130]);
 assert.deepEqual(run(77,10),[77,78,79,129]);
 assert.deepEqual(run(96,10),[96,97,98,99,100,101]);
 for(let i=112;i<146;i++)if(!parents.includes(i))assert.deepEqual(run(i,30),[i]);
 console.log("PASS 34 IDs, 102 frames, menu thresholds and extra branches");
 process.exit(0);
}
if(process.argv[3]==="independent"){
 load(0xe5c8,0x10000,0x96800);
 for(const [id,l,expected] of [[48,19,[48]],[48,20,[48,114]],[47,20,[47,115]],[56,20,[56,61,116]],[6,30,[6,112]],[7,30,[7,113]],[6,29,[6]],[114,30,[114]],[46,10,[46,48,47]],[75,10,[75,76,83]],[96,10,[96,97,98,99,100,101]]]){
  assert.deepEqual(run(id,l),expected);
 }
 for(let i=0;i<5;i++){
  const off=0x999ec+48*(112+i);
  const ptr=mem.readUInt32LE(off)&0x1fffff;
  assert.equal(mem.toString("ascii",ptr,mem.indexOf(0,ptr)),["Royal Knight","Dark Knight","Holy Pegasus","Darkness","Doppelganger"][i]);
  const frame=mem.readUInt32LE(off+36)&0x1fffff;
  assert.equal(mem.readUInt16LE(frame+4),0x2020);
 }
 console.log("Independent menu and frame pointers OK");
 process.exit(0);
}
for(const [id,l,expected] of [[48,19,[48]],[48,20,[48,83]],[76,20,[76,85,82,84]],[75,10,[75,76]],[83,30,[83]],[46,10,[46,48,47]],[96,10,[96,97,98,99,100,101]],[6,29,[6]],[6,30,[6,7]],[5,30,[5]]]){
 assert.deepEqual(run(id,l),expected);
}
assert.deepEqual(run(6,30,[6,2,7]),[6,2,7]);
assert.deepEqual(run(48,1,[48],1),[48,83]);
console.log('PASS menu simulation');
