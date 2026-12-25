// Unique and Ultimate checks. Everything is read from the exported JSON, so a
// customised set is held to the same rules as the defaults.
const assert=require('node:assert/strict');
module.exports=t=>{
 const {mem,run,r,init,key,hit,confirm,word,half,write,set,ram,a,d,b,menu,phase,fs,ai,addUnit}=t;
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
 return {all,hero,owner,go,use,at,slot,state,gauge,damages,kinds};
};
