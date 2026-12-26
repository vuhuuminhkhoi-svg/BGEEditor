const assert=require('node:assert/strict'),fs=require('fs');
module.exports=(mem,run,r,json,exe,read)=>{
 const defs=JSON.parse(fs.readFileSync(json)),base=0xafc58,a=base,d=base+96,b=base+192;
 const ram=p=>0x80000000+p,word=p=>mem.readUInt32LE(p),half=p=>mem.readUInt16LE(p),set=(p,v)=>mem.writeUInt16LE(v,p);
 const fx=u=>0x206000+(u&8191),records=0x20e000;
 for(let i=0;i<6;i++)assert.equal(word([0x36ed4,0x386ec,0x390a8,0x367ac,0x3a6d0,0x3c068][i]),0x0c0a4000+i*2);
 let hashes=new Set();
 for(const s of defs){
  const p=records+((s.Id-112)*3+s.Kind)*12;
  assert.deepEqual([half(p),half(p+2),half(p+4),mem[p+6],mem[p+7],mem[p+8],mem[p+9]],[s.Power,s.Extra,s.MP,s.Turns,s.Index,+s.Enabled,+s.Magic]);
  for(let j=0;j<3;j++){
   let f=272+s.Index*3+j,src=0x210000+1024*f,part=0x29e000+16*f;
   require('./test-pose.cjs')(mem,part,src);
   hashes.add(mem.subarray(src+12,src+4*mem[src]).toString('hex'));
   r[3]=0x00112233;r[5]=0x140000;r[20]=ram(part+15);
   run(0x1e7e8,0x1e7f0);
   let dst=word(0x140070)&0xffffff;
   assert(mem.subarray(dst+4,dst+4+4*mem[src]).equals(mem.subarray(src,src+4*mem[src])));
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
 const write=(p,v)=>mem.writeUInt32LE(v>>>0,p);
 let blocked=0; // native flag: 1 = out of range
 const menu=0x205800,phase=0xa6854,buttons=0xa67b4;
 // Capture strings while executing the original glyph and panel routines.
 for(const addr of [0x21918,0xcb42c]){
  write(addr,0x03e00008);write(addr+4,0);
 }
 function key(v,count=1,end=0xc4eb4){
  write(buttons,v);write(0xa67c0,0x80140000);
  write(0xa67a0,ram(0x141000));write(0xa6754,ram(0x142000));write(0xa676c,ram(0x145000));write(0xa6738,ram(0x146000));
  r[28]=ram(0xa5fc8);
  r[4]=count;r[20]=ram(0xe7f00);mem[0xe7f00]=blocked;
  let lines=[];
  run(0xc4eac,end,pc=>{
   if(pc===0x20470){let at=r[4]&0x7fffff;lines.push(mem.toString('ascii',at,mem.indexOf(0,at)))}
  });
  return lines;
 }
 function open(){
  write(phase,0);write(0xa6b84,ram(a));
  let lines=key(0);assert(word(0xa6754)>ram(0x142000));assert(lines.includes("ACTIVE SKILL"));return lines;
 }
 const toSupport=()=>{for(let i=0;i<5&&word(menu+12)!==2;i++)key(0x4000);assert.equal(word(menu+12),2);};
 function damage(){
  const lines=open();key(0x4000);key(32);
  assert.equal(word(phase),0xffffffff);assert.equal(word(menu),ram(a));
  assert.equal(word(0xa6834),0);return lines;
 }
 function confirm(){
  r[4]=ram(a);r[5]=ram(d);r[2]=0x800f0000;
  run(0xc540c,0x36398);assert.equal(word(menu+4),ram(a));
 }
 function selected(i=0){damage();confirm();return hit(i);}
 function hit(i=0){
  let site=[0x36ed4,0x386ec,0x390a8][i];r[4]=ram(d);r[[18,19,21][i]]=ram(a);r[19]=i===1?ram(a):100;r[20]=100;r[22]=0;
  run(site,0x37a94);assert.equal(r[4]>>>0,ram(d));return r[5];
 }
 function tick(u){r[16]=ram(u);run(0x3a6d0,0x3a6d8);assert.equal(r[3],1000);}
 for(let id=112;id<146;id++){
  init(id);
  runInit();
  let k=defs.find(s=>s.Id==id&&s.Kind==1),cost=k.MP*(id==140?.8:1);
  let lines=damage();assert(lines.includes(k.Name.slice(0,22)));
  assert.equal(half(a+44),500);confirm();
  let dmg=hit();assert.equal(word(menu+4),0);
  assert(dmg>0&&dmg<=999,id+' damage '+dmg);
  assert.equal(half(a+44),500-cost,id+' MP');
  assert.equal(mem[fx(a)+2],k.Index,id+' FX');
  mem.writeUInt32LE(word(0x99960+id*48+32),a+16);
  r[16]=ram(a);
  for(let f=0;f<18;f++){
   run(0xcd864,0x1e264);
   assert.equal(r[4]>>>0,ram(0x29e000+16*(272+3*k.Index+Math.floor(f/6))),id+' frame '+f);
  }
  init(id);set(a+44,0);hit();assert.equal(half(a+44),0);
  init(id);tick(a);let support=defs.find(s=>s.Id==id&&s.Kind==2);
  assert.equal(half(a+44),500,'passives only on tick');
  if(support){
   let lines=open();assert(lines.includes(support.Name.slice(0,22)));toSupport();key(32);
   assert.equal(word(phase),8);assert.equal(half(a+44),500);key(64);
   assert.equal(word(phase),7);assert.equal(half(a+44),500);
   key(32);key(32);assert.equal(word(0xa692c),100);assert.equal(word(0xa6994),3);
  }
  assert.equal(half(a+44),500-(support?support.MP*(id==140?.8:1):0),id+' support');
  if(support)assert.equal(mem[fx(a)+2],support.Index);
 }
 function runInit(){r[17]=ram(a);run(0x3c068,0x3c114);assert.equal(r[4]>>>0,ram(a))}
 init(1);assert.equal(hit(),100);
 init(1,128);assert.equal(hit(),80);
 init(1,143);assert.equal(hit(1),80);
 // Full OVER2 dispatch, from attack command through the menu and into targeting.
 function dispatch(id){
  init(id);r[28]=ram(0xa5fc8);
  write(0xa6b84,ram(a));write(0xa6bc0,ram(0x99960+48*id));
  write(0xa6b00,1);write(0xa69a4,1);write(0xa696c,4);write(0xa6998,0);
  r[31]=0x110000;run(0xc40c8,0xc40d0);assert.equal(r[2],1);
  function frame(v,end=0x110000){
   write(buttons,v);write(0xa67c0,ram(0x140000));write(0xa6754,ram(0x142000));write(0xa676c,ram(0x145000));write(0xa6738,ram(0x146000));
   r[31]=0x110000;run(0xc4df0,end,pc=>{if(pc===0x110000&&end!==pc)throw Error([id,word(phase),word(0xe7ef0),word(menu),word(0xa6998),word(0xa6834)].join(' '))});
  }
  frame(0);assert.equal(word(phase),7);
  if(word(menu+12)===0)frame(0x4000);assert.equal(word(menu+12),1);
  frame(32,0xc976c);assert.equal(word(menu),ram(a));assert.equal(half(a+44),500);
  if(id===116)assert.equal(r[6],3);
  if(id===140){assert.equal(word(0xa6b24),0x39);assert.equal(r[6],3);}
 }
 for(let id=112;id<=145;id++){
  dispatch(id);
  r[29]=ram(0x1fff00);r[28]=ram(0xa5fc8);
  r[4]=ram(a);r[5]=ram(d);r[2]=0x800f0000;
  set(d+4,2);mem[a+64]=90;mem[d+64]=50;
  mem[a+70]=mem[a+71]=mem[d+70]=mem[d+71]=255;
  mem[a+67]=mem[d+67]=20;
  write(0xa6b64,0);mem[0xb0c18]=1;
  run(0xc540c,0xc5414);
  const cost=defs.find(s=>s.Id===id&&s.Kind===1).MP;
  assert.equal(half(a+44),500-(id===140?96:cost),'native MP '+id);
  assert(half(d+42)<1000,'native damage '+id);
 }
 console.log('34 OVER2 attack commands, input, glyphs and target dispatch OK');
 for(let id=0;id<112;id++){init(id);write(0xa6b84,ram(a));write(phase,0);
  // Final-tier monsters open the art menu, everyone else the original list.
  if(mem[0x2a0000+id]){key(0);assert.equal(word(phase),7);}else key(0,1,0xc49dc);}
 init(112);open();key(32);key(0,1,0xc49dc);assert.equal(hit(),100);
 init(112);open();key(64);assert.equal(word(0xa6834),0xffffffff);assert.equal(hit(),100);
 init(112);set(a+44,10);open();key(0x4000);assert(key(32).includes("Not enough MP"));assert.equal(word(menu),0);
 init(130);mem[d+32]=12;open();toSupport();assert(key(32).includes('No target'));
 assert.equal(word(phase),7);assert.equal(half(a+44),500);
 init(120);set(a+44,1);open();toSupport();assert(key(32).includes('Not enough MP'));
 assert.equal(word(phase),7);assert.equal(half(a+44),1);
 init(112);damage();run(0xc5384,0xc48d4);assert.equal(word(menu),0);
 init(112);damage();assert.equal(hit(),100);assert.equal(half(a+44),500);
 init(112);damage();confirm();run(r[31]&0x7fffff,0xc5414);assert.equal(hit(),100);
 init(112);assert.equal(selected(),160);assert.equal(hit(),100);
 init(117);assert.equal(selected(),195);
 init(130);assert.equal(selected(2),200);
 init(113);set(a+42,500);assert.equal(selected(),180);assert.equal(half(a+42),495);
 init(141);set(a+42,500);tick(a);assert.equal(half(a+42),620);
 init(1,139);set(d+42,50);r[4]=ram(d);r[18]=ram(a);r[19]=100;r[22]=0;run(0x36ed4,0x36edc);assert.equal(half(d+42),300);
 function accuracy(id){
  init(id);r[18]=ram(a);r[17]=ram(d);r[4]=ram(a);r[5]=ram(d);r[6]=70;r[2]=0;r[7]=0;
  run(0x367ac,0x367b4);return r[2];
 }
 assert.equal(accuracy(114),80);assert.equal(accuracy(1),70);
 function range(id){
  init(id);mem.writeUInt32LE(ram(a),0xa6b84);if(id>=112)damage();r[6]=1;
  run(0x15520,0xc976c);return r[6];
 }
 assert.equal(range(116),3);assert.equal(range(131),4);assert.equal(range(1),1);
 function counter(id){
  init(id);if(id>=112)selected();else hit();r[17]=ram(a);r[4]=1;r[5]=r[6]=r[7]=0;
  run(0x36434,0x3643c);return r[2];
 }
 assert.equal(counter(118),2);assert.equal(counter(1),1);
 init(133);selected();assert.equal(half(d+4)&16,16);
 for(let n=0;n<4;n++)tick(d);assert.equal(half(d+4)&16,0);
 init(112);set(a+44,0);mem[b+41]=132;assert.equal(hit(),115);
 init(112);set(a+44,0);mem[b+41]=112;mem[b+37]=1;assert.equal(hit(),85);
 init(112);const active=records+12;set(active,220);assert.equal(selected(),220);set(active,160);
 mem[active+8]=0;init(112);assert.equal(hit(),100);mem[active+8]=1;
 assert.equal(hashes.size,240);
 // AI execution sites in the resident program. No hidden MP change on fallback.
 function ai(mode=0,end){
  r[28]=ram(0xa5fc8);write(0xa6b84,ram(a));write(0xa6b24,14);
  write(0xa6b64,0);mem[0xb0c18]=1;set(d+4,2);
  mem[a+64]=90;mem[d+64]=50;
  mem[a+70]=mem[a+71]=mem[d+70]=mem[d+71]=255;
  mem[a+67]=mem[d+67]=20;
  r[4]=ram(a);r[5]=ram(d);
  const site=[0x3f904,0x3f8cc,0x3f8e8][mode];
  run(site,end||site+8);
 }
 for(let id=0;id<112;id++)for(let i=0;i<3;i++){
  init(id);ai(i,[0x36398,0x38954,0x38258][i]);assert.equal(half(a+44),500);
 }
 for(const s of defs.filter(s=>s.Kind===1)){
  init(s.Id);set(d+60,4000);ai();
  assert.equal(half(a+44),500-(s.Id===140?96:s.MP),'AI attack '+s.Id);
  assert(mem.readInt16LE(d+42)<1000,'AI damage '+s.Id);
  init(s.Id);set(a+44,0);ai(0,0x36398);
 }
 for(const s of defs.filter(s=>s.Kind===2)){
  init(s.Id);set(a+42,350);set(b+42,400);mem[b+64]=90;
  ai();assert.equal(half(a+44),500-(s.Id===140?72:s.MP),'AI support '+s.Id);
  assert.equal(half(d+42),1000);
  assert.equal(mem[fx(a)+2],s.Index);
 }
 for(let mode of [1,2]){init(140);set(d+42,300);ai(mode);assert.equal(half(a+44),404);}
 function addUnit(id,side,x){
  let u=b+96;mem[u]=1;mem[u+41]=id;mem[u+37]=side;mem[u+32]=x;set(u+42,400);set(u+60,1000);return u;
 }
 init(120);mem[b+32]=2;let far=addUnit(61,0,4);
 open();toSupport();let labels=key(32);assert(labels.includes("Hits"));
 assert.equal(word(menu+16),ram(a));key(0x4000);assert.equal(word(menu+16),ram(b));key(32);
 assert.equal(half(far+42),600);
 init(145);let other=addUnit(61,1,2);
 open();toSupport();key(32);key(0x4000);assert.equal(word(menu+16),ram(other));key(32);
 assert.equal(mem[0x205000+19*3+10],3);assert.equal(mem[0x205000+19+10],0);
 init(120);damage();mem[0xe7c55]=1;mem[0xe7c56]=0;
 write(0xa6ab4,0);write(0xa6ab8,0);
 let seen=false;
 // Suppress native sprite facing update, independent of the preview.
 write(0xcdb94,0x03e00008);write(0xcdb98,0);
 run(0xc5248,0xc5250,pc=>{if(pc===0x20470&&mem.toString('ascii',r[4]&0x7fffff,(r[4]&0x7fffff)+4)==='Hits')seen=true;});
 assert(seen);
 console.log('AI 34 damage / 12 support, MP fallback, 112 native routes, manual targets and AoE OK');
 // Mastery uses knight identity, independently of the battle position and class.
 const profile=0x20b000;
 function mastery(c,n){
  const bit=c<60?9*c:540+5*(c-60),p=profile+(bit>>3),shift=bit%8,mask=c<60?511:31;
  if(n!==undefined)set(p,(half(p)&~(mask<<shift))|(n<<shift));
  return (half(p)>>shift)&mask;
 }
 function knight(id=1,level=20){
  init(id);mem[a]=3;mem[a+67]=level;runInit();
 }
 knight();assert.equal(mastery(1),5);
 for(let i=0;i<30;i++)hit();
 assert.equal(mastery(1),50);
 for(const [value,n] of [[49,100],[50,103],[120,105],[200,108],[300,108]]){
  mastery(1,value);assert.equal(hit(),n);
 }
 knight(112);assert.equal(mastery(44),5);assert.equal(mastery(1),300);
 mastery(44,299);hit();assert.equal(mastery(44),300);
 mastery(45,300);open();key(0x2000);assert.equal(word(phase),10);
 key(0x2000);assert.equal(mastery(60),2); // current class is excluded
 key(0x4000);key(0x2000);assert.equal(mastery(61),17);
 key(64);assert.equal(word(phase),7);
 for(let level of [9,10,19,20]){
  knight(2,level);set(a+42,500);hit();assert.equal(half(a+42),level>=10?512:500);
 }
 for(let i=0;i<60;i++)mastery(i,300);
 // An original class sits in native phase 2 while its attack list is open.
 knight(0);write(0xa6b84,ram(a));write(phase,2);key(0x2000);assert.equal(word(phase),10);
 key(64);assert.equal(word(phase),2);
 // The art menu opens first. Normal attack leads on to the original list, and
 // with nothing in range the Unique row is still there. Mastery opens directly
 // only for a knight whose arts are all switched off.
 const uniqueOn=0x2a0100+5,ultimateOn=uniqueOn+114*56,kept=mem[ultimateOn];
 blocked=0;knight(0);write(phase,0);key(0);assert.equal(word(phase),7);assert.equal(word(menu+12),0);
 key(32);assert.equal(word(phase),9);key(0,1,0xc49dc);
 blocked=1;knight(0);write(phase,0);key(0);assert.equal(word(phase),7);assert.equal(word(menu+12),3);
 mem[uniqueOn]=mem[ultimateOn]=0;
 knight(0);write(phase,0);key(0);assert.equal(word(phase),10);blocked=0;
 mem[uniqueOn]=1;mem[ultimateOn]=kept;
 mastery(60,0);mastery(61,0);knight(0);write(phase,0);write(0xa6b84,ram(a));key(0x2000);
 for(let p=1;p<=23;p++){key(0x2000);assert.equal(mastery(60),p);}
 key(0x2000);assert.equal(mastery(60),0);
 mastery(61,21);mem[a+74]=1;runInit();assert.equal(mem[a+73],5);
 knight(1,19);mem[a+74]=1;runInit();assert.equal(mem[a+73],4);
 mastery(61,22);knight(120);selected();assert.equal(half(a+44),406);
 for(const [site,reg,actor] of [[0x382d4,20,19],[0x389d0,19,18]]){
  knight(10);set(a+44,200);r[4]=ram(a);r[actor]=ram(a);r[reg]=100;
  run(site,0x376f4);assert.equal(half(a+44),215);
 }
 mem.fill(0,profile,profile+69);knight(1);mem[d]=3;mem[d+40]=3;set(d+42,20);
 mem[0xaec19]=0;mem[0x962fc]=7;hit();assert.equal(mastery(1),50);
 console.log("Mastery ranks, cap, 23 passives, level gates, movement, MP rebate and castle OK");
 require('./test-arts.cjs')({mem,run,r,init,key,hit,confirm,runInit,word,half,write,set,ram,a,d,b,menu,phase,fx,fs,ai,addUnit,defs,
  file:require('path').join(require('path').dirname(json),'Rise-Arts.json')});
 const orig=fs.openSync((process.env.BGE_DIR||'H:/PSP/BGE VH/BGE VH')+'/Brigandine - Grand Edition (Japan) (Disc '+process.argv[2].match(/Disc(\d)/)[1]+').bin','r');
 const sectors=Buffer.alloc(302*2352);fs.readSync(orig,sectors,0,sectors.length,24*2352);
 const clean=Buffer.concat(Array.from({length:302},(_,j)=>sectors.subarray(j*2352+24,j*2352+2072)));
 const offset=p=>p-0xf800;
 assert(clean.subarray(offset(0x999ec),offset(0x999ec)+5376).equals(mem.subarray(0x99960,0x99960+5376)));
 assert(clean.subarray(offset(0x9b4c0),offset(0x9c514)).equals(exe.subarray(offset(0x9b4c0),offset(0x9c514))));
 console.log('34 damage, 12 support, passive samples, 240 FX DMA, original records OK');
}
