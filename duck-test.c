// Test-only driver. Bootstrap and OVER2 are taken from the local mod disc.
typedef unsigned char B;
typedef unsigned int W;
#define w(p) (*(volatile W*)(p))
#define h(p) (*(volatile unsigned short*)(p))
#define b(p) (*(volatile B*)(p))
#define A 0x800afc58u
#define D (A+96)
#define M (D+96)
#define F (M+96)
#define DATA 0x8020e000u
#define MENU 0x80205800u
#define BASE 0x80290000u
extern void output(int);
static void msg(const char*s){while(*s)output(*s++);output(10);}
static void fail(int n){
 msg("BGE FAIL");output('0'+n/100);output('0'+n/10%10);output('0'+n%10);output(10);
 for(;;){}
}
static void init(int id){
 for(W i=A;i<A+96*42;i+=4)w(i)=0;
 for(W i=0x80205000;i<0x80208000;i+=4)w(i)=0;
 for(W i=A;i<=M;i+=96){
  w(i)=1;b(i+37)=i==D;b(i+41)=i==A?id:i==D?1:60;
  h(i+42)=1000;h(i+60)=i==D?4000:1000;h(i+44)=h(i+62)=500;
  b(i+32)=i==D;b(i+64)=i==A?90:50;b(i+65)=50;b(i+67)=20;
  b(i+70)=255;b(i+71)=255;b(i+73)=4;
 }
 h(D+4)=2;
 w(0x800a6b84)=A;w(0x800a6b24)=14;w(0x800a6b64)=0;b(0x800b0c18)=1;
 w(0x800a6854)=0;
}
static void frame(int pad){
 w(0x800a67b4)=pad;w(0x800a67c0)=0x801a0000;w(0x800a67a0)=0x801a1000;
 w(0x800a6738)=0x801a6000;w(0x800a6754)=0x801a2000;w(0x800a676c)=0x801a5000;b(0x800e7f00)=1;
 ((void(*)(int,W))0x80015528)(1,0x800e7f00);
}
static void ai(void){
 W entry=0x80000000|((w(0x8003f904)&0x3ffffff)<<2);
 ((void(*)(W,W))entry)(A,D);
}
#define PROFILE 0x80209000u
static int xp(int i){
 int bit=i*9;W p=PROFILE+bit/8;
 return ((b(p)|(b(p+1)<<8))>>(bit%8))&511;
}
static void master(int i){
 int bit=i*9;W p=PROFILE+bit/8,v=300<<(bit%8);
 b(p)|=v;b(p+1)|=v>>8;
}
void test(void){
 msg("BGE11 BOOT");
 if(w(0x8003f904)!=0x0c0a401a||w(0x80015528)!=0x080a4010)fail(900);
 for(W i=0x800a6720;i<0x800b6838;i+=4)w(i)=0;
 for(W i=0;i<204800;i+=4)w(0x800b6838+i)=w(0x80148000+i);
 // No audio engine or battle camera is initialized in this fixture.
 w(0x80021918)=w(0x800cb42c)=0x03e00008;w(0x8002191c)=w(0x800cb430)=0;
 int supports=0;
 for(int id=112;id<146;id++){
  W rec=DATA+36*(id-112);
  init(id);ai();
  if(h(A+44)!=500-(id==140?96:h(rec+16))||h(D+42)>=1000)fail(id);
  if(!b(rec+32))continue;
  supports++;
  init(id);h(A+42)=350;h(M+42)=400;h(D+60)=1000;b(M+64)=90;ai();
  if(h(A+44)!=500-(id==140?72:h(rec+28))||h(D+42)!=1000)fail(id+200);
 }
 if(supports!=12)fail(901);
 msg("BGE11 AI 34 DAMAGE 12 SUPPORT OK");
 for(int id=112;id<146;id++){
  init(id);frame(0);frame(0x4000);frame(32);
  if(w(MENU)!=A||h(A+44)!=500)fail(id+400);
  ((void(*)(W,W))0x80015530)(A,D);
  if(h(D+42)>=1000||h(A+44)==500)fail(id+500);
  if(!b(DATA+36*(id-112)+32))continue;
  init(id);frame(0);frame(0x1000);frame(32);
  if(w(0x800a6854)!=8||w(0x800a6754)<=0x801a2000)fail(id+600);
  frame(64);if(h(A+44)!=500)fail(902);
  frame(32);frame(32);if(h(A+44)==500)fail(id+700);
 }
 msg("BGE11 MANUAL 34 DAMAGE 12 SUPPORT OK");
 init(120);b(M+32)=2;
 w(F)=1;b(F+41)=61;b(F+32)=4;h(F+42)=400;h(F+60)=1000;
 frame(0);frame(0x1000);frame(32);frame(0x4000);
 if(w(MENU+16)!=M)fail(903);
 frame(32);if(h(F+42)!=600)fail(904);
 init(145);w(F)=1;b(F+37)=1;b(F+41)=61;b(F+32)=2;h(F+42)=400;h(F+60)=1000;
 frame(0);frame(0x1000);frame(32);frame(0x4000);frame(32);
 if(b(0x80205000+19*3+10)!=3||b(0x80205000+19+10))fail(905);
 msg("BGE11 TARGET AOE CANCEL OK");
 init(112);h(A+44)=0;ai();if(h(A+44))fail(906);
 for(int id=0;id<112;id++){
  init(id);ai();if(h(A+44)!=500||w(MENU+4))fail(907);
 }
 msg("BGE11 ORIGINAL 112 MP OK");

 msg("CARD INIT");
 ((void(*)(int))0x800692fc)(0);
 ((void(*)(void))0x8006930c)();
 ((void(*)(void))0x80068e1c)();
 msg("CARD READY");
 init(114);w(A)=3;
 frame(0);frame(0x2000);
 if(w(0x800a6854)!=10)fail(910);
 frame(0x4000);frame(0x4000);frame(32);frame(32);
 if(b(0x80205981)||b(0x80205980)!=1)fail(920+b(0x80205981));
 if(xp(44)==300){
  if(xp(45)!=300||xp(46)!=5||b(PROFILE+67)!=32||b(PROFILE+68)!=34)fail(911);
  msg("BGE11 CARD RELOAD XP SLOTS OK");
  frame(0x4000);frame(0x4000);frame(32);frame(32);
  if(b(0x80205981)||xp(46)!=27)fail(914);
  msg("BGE11 CARD B AUTO RELOAD OK");
 }else{
  frame(64);frame(0x4000);frame(32);
  ((void(*)(W,W))0x80015530)(A,D);
  if(xp(46)!=5)fail(912);
  master(44);master(45);
  w(0x800a6854)=0;frame(0);frame(0x2000);
  frame(0x2000);frame(0x2000);frame(0x4000);frame(0x8000);
  if(b(PROFILE+67)!=32||b(PROFILE+68)!=34)fail(913);
  frame(0x4000);frame(0x4000);frame(32);frame(32);
  if(b(0x80205981))fail(930+b(0x80205981));
  msg("BGE11 CARD SAVE XP INHERIT HIDDEN OK");
  frame(0x4000);frame(0x4000);frame(32);frame(32);
  if(b(0x80205981)||b(0x80205980)!=2)fail(915);
  frame(64);
  w(D)=3;b(D+40)=6;h(D+42)=1;b(0x800aec19)=0;b(0x800962fc)=0;
  ((void(*)(W,W))0x80015530)(A,D);
  if(b(0x80205981)||xp(46)!=27)fail(916);
  msg("BGE11 CARD B AUTO SAVE OK");
 }
 msg("BGE11 PASS");
}
