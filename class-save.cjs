// Builds a class-change test save from a New Almekia campaign card.
// usage: node class-save.cjs campaign.mcd new-card.mcd
// The source save stays in slot 1. The test save is added as slot 2.
const fs=require('node:fs'),assert=require('node:assert/strict');
const [,,from,to]=process.argv;
if(!from||!to){console.error('node class-save.cjs campaign.mcd new-card.mcd');process.exit(1);}
const card=fs.readFileSync(from);assert.equal(card.length,131072,'Raw 128 KB card expected');
const BLOCK=8192,HEAD=256,KNIGHTS=0x7f8,MONSTERS=0x1638,OWNER=0x41;
const xor=(b,n)=>{let v=0;for(let i=0;i<n;i++)v^=b[i];return v;};
const name=i=>card.toString('latin1',i*128+10,i*128+30).replace(/\0.*/s,'');
const used=i=>(card[i*128]&0xf0)===0x50;
const first=[...Array(15)].map((_,i)=>i+1).find(i=>card[i*128]===0x51&&name(i)==='BISLPS-02661BRI_GE1');
assert(first,'Slot 1 has no campaign save');
const save=Buffer.alloc(3*BLOCK);
for(let i=0,b=first;i<3;i++){card.copy(save,i*BLOCK,b*BLOCK,(b+1)*BLOCK);b=card.readUInt16LE(b*128+8)+1;}
const data=save.subarray(HEAD),size=data.readUInt16LE(10);
assert.equal(size,23336,'Unknown save layout');assert.equal(xor(data,size),data[size],'Save checksum is wrong');

const EXP={20:0x4954,30:0xffff};
const knight=i=>data.subarray(KNIGHTS+32*i,KNIGHTS+32*i+32);
// Only knights and monsters the campaign starts with are used; nobody is added.
// Knight ID, class, then family byte (0-3) and rank. A second pair opens a second old class in the menu.
const people=[
 [10,4,0,0x4a,2,0x3a],   // Gereint: Shogun, may also become Guardian
 [11,7,0,0x5a],          // Meleagant: Black Knight
 [20,15,2,0x2a],         // Coel: Cardinal
 [28,25,0,0x2a],         // Liguel: Artemis
 [36,18,3,0x15],         // Loufal: Ranger
 [38,24,0,0x2a],         // Carlota: Archer
 [42,20,3,0x2a],         // Batercus: Champion
 [53,2,0,0x8a],          // Brusom: Berserker
 [85,6,0,0x3a,3,0x3a],   // Gilsus: Paladin, may also become Shadow Master
 [86,33,2,0x1a],         // Aphelia: Cleric
 [89,27,0,0x3a]];        // Adilicia: Valkyrie
for(const [id,cls,...ranks] of people){
 const k=knight(id),up=30-k[1];
 assert.equal(k[0x1a],0,`Knight ${id} does not serve New Almekia`);assert.equal(k[0x1c],0,`Knight ${id} is not idle`);assert(k[0x1e]&1,`Knight ${id} has not joined yet`);
 k.writeUInt16LE(Math.min(999,k.readUInt16LE(4)+8*up),4);k.writeUInt16LE(Math.min(999,k.readUInt16LE(6)+4*up),6);
 for(const [p,rate] of [[8,1.1],[9,.6],[10,.7]])k[p]=Math.min(110,Math.round(k[p]+rate*up));
 k[0]=cls;k[1]=30;k.writeUInt16LE(EXP[30],2);k.writeUInt16LE(600,12);
 for(let i=0;i<ranks.length;i+=2)k[0x14+ranks[i]]=ranks[i+1];
}
// Monster number, class, then level, HP, MP, STR, INT and AGI of a summoned one.
const beasts=[[0,65,1,450,0,70,30,60],[14,77,1,540,180,95,45,40],[22,56,10,500,127,64,24,59],[5,72,10,450,0,69,49,78],[6,72,10,450,0,69,49,78],
 [4,68,10,594,127,93,34,78],[11,48,10,440,167,64,64,74],[9,47,10,440,167,64,64,74],[10,58,10,540,127,74,34,79],[25,81,10,360,0,69,14,54],
 [19,74,10,720,0,59,9,39],[24,91,10,634,155,94,44,69],[20,97,10,364,145,49,69,78],[29,87,10,724,137,113,34,44],[12,70,10,274,205,34,74,93],
 [18,50,10,554,0,93,44,80],[17,49,1,500,0,80,35,60]];
for(const [id,cls,base,hp,mp,...stats] of beasts){
 const m=data.subarray(MONSTERS+20*id,MONSTERS+20*id+20);
 assert(m[19]!==255&&data[OWNER+id]===255,`Monster ${id} is not with a knight`);
 m[8]=cls;m[9]=20;m.writeUInt16LE(EXP[20],10);m.writeUInt16LE(hp+8*(20-base),12);m.writeUInt16LE(mp?mp+3*(20-base):0,14);
 stats.forEach((v,i)=>m[16+i]=Math.min(120,v+Math.round((20-base)*.6)));
}
data.writeUInt16LE(9999,0x444);                     // mana
assert(data[4]===2||data[4]===0x66,'Unknown phase');data[4]=2;   // open in the organize phase, where classes change
// The organize phase also stores every current class, to hide changes from the other nations until it ends.
for(let i=0;i<114;i++)knight(i)[0x1f]=knight(i)[0];
const end=size+840;
for(let i=0;i<840;i++){const m=MONSTERS+20*i;data[size+i]=data[m+19]===255?255:data[m+8];}
data.fill(0,end);data.writeUInt16LE(end,10);data[end]=xor(data,end);

const free=[...Array(15)].map((_,i)=>i+1).filter(i=>!used(i)).slice(0,3);assert.equal(free.length,3,'The card needs three free blocks');
assert(![...Array(15)].some((_,i)=>used(i+1)&&name(i+1)==='BISLPS-02661BRI_GE2'),'Slot 2 is taken');
assert.equal(save.toString('latin1',4,20),'Brigandine GE 1 ');save[4+14]=0x32;
free.forEach((b,i)=>{
 save.copy(card,b*BLOCK,i*BLOCK,(i+1)*BLOCK);
 const d=card.subarray(b*128,b*128+128);d.fill(0);d[0]=0x51+i;d.writeUInt32LE(i?0:3*BLOCK,4);d.writeUInt16LE(i<2?free[i+1]-1:0xffff,8);
 if(!i)d.write('BISLPS-02661BRI_GE2',10,'latin1');
 d[127]=xor(d,127);
});
fs.writeFileSync(to,card,{flag:'wx'});
console.log(`${people.length} knights, ${beasts.length} monsters, checksum ${data[end].toString(16)} -> ${to}`);
