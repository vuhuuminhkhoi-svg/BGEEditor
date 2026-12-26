const fs=require("fs"),assert=require("node:assert/strict"),file=fs.openSync(process.argv[2],"r");
function read(lba,n){
 let b=Buffer.alloc(n*2352);
 assert.equal(fs.readSync(file,b,0,b.length,lba*2352),b.length);
 return Buffer.concat(Array.from({length:n},(_,i)=>b.subarray(i*2352+24,i*2352+2072)));
}
const pose=require("./test-pose.cjs");
const dir=read(22,1),exe=read(dir.readUInt32LE(650),dir.readUInt32LE(658)/2048);
assert.equal(exe.length,exe.readUInt32LE(28)+2048);
assert.equal(exe.readUInt32LE(16),0x800a6800);
assert.equal(exe.readUInt32LE(0x320fc-0xf800),0x322300ff,"text checksum detour: black screen on DuckStation");
for(const size of [2,8]){
 const mem=Buffer.alloc(size<<20),mask=mem.length-1,r=new Int32Array(32);
 const ptr=p=>mem.readUInt32LE(p)&mask,base=0x99960;
 exe.copy(mem,0x10000,2048);
 function run(pc,end,observe){
 let hi=0,lo=0,delayed,next=pc+4;
 for(let count=0;pc!==end&&count<3000000;count++){
  if(observe)observe(pc);
  const v=mem.readUInt32LE(pc),op=v>>>26,s=r[v>>>21&31],t=v>>>16&31,d=v>>>11&31,imm=v<<16>>16,a=(s+imm)&mask;
  const u=r[t];let jump=next+4;
  if(delayed){r[delayed[0]]=delayed[1];delayed=null;}
  switch(op){
   case 0:switch(v&63){
    case 3:r[d]=u>>(v>>>6&31);break;
    case 4:r[d]=u<<(s&31);break;case 6:r[d]=u>>>(s&31);break;case 7:r[d]=u>>(s&31);break;
    case 9:r[d]=pc+8;jump=s&mask;break;
    case 16:r[d]=hi;break;case 18:r[d]=lo;break;
    case 24:case 25:{
      const z=(v&63)==24?BigInt(s)*BigInt(u):BigInt(s>>>0)*BigInt(u>>>0);
      hi=Number(z>>32n)|0;lo=Number(z&0xffffffffn)|0;break;
    }
    case 26:case 27:{let a=s,b=u;if((v&63)==27){a>>>=0;b>>>=0}lo=a/b|0;hi=a%b|0;break}
    case 38:r[d]=s^u;break;case 39:r[d]=~(s|u);break;
    case 0:r[d]=u<<(v>>>6&31);break;
    case 2:r[d]=u>>>(v>>>6&31);break;case 35:r[d]=s-u;break;case 36:r[d]=s&u;break;case 37:r[d]=s|u;break;case 8:jump=s&mask;break;
    case 33:r[d]=s+u;break;
    case 42:r[d]=s<u?1:0;break;case 43:r[d]=(s>>>0)<(u>>>0)?1:0;break;
    default:throw Error(v.toString(16));
   }break;
   case 1:if(t===0?s<0:s>=0)jump=pc+4+imm*4;break;
   case 6:if(s<=0)jump=pc+4+imm*4;break;
   case 14:r[t]=s^(v&65535);break;
   case 32:case 33:delayed=[t,op===32?mem.readInt8(a):mem.readInt16LE(a)];break;
   case 2:case 3:if(op===3)r[31]=pc+8;jump=v*4&mask;break;
   case 4:case 5:case 7:if(op===4?s===u:op===5?s!==u:s>0)jump=pc+4+imm*4;break;
   case 9:r[t]=s+imm;break;
   case 11:r[t]=(s>>>0)<(imm>>>0)?1:0;break;case 12:r[t]=s&(v&65535);break;case 10:r[t]=s<imm?1:0;break;
   case 13:r[t]=s|(v&65535);break;
   case 15:r[t]=imm<<16;break;
   case 35:case 36:delayed=[t,op===35?mem.readInt32LE(a):mem[a]];break;
   case 37:delayed=[t,mem.readUInt16LE(a)];break;case 41:mem.writeUInt16LE(u&65535,a);break;case 40:mem[a]=u;break;
   // Unaligned loads merge with a load of the same register still in flight.

   case 34:case 38:{

    const old=r[t]>>>0,n=(a&3)*8,w=mem.readUInt32LE(a&~3);

    delayed=[t,(op===34?(w<<(24-n))|(n===24?0:old&(0xffffffff>>>(n+8))):(w>>>n)|(n===0?0:old&(0xffffffff<<(32-n))))|0];break;}

   case 42:for(let j=0;j<=(a&3);j++)mem[a-j]=u>>>(24-j*8);break;
   case 46:for(let j=0;j<4-(a&3);j++)mem[a+j]=u>>>(j*8);break;
   case 43:mem.writeInt32LE(u,a);break;
   default:throw Error(pc.toString(16)+' '+v.toString(16));
  }
  r[0]=0;pc=next;next=jump;
 }

 assert.equal(pc,end);
 }
 run(0xa6800,0x6c4ec);
 const original=read(24,302);
 assert(mem.subarray(base,base+5376).equals(original.subarray(base-0xf800,base-0xf800+5376)));
 assert(read(24,302).subarray(0,8).toString()==="PS-X EXE");
 read(616,100).copy(mem,0xb6838);
 const actor=0xdfc58;mem.fill(0,actor,actor+96);
 r[16]=actor;r[29]=0x1fff00;
 function draw(id,hp,old,flags){
  mem.writeUInt32LE(flags,actor);mem[actor+41]=id;
  mem.writeUInt16LE(hp,actor+42);mem.writeUInt16LE(old,actor+56);
  mem.writeUInt32LE(mem.readUInt32LE(base+id*48+32),actor+16);
  mem.writeUInt32LE(0x80050000,actor+24);
  run(0xcd864,0x1e264);return r[4]&mask;
 }
 assert.equal(draw(6,0,1,32768),0x50000);
 if(size===2){
  assert.equal(draw(112,0,1,32768),0x50000);
  assert.equal(ptr(base+112*48+32),0x13f00);
  if(process.argv[3])for(const [site,dest] of [[0xc4eac,0xc49dc],[0xc540c,0x36398],[0xc40c8,0xc43dc],[0xc4248,0xc43dc],[0xc5384,0xc48d4]])run(site,dest);
  console.log("2MB fallback OK");continue;
 }
 let frames=new Set();
 for(let i=0;i<34;i++){
  const id=112+i,rec=base+id*48,m=ptr(rec+32),addr=ptr(rec+36);
  assert.equal(m,0x201000+i*512);
  assert.equal(addr,0x29e000+i*128);
  assert.equal(ptr(ptr(m)),addr+48);assert.equal(ptr(ptr(m)+8),addr+64);
  assert.equal(ptr(ptr(m+12)),addr);assert.equal(ptr(ptr(m+24)),addr+16);
  assert.equal(draw(id,120,120,0),0x50000);
  assert.equal(draw(id,80,120,32768),addr+80);
  for(let k=0;k<20;k++)assert.equal(draw(id,0,80,32768),addr+(k<5?80:k<16?96:112));
  for(let j=0;j<8;j++){
   let frame=addr+j*16;const source=0x210000+(i*8+j)*1024;pose(mem,frame,source);
   for(let h of [0x1e7e8,0x1ea94,0x1ee64]){
    // The first part only links its polygon, the second brings the texture.
    r[3]=0x00112233;r[5]=0x110000;r[h===0x1ee64?15:20]=0x80000000+frame+7;
    run(h,h+8);assert.equal(mem.readUInt32LE(0x110070),0x112233);
    r[3]=0x00112233;r[5]=0x110000;r[h===0x1ee64?15:20]=0x80000000+frame+15;
    run(h,h+8);
    let p=ptr(0x110070);
    assert(p>=0x300000&&p<0x400000);
    const words=mem[source];
    assert.equal(mem.readUInt32LE(p),(words*0x1000000+0x112233)>>>0);
    assert(mem.subarray(p+4,p+4+4*words).equals(mem.subarray(source,source+4*words)));
    frames.add(mem.subarray(p+60,p+4*words).toString("hex"));
   }
  }
 }
 assert.equal(frames.size,272);
 if(process.argv[3])require('./test-skills.cjs')(mem,run,r,process.argv[3],exe,read);
 console.log("8MB boot, 34 classes, 272 frames, 816 DMA links, movement/hit/death OK");
}
