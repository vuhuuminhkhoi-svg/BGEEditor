const assert=require("node:assert/strict");
// Checks the two parts of a pose against the texture its packet loads.
function pose(mem,part,source){
 const w=mem[part+4],h=[mem[part+5],mem[part+13]],p=[source,source+44,source+56+w/2*h[0]];
 assert.equal(w%8,0);assert(w>=16&&w<=64&&h[0]<=31&&h[1]>=4&&h[1]<=31);assert.equal(mem[part+12],w);
 assert.equal(mem[source],18+w*(h[0]+h[1])/8);assert(mem[source]<=255);
 for(const q of p)assert.equal((mem.readUInt32LE(q)&0xffffff00)>>>0,0xa0000000);
 assert.equal(mem.readUInt32LE(source+4),0x01e001b0);assert.equal(mem.readUInt32LE(source+8),0x00010010);
 assert.equal(mem.readUInt32LE(p[1]+4),0x01e00100);assert.equal(mem.readUInt32LE(p[1]+8),h[0]<<16|w/4);
 assert.equal(mem.readUInt32LE(p[2]+4),0x01e00100+w/4);assert.equal(mem.readUInt32LE(p[2]+8),h[1]<<16|w/4);
 assert.equal(mem.readUInt32LE(source+4*mem[source]-4),0x01000000);
 assert.deepEqual([mem[part+2],mem[part+3],mem[part+6],mem[part+7]],[0,224,0,0x69]);
 assert.deepEqual([mem[part+10],mem[part+11],mem[part+14],mem[part+15]],[w,224,0,0x68]);
 assert.equal(mem[part],mem[part+8]);assert.equal(mem.readInt8(part+9)+h[1],mem.readInt8(part+1),"parts must touch");
 const feet=mem.readInt8(part+1)+h[0];assert(feet===0||feet===-2);
}
module.exports=pose;
