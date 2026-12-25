const assert=require('node:assert/strict'),fs=require('fs');
module.exports=(mem,run,r,json,exe,read)=>{
 const defs=JSON.parse(fs.readFileSync(json)),base=0xafc58,a=base,d=base+96,b=base+192;
 const ram=p=>0x80000000+p,word=p=>mem.readUInt32LE(p),half=p=>mem.readUInt16LE(p),set=(p,v)=>mem.writeUInt16LE(v,p);
 const fx=u=>0x206000+(u&8191),records=0x20e000;
 for(let i=0;i<6;i++)assert.equal(word([0x36ed4,0x386ec,0x390a8,0x367ac,0x3a6d0,0x3c068][i]),0x0c082400+i*2);
 let hashes=new Set();
 for(const s of defs){
  const p=records+((s.Id-112)*3+s.Kind)*12;
  assert.deepEqual([half(p),half(p+2),half(p+4),mem[p+6],mem[p+7],mem[p+8],mem[p+9]],[s.Power,s.Extra,s.MP,s.Turns,s.Index,+s.Enabled,+s.Magic]);
  for(let j=0;j<3;j++){
   let f=272+s.Index*3+j,src=0x210000+1024*f;
   hashes.add(mem.subarray(src+12,src+568).toString('hex'));
   r[3]=0x00112233;r[5]=0x140000;r[20]=ram(0x208007+8*f);
   run(0x1e7e8,0x1e7f0);
   let dst=word(0x140070)&0xffffff;
   assert(mem.subarray(dst+4,dst+576).equals(mem.subarray(src,src+572)));
  }
 }
 console.log(hashes.size,'unique FX frames');
 function init(id,enemy=1){
  mem.fill(0,a,a+42*96);mem.fill(0,0x205000,0x208000);
  for(let u of [a,d,b]){
   mem[u]=1;mem[u+37]=+(u===d);mem[u+41]=u===a?id:u===d?enemy:60;
   set(u+42,1000);set(u+44,500);set(u+60,1000);set(u+62,500);mem[u+32]=u===d?1:0;
   mem[u+65]=50;mem[u+73]=4;
  }
  r.fill(0);r[29]=ram(0x1fff00);
 }
 function hit(i=0){
  let site=[0x36ed4,0x386ec,0x390a8][i];r[4]=ram(d);r[[18,19,21][i]]=ram(a);r[19]=i===1?ram(a):100;r[20]=100;r[22]=0;
  run(site,0x37a94);assert.equal(r[4]>>>0,ram(d));return r[5];
 }
 function tick(u){r[16]=ram(u);run(0x3a6d0,0x3a6d8);assert.equal(r[3],1000);}
 for(let id=112;id<146;id++){
  init(id);
  runInit();
  let k=defs.find(s=>s.Id==id&&s.Kind==1),cost=k.MP*(id==140?.8:1);
  let dmg=hit();
  assert(dmg>0&&dmg<=999,id+' damage '+dmg);
  assert.equal(half(a+44),500-cost,id+' MP');
  assert.equal(mem[fx(a)+2],k.Index,id+' FX');
  mem.writeUInt32LE(word(0x99960+id*48+32),a+16);
  r[16]=ram(a);
  for(let f=0;f<18;f++){
   run(0xcd864,0x1e264);
   assert.equal(r[4]>>>0,ram(0x208880+24*k.Index+8*Math.floor(f/6)),id+' frame '+f);
  }
  init(id);set(a+44,0);hit();assert.equal(half(a+44),0);
  init(id);tick(a);let support=defs.find(s=>s.Id==id&&s.Kind==2);
  assert.equal(half(a+44),500-(support?support.MP*(id==140?.8:1):0),id+' support');
  if(support)assert.equal(mem[fx(a)+2],support.Index);
 }
 function runInit(){r[17]=ram(a);run(0x3c068,0x3c114);assert.equal(r[4]>>>0,ram(a))}
 init(1);assert.equal(hit(),100);
 init(1,128);assert.equal(hit(),80);
 init(1,143);assert.equal(hit(1),80);
 init(112);assert.equal(hit(),160);
 init(117);assert.equal(hit(),195);
 init(130);assert.equal(hit(2),200);
 init(113);set(a+42,500);assert.equal(hit(),180);assert.equal(half(a+42),495);
 init(141);set(a+42,500);tick(a);assert.equal(half(a+42),620);
 init(1,139);set(d+42,50);r[4]=ram(d);r[18]=ram(a);r[19]=100;r[22]=0;run(0x36ed4,0x36edc);assert.equal(half(d+42),300);
 function accuracy(id){
  init(id);r[18]=ram(a);r[17]=ram(d);r[4]=ram(a);r[5]=ram(d);r[6]=70;r[2]=0;r[7]=0;
  run(0x367ac,0x367b4);return r[2];
 }
 assert.equal(accuracy(114),80);assert.equal(accuracy(1),70);
 function range(id){
  init(id);mem.writeUInt32LE(ram(a),0xa6b84);r[6]=1;
  run(0x15520,0xc976c);return r[6];
 }
 assert.equal(range(116),3);assert.equal(range(131),4);assert.equal(range(1),1);
 function counter(id){
  init(id);hit();r[17]=ram(a);r[4]=1;r[5]=r[6]=r[7]=0;
  run(0x36434,0x3643c);return r[2];
 }
 assert.equal(counter(118),2);assert.equal(counter(1),1);
 init(133);hit();assert.equal(half(d+4)&16,16);
 for(let n=0;n<4;n++)tick(d);assert.equal(half(d+4)&16,0);
 init(112);set(a+44,0);mem[b+41]=132;assert.equal(hit(),115);
 init(112);set(a+44,0);mem[b+41]=112;mem[b+37]=1;assert.equal(hit(),85);
 init(112);const active=records+12;set(active,220);assert.equal(hit(),220);set(active,160);
 mem[active+8]=0;init(112);assert.equal(hit(),100);mem[active+8]=1;
 assert.equal(hashes.size,240);
 const orig=fs.openSync((process.env.BGE_DIR||'H:/PSP/BGE VH/BGE VH')+'/Brigandine - Grand Edition (Japan) (Disc '+process.argv[2].match(/Disc(\d)/)[1]+').bin','r');
 const sectors=Buffer.alloc(302*2352);fs.readSync(orig,sectors,0,sectors.length,24*2352);
 const clean=Buffer.concat(Array.from({length:302},(_,j)=>sectors.subarray(j*2352+24,j*2352+2072)));
 const offset=p=>p-0xf800;
 assert(clean.subarray(offset(0x999ec),offset(0x999ec)+5376).equals(mem.subarray(0x99960,0x99960+5376)));
 assert(clean.subarray(offset(0x9b4c0),offset(0x9c514)).equals(exe.subarray(offset(0x9b4c0),offset(0x9c514))));
 console.log('34 damage, 12 support, passive samples, 240 FX DMA, original records OK');
}
