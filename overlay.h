// Runs for every unit draw. The native routine follows a chain of parts while
// bit 0 of the last byte is set, so the effect is linked in front of the
// untouched unit. Renderer() maps chain entries back to texture packets.
typedef struct { B b[8]; } Part;
#define frames ((Part*)0x80208000)
#define poses ((Part*)0x8029e000)
#define chain ((Part*)0x80209000)
#define chainFrame ((H*)0x80209200)
Part* overlay(Unit*u,Part*d){
 volatile B*f=anim(u);
 if(!f[4])return d;
 if(f[7]){f[7]--;return d;}
 int left=f[4]--,n=0,style=f[5]&7;
 if(f[6]){
  int at=640+style*24+min(5,(60-min(60,left))/10)*4;
  for(;n<4;n++)chainFrame[n]=at+n;
 }else{
  chainFrame[0]=832+style*3+min(2,(24-min(24,left))/8);n=1;
 }
 for(int i=0;i<n;i++){chain[i]=frames[chainFrame[i]];chain[i].b[7]|=1;}
 for(;n<16;n++,d++){
  W p=(W)d-(W)poses;
  chain[n]=*d;chainFrame[n]=p<0x2000?0x4000+p/8:0xffff;
  if(!(d->b[7]&1))return chain;
 }
 chain[15].b[7]&=~1;
 return chain;
}
