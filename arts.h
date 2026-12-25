// Unique and Ultimate arts. One record per Rune Knight ID, then one per
// final-tier monster class. Written by Art.cs at 0x802a0100.
typedef struct {
 H mp,power;
 B kind,on,range,shape;      // kind 0 physical, 1 magic, 2 support, 3 curse
 B radius,elem,chance,turns; // shape 0 single, 1 around target, 2 around self, 3 line
 H ops; B drain,crit;
 B atk,def,ward,agi;         // allied side
 B mend,mana,step,weak;
 B vuln,blind,burn,pierce;   // enemy side
 B exec,style,pad[2];
 char name[24];
} Art;
_Static_assert(sizeof(Art)==56,"art");
enum { STUN=1,POISON=2,CLEANSE=4,NOCOUNTER=8,DISPEL=16 };
#define HEROES 114
#define KINGS 6
#define FULL 100
#define monsterArt ((B*)0x802a0000)
#define arts ((Art*)0x802a0100)
#define gauge ((B*)0x80205a00)
static int hero(Unit*u){return (u->flags&2)&&u->other<HEROES;}
static int ultimate(Art*k){return k>=arts+HEROES;}
static Art* artFor(Unit*u,int top){
 int n;
 if(hero(u)){
  if(top&&u->other>=KINGS&&u->level<10)return 0;
  n=u->other+(top?HEROES:0);
 }else{
  if(!top||(u->flags&2)||!monsterArt[u->id])return 0;
  n=2*HEROES-1+monsterArt[u->id];
 }
 return arts[n].on?arts+n:0;
}
// The gauge lives only in battle RAM, so campaign and Mastery saves keep
// their 1.1 layout. The six rulers charge a quarter faster.
static void charge(Unit*u,int n){
 if(!artFor(u,1))return;
 if(hero(u)&&u->other<KINGS)n+=n/4;
 B*g=gauge+(u-units);*g=min(FULL,*g+n);
}
// anim bytes 4..7: draws left, style, big flag, delay before the first draw.
static void showArt(Unit*u,Art*k,int caster){
 volatile B*f=anim(u);int big=caster&&ultimate(k);
 if(!caster&&f[4]&&f[6])return;
 f[4]=0;f[5]=k->style;f[6]=big;f[7]=caster?0:ultimate(k)?30:8;f[4]=big?60:24;
}
