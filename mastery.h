// 114 profiles of 60 nine-bit XP totals plus two five-bit passive IDs.
#define profiles ((B*)0x8020b000)
#define cardBuffer ((B*)0x802f0000)
#define openFile ((int(*)(const char*,int))0x8006ae9c)
#define readFile ((int(*)(int,B*,int))0x8006aebc)
#define writeFile ((int(*)(int,B*,int))0x8004dc5c)
#define closeFile ((int(*)(int))0x8006aecc)
#define seekFile ((int(*)(int,int,int))0x8006aeac)
#define ROW 69
#define TOTAL (114*ROW)
static W checksum(B*p){
 W c=1;for(int i=0;i<TOTAL;i++)c=c*31+p[i];return c;
}
static int card(int slot,int save){
 const char*file=slot?"bu10:BISLPS-02661RDB":"bu10:BISLPS-02661RDA";
 int fd=openFile(file,1);if(fd<0)return 1;
 int n=readFile(fd,cardBuffer,save?384:8192);closeFile(fd);
 if(n!=(save?384:8192))return 2;
 if(*(W*)(cardBuffer+256)!=0x314d4452)return 3;
 if(!save){
  if(checksum(cardBuffer+272)!=*(W*)(cardBuffer+260))return 4;
  for(int i=0;i<TOTAL;i++)profiles[i]=cardBuffer[i+272];
  return 0;
 }
 for(int i=0;i<TOTAL;i++)cardBuffer[i+272]=profiles[i];
 *(W*)(cardBuffer+260)=checksum(profiles);
 fd=openFile(file,2);if(fd<0)return 5;
 n=seekFile(fd,256,0)==256?writeFile(fd,cardBuffer+256,7936):-1;
 closeFile(fd);return n==7936?0:6;
}
#define gain ((B*)0x80205900)
#define wings ((B*)0x80205940)
#define autoCard (*(B*)0x80205980)
#define lastError (*(B*)0x80205981)
static int knight(Unit*u){return (u->flags&2)&&u->other<114&&!monster(u);}
static B* profile(Unit*u){return profiles+ROW*u->other;}
static int job(Unit*u){return u->id<44?u->id:u->id-68;}
static int bitIndex(int c){return c<60?9*c:540+5*(c-60);}
static int field(B*r,int c){
 int bit=bitIndex(c);r+=bit/8;
 return ((r[0]|(c==61?0:r[1]<<8))>>(bit%8))&(c<60?511:31);
}
static void put(B*r,int c,int v){
 int bit=bitIndex(c),n=bit%8;r+=bit/8;
 int word=((r[0]|(c==61?0:r[1]<<8))&~((c<60?511:31)<<n))|(v<<n);
 r[0]=word;if(c!=61)r[1]=word>>8;
}
static int learned(B*r,int p){
 static const B pairs[][2]={{44,45},{3,49},{50,58},{14,12},{54,48},{10,32},{55,33}};
 if(!p)return 1;
 if(p<=16)return field(r,p+43)==300;
 return p<=23&&field(r,pairs[p-17][0])==300&&field(r,pairs[p-17][1])==300;
}
static int has(Unit*u,int p){
 if(!knight(u)||u->level<10||(u->id==111+p&&p<=16))return 0;
 B*r=profile(u);
 return (field(r,60)==p||(u->level>=20&&field(r,61)==p))&&learned(r,p);
}
static void syncMove(Unit*u){
 int i=u-units,want=u->flight&&has(u,21);
 if(wings[i]&&!want){if(u->move)u->move--;wings[i]=0;}
 if(!wings[i]&&want&&u->move<15){u->move++;wings[i]=1;}
}
static void earn(Unit*u,int n){
 if(!knight(u))return;
 int i=u-units,c=job(u);B*r=profile(u);
 n=min(n,50-gain[i]);gain[i]+=n;
 put(r,c,min(300,field(r,c)+n));
}
static int rankBonus(Unit*u){
 if(!knight(u))return 0;
 int xp=field(profile(u),job(u));
 return xp>=200?8:xp>=120?5:xp>=50?3:0;
}
static void defeat(Unit*a,Unit*d){
 earn(a,knight(d)?(d->other<6?20:10):5);
 if(has(a,4))heal(a,8,0);
 int last=knight(d);
 each(v)if(v!=d&&live(v)&&knight(v)){
  if(v->side==d->side)last=0;
  if(has(v,20)&&dist(d,v)<=2)heal(v,0,10);
 }
 if(!last)return;
 // Last leader on the castle tile is the battle-side capture signal.
 int castle=0;
 if((unsigned)d->x<32&&(unsigned)d->y<32){
  int tile=((B*)0x800aec18)[32*d->y+d->x];
  castle=((B*)0x800962f8)[8*tile+4]==7;
 }
 each(v)if(live(v)&&v->side==a->side)earn(v,castle?25:10);
 if(autoCard)lastError=card(autoCard-1,1);
}
void retaliation(Unit*a,Unit*d,int attack){
 void(*hit)(Unit*,Unit*,int)=(void*)0x80036720;
 hit(a,d,attack);
 if(ok(a)&&ok(d)&&live(a)&&live(d)&&has(a,18)&&roll(15))hit(a,d,attack);
}
// Preserve native prices and availability. Apply a rebate once per cast.
int nativeCast(Unit*a,Unit*d,int flags,int cost){
 if(ok(a))charge(a,10);
 if(ok(a)&&knight(a)){
  earn(a,3);
  if(has(a,22)&&cost>0)a->mp=min(a->maxMP,a->mp+pct(cost,15));
 }
 return ((int(*)(Unit*,Unit*,int))0x800376f4)(a,d,flags);
}
