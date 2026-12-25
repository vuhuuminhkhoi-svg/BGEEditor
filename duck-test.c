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
 w(0x800a67b4)=pad;w(0x800a67c0)=0x801d0000;w(0x800a67a0)=0x801d1000;
 w(0x800a6738)=0x801d6000;w(0x800a6754)=0x801d2000;w(0x800a676c)=0x801d5000;b(0x800e7f00)=0;
 ((void(*)(int,W))0x80015528)(1,0x800e7f00);
}
static void ai(void){
 W entry=0x80000000|((w(0x8003f904)&0x3ffffff)<<2);
 ((void(*)(W,W))entry)(A,D);
}
static void to(int row){
 for(int i=0;i<5&&w(MENU+12)!=row;i++)frame(0x4000);
 if(w(MENU+12)!=row)fail(940+row);
}
#define ARTS 0x802a0100u
#define GAUGE 0x80205a00u
// Play one art through the pad. The native hit roll may miss, which must
// leave MP and gauge alone, so try again until it lands.
static void play(W art,int row,int code){
 frame(0);to(row);
 if(b(art+4)>=2){frame(32);if(w(0x800a6854)!=8)fail(code);frame(32);return;}
 for(int n=0;n<12;n++){
  int mp=h(A+44),charge=b(GAUGE);
  frame(32);if(w(MENU)!=A||w(MENU+20)!=art)fail(code);
  ((void(*)(W,W))0x80015530)(A,D);
  if(w(MENU+20)||w(MENU+4))fail(code);
  if(h(D+42)<4000)return;
  if(h(A+44)!=mp||b(GAUGE)<charge)fail(code);
  w(0x800a6854)=0;frame(0);to(row);
 }
 fail(code);
}
static void knightUnit(int id,int cls){
 init(cls);w(A)=3;b(A+40)=id;h(A+42)=600;h(D+60)=h(D+42)=4000;
}
#define PROFILE 0x8020b000u
static int xp(int i){
 int bit=i*9;W p=PROFILE+bit/8;
 return ((b(p)|(b(p+1)<<8))>>(bit%8))&511;
}
static void master(int i){
 int bit=i*9;W p=PROFILE+bit/8,v=300<<(bit%8);
 b(p)|=v;b(p+1)|=v>>8;
}
extern void drawcall(W,int,int);
extern void camera(void);
#define GP0 0x1f801810u
#define GP1 0x1f801814u
static void idle(void){while(!(w(GP1)&0x04000000));}
static void gp0(W v){w(GP0)=v;}
// Draw one unit with the stock sprite routine, run its ordering table on the
// GPU and print the pixels, so the blend can be compared outside the emulator.
static void scene(int cls,int style,int big,int left){
 W ot=0x801d8000;
 init(cls);
 w(A+24)=w(0x80099960+48*cls+36);
 b(0x80206000+(A&8191)+5)=style;b(0x80206000+(A&8191)+6)=big;b(0x80206000+(A&8191)+4)=left;
 for(int i=0;i<256;i++)w(ot+4*i)=0xffffff;
 w(0x800a67a0)=ot;w(0x800a67b8)=0x801d9000;
 // The game keeps its polygon pool preset as POLY_FT4.
 for(W p=0x801d9000;p<0x801d9000+40*20;p+=40){w(p)=0x09000000;w(p+4)=0x2c808080;}
 w(GP1)=0;w(GP1)=0x04000002;
 gp0(0xe1000400);gp0(0xe3000000);gp0(0xe407ffff);gp0(0xe5000000);gp0(0xe6000000);
 idle();gp0(0x02302218);gp0(0);gp0(0x00480050);
 camera();drawcall(A,32,68);
 // Same linked-list DMA the game uses.
 idle();w(0x1f8010f0)|=0x800;w(0x1f8010a0)=ot+0x74;w(0x1f8010a4)=0;w(0x1f8010a8)=0x01000401;
 while(w(0x1f8010a8)&0x01000000);
 idle();
 w(GP1)=0x04000003;gp0(0xc0000000);gp0(0);gp0(0x00440040);
 msg("SCENE");
 for(int i=0;i<64*68/2;i++){
  while(!(w(GP1)&0x08000000));
  W v=w(GP0);
  // TTY output is slow, so background pixels are a dot and others three digits.
  for(int j=0;j<2;j++,v>>=16){
   if((v&0x7fff)==0x1883){output('.');continue;}
   for(int k=10;k>=0;k-=5)output('0'+(v>>k&31));
  }
  if(i%32==31)output(10);
 }
}
#ifdef BATTLES
extern void roundOf(W);
static W dice=12345;
static int roll(int n){dice=dice*1103515245+12345;return (dice>>16)%n;}
static void number(int n){char t[10];int k=0;do t[k++]='0'+n%10;while(n/=10);while(k)output(t[--k]);output(' ');}
static int alive(W u){int hp=(short)h(u+42);return (w(u)&1)&&hp>0;}
static int away(int n){return n<0?-n:n;}
#define TEAM 16
// Two AI teams of knights and monsters fight to the end with the real native
// attack code. Movement is skipped, the teams simply stand close together.
static int war(int no){
 int ults=0,uniques=0,rounds=0,left=0;
 init(0);
 for(int i=0;i<TEAM;i++){
  W u=A+96*i;for(int j=0;j<96;j+=4)w(u+j)=0;
  int knight=i<6;
  w(u)=knight?3:1;b(u+37)=i&1;b(u+40)=(no*6+i)%114;
  b(u+41)=knight?roll(44):no%2?112+roll(34):44+roll(59);
  h(u+42)=h(u+60)=knight?500:350;h(u+44)=h(u+62)=knight?250:120;
  b(u+32)=2+(i&1)+roll(2);b(u+33)=i/4;
  b(u+64)=60+roll(30);b(u+65)=50+roll(30);b(u+66)=50;b(u+67)=5+roll(20);b(u+75)=40+roll(30);
  b(u+70)=255;b(u+71)=255;b(u+73)=4;
  ((void(*)(W))(BASE+40))(u);
 }
 for(;rounds<60;rounds++){
  for(int i=0;i<TEAM;i++){
   W u=A+96*i,t=0;int best=99;
   if(!alive(u))continue;
   w(0x800a6b84)=u;roundOf(u);
   if(!alive(u)||(h(u+4)&1))continue;
   for(int j=0;j<TEAM;j++){
    W v=A+96*j;int n=away(b(u+32)-b(v+32))+away(b(u+33)-b(v+33));
    if(alive(v)&&b(v+37)!=b(u+37)&&n<best){best=n;t=v;}
   }
   if(!t)goto over;
   int g=b(GAUGE+i),mp=h(u+44);
   W entry=0x80000000|((w(0x8003f904)&0x3ffffff)<<2);
   ((void(*)(W,W))entry)(u,t);
   if(g>=100&&b(GAUGE+i)<60)ults++;else if(h(u+44)<mp)uniques++;
   if(w(MENU+4)||w(MENU+20))fail(970);
   for(int j=0;j<TEAM;j++){
    W v=A+96*j;
    if(b(GAUGE+j)>100)fail(971);
    if(h(v+44)>h(v+62))fail(972);
    if((short)h(v+42)>(short)h(v+60))fail(973);
   }
  }
 }
over:
 for(int i=0;i<TEAM;i++)left+=alive(A+96*i);
 msg("WAR no, rounds, ultimates, mp skills, left");number(no);number(rounds);number(ults);number(uniques);number(left);output(10);
 return ults;
}
#endif
void test(void){
 msg("RISE BOOT");
 if(w(0x8003f904)!=0x0c0a401a||w(0x80015528)!=0x080a4010)fail(900);
 for(W i=0x800a6720;i<0x800b6838;i+=4)w(i)=0;
 for(W i=0;i<204800;i+=4)w(0x800b6838+i)=w(0x8018e000+i);
 // No audio engine or battle camera is initialized in this fixture.
 w(0x80021918)=w(0x800cb42c)=0x03e00008;w(0x8002191c)=w(0x800cb430)=0;
#ifdef SCENES
 scene(112,0,1,0);scene(112,0,1,35);scene(117,5,1,35);scene(128,3,1,25);scene(113,1,0,12);
 msg("RISE PASS");return;
#endif
#ifdef BATTLES
 int all=0;
 for(int i=0;i<19;i++)all+=war(i);
 if(!all)fail(974);
 msg("RISE PASS");return;
#endif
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
 msg("RISE AI 34 DAMAGE 12 SUPPORT OK");
 for(int id=112;id<146;id++){
  init(id);frame(0);frame(0x4000);frame(32);
  if(w(MENU)!=A||h(A+44)!=500)fail(id+400);
  ((void(*)(W,W))0x80015530)(A,D);
  if(h(D+42)>=1000||h(A+44)==500)fail(id+500);
  if(!b(DATA+36*(id-112)+32))continue;
  init(id);frame(0);to(2);frame(32);
  if(w(0x800a6854)!=8||w(0x800a6754)<=0x801d2000)fail(id+600);
  frame(64);if(h(A+44)!=500)fail(902);
  frame(32);frame(32);if(h(A+44)==500)fail(id+700);
 }
 msg("RISE MANUAL 34 DAMAGE 12 SUPPORT OK");
 init(120);b(M+32)=2;
 w(F)=1;b(F+41)=61;b(F+32)=4;h(F+42)=400;h(F+60)=1000;
 frame(0);to(2);frame(32);frame(0x4000);
 if(w(MENU+16)!=M)fail(903);
 frame(32);if(h(F+42)!=600)fail(904);
 init(145);w(F)=1;b(F+37)=1;b(F+41)=61;b(F+32)=2;h(F+42)=400;h(F+60)=1000;
 frame(0);to(2);frame(32);frame(0x4000);frame(32);
 if(b(0x80205000+19*3+10)!=3||b(0x80205000+19+10))fail(905);
 msg("RISE TARGET AOE CANCEL OK");
 init(112);h(A+44)=0;ai();if(h(A+44))fail(906);
 for(int id=0;id<112;id++){
  init(id);ai();if(h(A+44)!=500||w(MENU+4))fail(907);
 }
 msg("RISE ORIGINAL 112 MP OK");

 for(int id=0;id<114;id++){
  W art=ARTS+56*id;if(!b(art+5))continue;
  knightUnit(id,0);play(art,3,id);
  if(h(A+44)>=500&&h(art))fail(800+id);
 }
 msg("RISE 114 UNIQUE OK");
 int tops=0;
 for(int id=0;id<114;id++){
  W art=ARTS+56*(114+id);if(!b(art+5))continue;
  knightUnit(id,0);b(GAUGE)=100;play(art,4,id);tops++;
  if(b(GAUGE)>=100||h(A+44)<500)fail(960);
 }
 msg("RISE KNIGHT ULTIMATES");output('0'+tops/100);output('0'+tops/10%10);output('0'+tops%10);output(10);
 tops=0;
 for(int id=44;id<146;id++)if(b(0x802a0000+id)){
  W art=ARTS+56*(227+b(0x802a0000+id));
  init(id);h(D+60)=h(D+42)=4000;b(GAUGE)=100;play(art,4,id);tops++;
  if(b(GAUGE)>=100||h(A+44)<500)fail(961);
 }
 msg("RISE MONSTER ULTIMATES");output('0'+tops/100);output('0'+tops/10%10);output('0'+tops%10);output(10);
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
  msg("RISE CARD RELOAD XP SLOTS OK");
  frame(0x4000);frame(0x4000);frame(32);frame(32);
  if(b(0x80205981)||xp(46)!=27)fail(914);
  msg("RISE CARD B AUTO RELOAD OK");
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
  msg("RISE CARD SAVE XP INHERIT HIDDEN OK");
  frame(0x4000);frame(0x4000);frame(32);frame(32);
  if(b(0x80205981)||b(0x80205980)!=2)fail(915);
  frame(64);
  w(D)=3;b(D+40)=6;h(D+42)=1;b(0x800aec19)=0;b(0x800962fc)=0;
  ((void(*)(W,W))0x80015530)(A,D);
  if(b(0x80205981)||xp(46)!=27)fail(916);
  msg("RISE CARD B AUTO SAVE OK");
 }
 msg("RISE PASS");
}
