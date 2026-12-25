// OVER2 command hooks. Native menu states 0..3 and -1 belong to the game.
// Our private states 7, 8, 9 are ignored by the attack dispatcher.
#define REG(p) (*(volatile W*)(p))
#define phase REG(0x800a6854)
#define cursor REG(0x800a6834)
#define pad REG(0x800a67b4)
#define nativeList ((void(*)(int,B*))0x800c49dc)
#define sound ((void(*)(int))0x80021918)
#define text ((void(*)(const char*,int,int,int,int))0x80020470)
#define panel ((void(*)(int,int,int,int,int))0x8001cdbc)
static int expanded(Unit*u){return ok(u)&&live(u)&&(unsigned)(u->id-112)<34;}
// Rows: 0 native attacks, 1 active, 2 class support, 3 Unique, 4 Ultimate.
static Art* rowArt(Unit*u,int row){return row>=3?artFor(u,row==4):0;}
static int menuUser(Unit*u){
 return ok(u)&&live(u)&&((expanded(u)&&(get(u,1)||get(u,2)))||artFor(u,0)||artFor(u,1));
}
static Unit* artNearest(Unit*u,Art*k){
 Unit*best=0;
 each(v)if(artEligible(u,k,v)&&(!best||dist(u,v)<dist(u,best)))best=v;
 return best;
}
int canAttack(void){
 int native=((int(*)(void))0x800c43dc)();
 Unit*u=current;
 return native||(ok(u)&&live(u)&&(knight(u)||artFor(u,0)))||(expanded(u)&&(get(u,2)||get(u,1)))||
  (menuUser(u)&&gauge[u-units]>=FULL);
}
void cancelTarget(void){
 menu->pending=menu->armed=menu->target=0;menu->art=0;
 ((void(*)(void))0x800c48d4)();
}
// Only the final player confirmation can arm the hit hook. No targeting
// previews, counterattacks or later attacks inherit a missed action.
void commitAttack(Unit*a,Unit*d){
 menu->armed=0;
 if(menu->pending==a&&a==current&&menuUser(a)&&ok(d)&&live(d)&&a->side!=d->side){
  menu->target=d;menu->armed=a;
 }
 menu->pending=0;
 ((void(*)(Unit*,Unit*))0x80036398)(a,d);
 menu->armed=menu->target=0;menu->art=0;
}
static void digits(int n,int x,int y,int col){
 char buf[6];int i=5;buf[i]=0;
 do{buf[--i]='0'+n%10;n/=10;}while(n&&i);
 text(buf+i,x,y,83,col);
}
// 0x800c43dc stores 1 for an attack that is out of range and 0 for a usable one.
static int normal(int count,B*flags){
 for(int i=0;i<count&&i<3;i++)if(!flags[i])return 1;
 return 0;
}
static void finishPanel(void);
static int rowOn(Unit*u,int row,int count,B*flags){
 return row==0?normal(count,flags):row<3?get(u,row)!=0:rowArt(u,row)!=0;
}
static void paint(Unit*u,int count,B*flags){
 int white=0x2335,gray=0x22f5,y=68;
 panel(12,36,296,152,82);
 text("ACTIVE SKILL",24,46,83,white);
 text("MP",220,46,83,white);digits(u->mp,246,46,white);
 for(int i=0;i<5;i++){
  if(!rowOn(u,i,count,flags))continue;
  Art*art=rowArt(u,i);
  Skill*k=i&&i<3?get(u,i):0;
  int cost=art?artPrice(u,art):k?price(u,k):0;
  int color=art?(artReady(u,art)&&(art->kind<2||artNearest(u,art))?white:gray):
   (i!=2||nearest(u))&&cost<=u->mp?white:gray;
  if(i==menu->row)text(">",22,y,83,white);
  if(i){
   const char *src=art?art->name:(const char*)(0x8020e500+k->fx*32);
   char label[23];int n=0;
   while(n<22&&src[n]){label[n]=src[n];n++;}label[n]=0;
   text(label,38,y,83,color);
   if(i<4)digits(cost,252,y,color);
   else{digits(gauge[u-units],240,y,color);text("%",264,y,83,color);}
  }else text("Normal attack",38,y,83,color);
  y+=18;
 }
 int row=menu->row;
 Art*art=rowArt(u,row);
 Skill*k=row&&row<3?get(u,row):0;
 const char*tip="Select target";
 if(!row)tip="Original attacks";
 if(row==2){
  switch(u->id){
   case 130:case 135:case 145:tip="Choose enemy / 3";break;
   case 123:tip="Choose monster / 3";break;
   case 124:tip="Allied monsters / 2";break;
   case 125:tip="Allied monsters / 3";break;
   default:tip="Allies / 2";break;
  }
 }
 if(row==2&&!nearest(u))tip="No target";
 if(k&&price(u,k)>u->mp)tip="Not enough MP";
 if(art){
  tip=!artReady(u,art)?ultimate(art)?"Rune Gauge not full":"Not enough MP":
   art->kind<2?"Select target":!artNearest(u,art)?"No target":art->kind==2?"Allies":"Enemies";
  text("Range",176,164,83,gray);digits(art->range,228,164,gray);
 }
 text(tip,24,164,83,white);
 if(knight(u)&&!art)text("> Mastery",196,164,83,white);
 finishPanel();
}
static void finishPanel(void){
 // Same texture page restore and ordering table as the native attack list.
 W*p=*(W**)0x800a67c0;
 ((B*)p)[3]=1;p[1]=0xe1000000|(*(H*)0x800a6800&0x9ff);
 *(W**)0x800a67c0=p+2;
 ((void(*)(W*,W*))0x800553ec)((W*)(REG(0x800a67a0)+444),p);
}
#include "targeting.h"
#include "master-menu.h"
void commands(int count,B*flags){
 Unit*u=current;
 if(ok(u)&&live(u)&&knight(u)){
  // The native list opens through 0 and 1, then waits for input in 2.
  int empty=!normal(count,flags)&&!menuUser(u);
  if(phase==10||(empty&&phase==0)||((phase<=2||phase==7)&&(pad&0x2000))){
   manager(u,empty);return;
  }
 }
 if(!menuUser(u)){
  menu->pending=0;nativeList(count,flags);return;
 }
 if(phase==0){
  menu->pending=menu->armed=0;menu->art=0;
  int first=0;while(first<4&&!rowOn(u,first,count,flags))first++;
  menu->row=first;phase=7;paint(u,count,flags);return;
 }
 if(phase!=7&&phase!=8){
  if(phase==9)phase=0;
  nativeList(count,flags);return;
 }
 if(phase==8){selectSupport(u);return;}
 int row=menu->row;
 if(pad&64){
  sound(4);
  menu->pending=0;menu->art=0;cursor=phase=~0u;return;
 }
 if(phase==7&&(pad&0x5000)){
  int step=pad&0x1000?4:1;
  do{row=(row+step)%5;}while(!rowOn(u,row,count,flags));
  menu->row=row;
 }else if(pad&32){
  Art*art=rowArt(u,row);
  Skill*k=row&&row<3?get(u,row):0;
  if(art){
   if(!artReady(u,art)||(art->kind>=2&&!artNearest(u,art)))sound(4);
   else if(art->kind>=2){
    menu->art=art;menu->focus=artNearest(u,art);phase=8;preview(u,menu->focus,1);return;
   }else{
    sound(1);menu->pending=u;menu->art=art;
    if(!count)*(volatile B*)0x800e7efc=0x39;
    cursor=0;phase=~0u;return;
   }
  }else if((row==2&&!nearest(u))||(!row&&!normal(count,flags))||(row&&(!k||price(u,k)>u->mp))){
   sound(4);
  }else if(!row){
   phase=9;return;
  }else if(row==1){
   sound(1);menu->pending=u;menu->art=0;
   // Master Jinn has no basic attack. Borrow the caster targeting record
   // only in the transient battle list for this confirmed skill.
   if(!count)*(volatile B*)0x800e7efc=0x39;
   cursor=0;phase=~0u;return;
  }else{
   menu->art=0;menu->focus=nearest(u);phase=8;preview(u,menu->focus,1);return;
  }
 }
 paint(u,count,flags);
}
