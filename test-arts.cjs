// Unique and Ultimate checks. Everything is read from the exported JSON, so a
// customised set is held to the same rules as the defaults.
const assert=require('node:assert/strict');
module.exports=t=>{
 const {mem,run,r,init,key,hit,confirm,word,half,write,set,ram,a,d,b,menu,phase,fs,ai,addUnit,fx}=t;
 const all=JSON.parse(fs.readFileSync(t.file)),monsters=all.filter(k=>k.Monster).map(k=>k.Owner);
 const table=0x2a0100,gauge=0x205a00,state=u=>0x205000+(u-a)/96*19;
 const slot=k=>k.Monster?228+monsters.indexOf(k.Owner):k.Owner+(k.Ultimate?114:0);
 const at=k=>table+56*slot(k),kinds=['VậtLý','Phép','HỗTrợ','SuyYếu'];
 const damages=k=>kinds.indexOf(k.Kind)<2;
 for(const k of all){
  const p=at(k);
  assert.equal(mem.toString('ascii',p+32,mem.indexOf(0,p+32)),k.Name);
  assert.deepEqual([half(p),half(p+2),mem[p+4],mem[p+5],mem[p+6],mem[p+8]],[k.MP,k.Power,kinds.indexOf(k.Kind),+k.Enabled,k.Range,k.Radius],k.Name);
 }
 function hero(id,level=20,cls=0){
  init(cls);mem[a]=3;mem[a+40]=id;mem[a+67]=level;
  set(a+42,600);set(a+60,1000);
 }
 function owner(k){
  if(k.Monster)init(k.Owner);else hero(k.Owner,20);
  if(k.Ultimate)mem[gauge]=100;
 }
 // Open the menu and walk down until the wanted row is selected.
 function go(row){
  write(phase,0);write(0xa6b84,ram(a));let lines=key(0);
  for(let i=0;i<5&&word(menu+12)!==row;i++)lines=key(0x4000);
  assert.equal(word(menu+12),row,'row '+row);return lines;
 }
 const rowOf=k=>k.Ultimate?4:3;
 const paid=k=>{if(k.Ultimate)assert(mem[gauge]<100,'gauge '+k.Name);else assert.equal(half(a+44),Math.min(500,500-k.MP+Math.floor(5*k.Burn/4)),'MP '+k.Name);if(k.MP)assert(half(a+44)<500,"free MP "+k.Name);};
 function use(k){
  const lines=go(rowOf(k));assert(lines.includes(k.Name),k.Name);
  if(damages(k)){
   key(32);assert.equal(word(phase),0xffffffff);assert.equal(word(menu+20),ram(at(k)));
   assert.equal(half(a+44),500);
   r[6]=1;r[29]=ram(0x1fff00);run(0x15520,0xc976c);assert(r[6]>=k.Range,'range '+k.Name);
   confirm();const n=hit();assert.equal(word(menu+20),0);return n;
  }
  key(32);assert.equal(word(phase),8,'target '+k.Name);
  key(64);assert.equal(word(phase),7);assert.equal(half(a+44),500);
  key(32);key(32);return 0;
 }
 let hurt=0,helped=0;
 for(const k of all.filter(k=>k.Enabled)){
  owner(k);set(d+60,4000);set(d+42,2000);
  const n=use(k);paid(k);
  if(damages(k)){assert(n>=60&&n<=2200,k.Name+' '+n);hurt++;}else helped++;
  if(k.Kind==='HỗTrợ'){
   const s=state(a);
   assert.equal(mem[s+5],k.Atk);assert.equal(mem[s+6],k.Def);assert.equal(mem[s+7],k.Ward);
   if(k.Heal)assert.equal(half(a+42),Math.min(1000,600+10*k.Heal));
  }
  if(damages(k)&&(k.Atk||k.Def))assert.equal(mem[state(a)+6],k.Def);
  if(k.Weak||k.Vuln||k.Blind)assert.deepEqual([...mem.subarray(state(d)+11,state(d)+14)],[k.Weak,k.Vuln,k.Blind],k.Name);
 }
 // A unit keeps its art when the class changes, including the expanded ones.
 for(const cls of [5,41,103,108,112,127])for(const id of [0,9,113]){
  hero(id,20,cls);use(all.find(k=>k.Owner===id&&!k.Monster&&!k.Ultimate));
 }
 const first=all.find(k=>!k.Ultimate&&damages(k)&&k.MP>0);
 hero(first.Owner);set(a+44,first.MP-1);go(3);assert(key(32).includes('Not enough MP'));assert.equal(word(menu),0);
 hero(first.Owner);go(3);key(32);run(0xc5384,0xc48d4);assert.equal(word(menu+20),0);
 // A native miss returns without the hit hook: nothing is paid or left armed.
 hero(first.Owner);go(3);key(32);confirm();run(r[31]&0x7fffff,0xc5414);
 assert.equal(half(a+44),500);assert.equal(word(menu+20),0);assert.equal(hit(),100);
 const curse=all.find(k=>k.Kind==='SuyYếu'&&!k.Monster);
 hero(curse.Owner);mem[d+32]=12;if(curse.Ultimate)mem[gauge]=100;go(rowOf(curse));assert(key(32).includes('No target'));
 // Splash: 75% on the second enemy, nothing on allies.
 const blast=all.find(k=>!k.Ultimate&&damages(k)&&k.Shape==='QuanhMụcTiêu');
 hero(blast.Owner);set(d+60,4000);set(d+42,4000);let near=addUnit(1,1,1);mem[near+33]=1;set(near+60,4000);set(near+42,4000);
 go(3);key(32);confirm();
 r[4]=ram(d);r[18]=ram(a);r[19]=r[20]=100;r[22]=0;run(0x36ed4,0x36edc);
 const main=4000-half(d+42),side=4000-half(near+42);
 assert(main>0&&Math.abs(side-main*.75)<=1,main+' / '+side);assert.equal(half(b+42),1000);
 // Rune Gauge: starts empty, fills from fighting, caps at 100, pays once.
 const tops=all.filter(k=>k.Ultimate&&k.Enabled),king=tops.find(k=>k.Owner===0&&!k.Monster);
 if(king){
  hero(0);t.runInit();assert.equal(mem[gauge],0);
  hit();assert.equal(mem[gauge],12,'ruler hit charge'); // 10 plus a quarter
  r[16]=ram(a);run(0x3a6d0,0x3a6d8);assert.equal(mem[gauge],19,'round charge');
  for(let i=0;i<12;i++)hit();assert.equal(mem[gauge],100,'cap');
  // The defender charges as well, by the share of HP it loses.
  init(1);mem[d]=3;mem[d+40]=1;hit();const small=mem[gauge+1];
  init(1);mem[d]=3;mem[d+40]=1;set(d+42,200);hit();assert(small>0&&mem[gauge+1]===small);
  for(const k of tops.filter(k=>damages(k))){
   owner(k);set(d+60,4000);set(d+42,4000);mem[gauge]=99;go(4);
   assert(key(32).includes('Rune Gauge not full'),k.Name);assert.equal(word(menu),0);assert.equal(mem[gauge],99);
  }
  // A missed Ultimate keeps the gauge, and the hit chance itself is forced.
  hero(0);mem[gauge]=100;go(4);key(32);confirm();run(r[31]&0x7fffff,0xc5414);assert.equal(mem[gauge],100);
  const aim=()=>{r[18]=ram(a);r[17]=ram(d);r[4]=ram(a);r[5]=ram(d);r[6]=20;r[2]=0;r[7]=0;run(0x367ac,0x367b4);return r[2];};
  hero(0);mem[gauge]=100;assert.equal(aim(),20);go(4);key(32);confirm();assert.equal(aim(),255);
  // Dodges cannot waste it: Sword Master parries normal blows only.
  for(let i=0;i<30;i++){hero(0);mem[gauge]=100;mem[d+41]=117;set(d+42,3000);set(d+60,3000);write(0x205ff0,i*7919);go(4);key(32);confirm();
   r[4]=ram(d);r[18]=ram(a);r[19]=r[20]=100;r[22]=0;run(0x36ed4,0x36edc);assert(half(d+42)<3000);assert.equal(mem[gauge],0);}
  // Knights below level 10 have no Ultimate row. Rulers always do.
  hero(0,1);write(phase,0);write(0xa6b84,ram(a));assert(key(0).includes(king.Name));
  console.log(`Rune Gauge: ${tops.length} Ultimates, charge, cap, lock, miss and sure hit OK`);
 }
 if(tops.some(k=>k.Owner===113))assert.equal(tops.filter(k=>!k.Monster).length,114,'every Rune Knight');
 const common=tops.find(k=>k.Owner===6&&!k.Monster);
 if(common){hero(6,9);write(phase,0);write(0xa6b84,ram(a));assert(!key(0).includes(common.Name));
  hero(6,10);write(phase,0);write(0xa6b84,ram(a));assert(key(0).includes(common.Name));}
 console.log(`Arts: ${hurt} damage, ${helped} support or curse, class changes, cost, cancel, miss and splash OK`);
 // Computer turns: holds, spends and retargets for a reason.
 {
  const heroFoe=()=>{mem[d]=3;mem[d+40]=1;};
  const full=()=>{hero(0);mem[gauge]=100;set(a+44,0);set(d+42,4000);set(d+60,4000);};
  full();ai();assert.equal(mem[gauge]>=100,true,'holds for a lone healthy monster');
  full();heroFoe();ai();assert(mem[gauge]<100,'spends on a commander');assert(half(d+42)<4000);
  full();const crowd=addUnit(61,1,1);ai();assert(mem[gauge]<100,'spends on a crowd');assert(mem.readInt16LE(crowd+42)<400);
  full();set(d+42,90);ai();assert(half(d+42)===0||half(d+42)>32767,'finishes');
  full();mem[gauge]=99;heroFoe();ai();assert(mem[gauge]>=99,'never spends a partial gauge');
  // Without MP a Unique is out of reach, with MP it is used on a commander.
  const uni=all.find(k=>!k.Monster&&!k.Ultimate&&k.Owner===0);
  hero(0);heroFoe();set(d+42,4000);set(d+60,4000);set(a+44,0);ai();assert.equal(half(a+44),0);
  let used=0;for(let i=0;i<12&&!used;i++){hero(0);write(0x205ff0,i*7919);heroFoe();set(d+42,4000);set(d+60,4000);ai();used=500-half(a+44);}
  assert.equal(used,uni.MP,'AI unique');
  // A healer saves a dying ally instead of swinging.
  const healer=tops.find(k=>!k.Monster&&kinds.indexOf(k.Kind)===2&&k.Owner>5);
  hero(healer.Owner);mem[gauge]=100;mem[b]=1;mem[b+41]=61;set(b+42,80);set(d+42,4000);set(d+60,4000);ai();
  assert(half(b+42)>80&&mem[gauge]<100,'AI heals');
  // Every art must survive a computer turn: no crash, no overspending.
  for(const k of all.filter(k=>k.Enabled)){owner(k);heroFoe();set(d+42,3000);set(d+60,4000);set(b+42,300);ai();
   assert(half(a+44)<=500&&half(a+42)<=half(a+60),k.Name);assert.equal(word(menu+4),0);assert.equal(word(menu+20),0);}
  console.log('Art AI: hold, commander, crowd, finish, gauge, MP, heal and '+all.length+' arts OK');
 }
 // Effect overlay: chain in front of the unit, for stock and expanded classes.
 const frames=0x208000,chainAt=0x209000,poses=0x29e000;
 for(const [cls,sprite] of [[0,0x150000],[5,0x150000],[112,poses+16*3],[145,poses+33*128]])for(const k of [all[0],tops[0]]){
  init(cls);const f=fx(a);
  mem.fill(0,0x150000,0x150020);mem.set([1,2,3,4,16,24,0,1],0x150000);mem.set([5,6,7,8,16,24,0,0x40],0x150008); // two parts
  write(a+24,ram(sprite));mem.writeUInt32LE(ram(sprite),a+24);
  mem[f+4]=k.Ultimate?60:24;mem[f+5]=k.Style;mem[f+6]=+k.Ultimate;mem[f+7]=2;
  const n=k.Ultimate?4:1,seen=new Set(),draw=()=>{r[16]=ram(a);r[29]=ram(0x1fff00);run(0xcd864,0x1e264);return r[4]&0x7fffff;};
  assert.equal(draw(),sprite);assert.equal(draw(),sprite); // start delay
  for(let i=0;i<(k.Ultimate?60:24);i++){
   assert.equal(draw(),chainAt);
   const list=[...Array(n)].map((_,j)=>half(0x209200+2*j));seen.add(list[0]);
   list.forEach((v,j)=>{const big=k.Ultimate;
    assert(big?v>=640&&v<832:v>=832&&v<856);
    assert.deepEqual([...mem.subarray(chainAt+8*j,chainAt+8*j+7)],[...mem.subarray(frames+8*v,frames+8*v+7)]);assert(mem[chainAt+8*j+7]&1);});
   const parts=2;
   for(let j=0;j<parts;j++){
    assert.deepEqual([...mem.subarray(chainAt+8*(n+j),chainAt+8*(n+j)+8)],[...mem.subarray(sprite+8*j,sprite+8*j+8)]);
    assert.equal(half(0x209200+2*(n+j)),cls<112?0xffff:0x4000+(sprite-poses)/8+j);
   }
   assert.equal(mem[chainAt+8*(n+parts-1)+7]&1,0);
  }
  assert.equal(seen.size,k.Ultimate?6:3);assert.equal(draw(),sprite);
  // Each chain entry must upload its own texture and take the art palette.
  mem[f+4]=5;draw();
  for(let j=0;j<n+2;j++)for(const [site,reg] of [[0x1e7e8,20],[0x1ea94,20],[0x1ee64,15]]){
   write(0x140070,0);set(0x11223e-0x112230+0x112230,0x1234);set(0x11223e,0x1234);
   r[3]=0x00112230;r[5]=0x140000;r[reg]=ram(chainAt+8*j+7);run(site,site+8);
   const idx=half(0x209200+2*j),link=word(0x140070)&0x1fffffff;
   if(idx===0xffff||idx>=0x4000&&idx%2===0){assert.equal(link,0x112230);assert.equal(half(0x11223e),0x1234);continue;}
   const pose=idx>=0x4000,src=0x210000+1024*(pose?(idx-0x4000)>>1:idx);assert(mem.subarray(link%0x800000+4,link%0x800000+4+4*mem[src]).equals(mem.subarray(src,src+4*mem[src])));
   assert.equal(half(0x11223e),pose?0x1234:0x781b);
  }
 }
 console.log('Overlay: 4 classes, big and small effects, delay, chain, textures and palettes OK');
 return {all,hero,owner,go,use,at,slot,state,gauge,damages,kinds};
};
