// PS-X, little-endian R3000. No heap or global initializers.
typedef unsigned char B;
typedef unsigned short H;
typedef unsigned int W;
typedef struct {
 W flags; H status,oldStatus; B skip[24];
 signed char x,y; B skip2[3],side,index,leader,other,id;
 H hp,mp; B timer[9],pad; H oldHP,oldMP,maxHP,maxMP;
 B str,intel,agi,level,rest[5],move,flight,def,tail[20];
} Unit;
_Static_assert(sizeof(Unit)==96 && __builtin_offsetof(Unit,id)==41 && __builtin_offsetof(Unit,move)==73,"unit");
typedef struct { H power,extra,mp; B turns,fx,on,magic; H pad; } Skill;
typedef struct {
 B used,valid; signed char x,y;
 B buff,atk,shield,ward,agi,step,weak,down,vulnerable,blind,venom,follow,poison,stun,noCounter;
} State;
#define units ((Unit*)0x800afc58)
#define states ((State*)0x80205000)
#define settings ((Skill*)0x8020e000)
#define seed (*(W*)0x80205ff0)
#define apply ((void (*)(Unit*,int))0x80037a94)
#define each(u) for(Unit *u=units;u<units+42;u++)
static int ok(Unit*u){W n=(W)u-(W)units;return n<42*96 && n%96==0;}
static State* st(Unit*u){return states+(u-units);}
static int live(Unit*u){return (u->flags&1)&&u->hp && u->hp<=32767;}
static int monster(Unit*u){return (u->id>=44&&u->id<112)||u->id>=128;}
static int absval(int n){return n<0?-n:n;}
static int max(int a,int b){return a>b?a:b;}
static int min(int a,int b){return a<b?a:b;}
static int dist(Unit*a,Unit*b){
 int x=absval(a->x-b->x),y=absval(a->y-b->y)-x/2;
 if(y>0&&(x&1)&&((a->x&1)?a->y<b->y:b->y<a->y))y--;
 return x+max(0,y);
}
static int moved(Unit*u){
 State*s=st(u);Unit last;
 if(!s->valid)return 0;
 last.x=s->x;last.y=s->y;return dist(u,&last);
}
static Skill* get(Unit*u,int n){
 if((unsigned)(u->id-112)>=34)return 0;
 Skill*k=settings+(u->id-112)*3+n;
 return k->on?k:0;
}
static int role(Unit*u){return get(u,0)?u->id:0;}
static int pct(int v,int p){return v*p/100;}
static void heal(Unit*u,int h,int m){
 if(h)u->hp=min(u->maxHP,u->hp+pct(u->maxHP,h));
 if(m)u->mp=min(u->maxMP,u->mp+pct(u->maxMP,m));
}
static volatile B* anim(Unit*u){return (volatile B*)(0x80206000+((W)u&8191));}
static void show(Unit*u,Skill*k){
 if(k){volatile B*f=anim(u);if(f[1]&&f[2]!=k->fx)f[3]=f[2]+1;
  f[2]=k->fx;f[1]=18;}
}
static int proc(Unit*u,Skill*k){show(u,k);return k->power;}
static int roll(int chance){
 seed=seed*1664525u+1013904223u;
 return (seed>>16)%100<(unsigned)chance;
}
#include "arts.h"
#include "mastery.h"
static int price(Unit*u,Skill*k){
 int cost=k->mp;
 if(has(u,22))cost-=pct(cost,15);
 if(role(u)==140)cost-=pct(cost,get(u,0)->power);
 return cost;
}
static int spend(Unit*u,Skill*k){
 if(!k)return 0;
 int cost=price(u,k);
 if(u->mp<cost)return 0;
 u->mp-=cost;show(u,k);return 1;
}
typedef struct { Unit *pending,*armed,*target; int row; Unit *focus; Art *art; } Menu;
#define menu ((volatile Menu*)0x80205800)
#define current (*(Unit* volatile*)0x800a6b84)
void reset(Unit*u){
 if(!ok(u))return;
 menu->pending=menu->armed=0;menu->art=0;
 State*s=st(u);
 for(int j=0;j<sizeof(State);j++)((B*)s)[j]=0;
 anim(u)[1]=anim(u)[3]=anim(u)[4]=0;
 gauge[u-units]=gain[u-units]=wings[u-units]=0;earn(u,5);syncMove(u);
}
static void step(Unit*u,int add){
 int v=min(add,15-min(u->move,15));u->move+=v;st(u)->step+=v;
}
static void expire(Unit*u){
 State*s=st(u);
 u->move-=min(u->move,s->step);s->step=0;
 u->agi-=min(u->agi,s->agi);s->agi=0;
 s->atk=s->shield=s->ward=s->buff=0;
}
static void debuff(Unit*u,int turns,int atk,int def,int blind){
 State*s=st(u);
 s->weak=turns;s->down=atk;s->vulnerable=def;s->blind=blind;
}
static int eligible(Unit*u,Unit*v){
 int id=u->id,d=dist(u,v);
 if(!live(v))return 0;
 if(id==130||id==135||id==145)return v->side!=u->side && d<=3;
 if(v->side!=u->side)return 0;
 if(id>=123&&id<=125)return monster(v)&&d<=(id==124?2:3);
 return d<=2;
}
static Unit* nearest(Unit*u){
 Unit*best=0;
 each(v)if(eligible(u,v)&&(!best||dist(u,v)<dist(u,best)))best=v;
 return best;
}
static int radius(Unit*u){
 switch(u->id){
 case 130:case 135:case 145:case 123:return 0;
 default:return u->id==125?3:2;
 }
}
static int inSupport(Unit*u,Unit*focus,Unit*v){
 if(!live(v))return 0;
 if(!radius(u))return v==focus;
 return v->side==u->side&&(!(u->id>=123&&u->id<=125)||monster(v))&&dist(focus,v)<=radius(u);
}
static int support(Unit*u,Skill*k,Unit*best){
 if(!ok(best)||!eligible(u,best)||!spend(u,k))return 0;
 int p=k->power+pct(k->power,rankBonus(u)),q=k->extra,t=k->turns;
 earn(u,3);charge(u,12);
 each(v)if(inSupport(u,best,v)){
  State*s=st(v);
  if(u->side!=v->side){
   if(v!=best)continue;
   debuff(v,t,u->id==145?0:p,u->id==130?0:p,0);
   if(u->id==130){expire(u);st(u)->atk=q;st(u)->buff=t;}
   continue;
  }
  if(u->id==123&&v!=best)continue;
  expire(v);s->buff=t;
  switch(u->id){
   case 120:heal(v,p,0);s->shield=q;break;
   case 123:case 124:s->atk=p;s->shield=q;break;
   case 125:s->atk=s->shield=p;step(v,q);break;
   case 134:case 140:s->ward=p;break;
   case 139:heal(v,p,0);s->atk=q;break;
   case 142:s->agi=min(255-v->agi,pct(v->agi,p));v->agi+=s->agi;step(v,q);break;
   case 143:s->shield=p;break;
  }
  if(u->id==120||u->id==134){v->status&=~16;if(s->stun)v->status&=~1;s->venom=s->stun=s->poison=0;}
 }
 return 1;
}
void tick(Unit*u){
 if(!ok(u)||!live(u))return;
 State*s=st(u);
 charge(u,6);
 if(s->buff&&!--s->buff)expire(u);
 if(s->weak&&!--s->weak)debuff(u,0,0,0,0);
 if(s->follow){u->move-=min(u->move,s->follow);s->follow=0;}
 if(s->stun&&!--s->stun)u->status&=~1;
 if(s->poison&&!--s->poison){u->status&=~16;s->venom=0;}
 if(s->venom&&(u->status&16)){u->hp=max(1,u->hp-u->maxHP/10);s->venom--;}
 Skill*k=get(u,0);
 if(has(u,13))each(v)if(live(v)&&monster(v)&&v->side==u->side&&v->leader==u->leader)heal(v,3,0);
 switch(role(u)){
  case 124:case 125:case 134:
   each(v)if(live(v)&&v->side==u->side&&(u->id==134?dist(u,v)<=k->extra:monster(v)&&v->leader==u->leader)){
    heal(v,u->id==125?k->extra:k->power,0);show(u,k);
   }break;
  case 138:if(moved(u))break;
  case 141:heal(u,proc(u,k),0);break;
  case 142:heal(u,0,proc(u,k));break;
 }
 s->x=u->x;s->y=u->y;s->valid=1;

}
int aim(Unit*a,Unit*d,int score,int elem){
 int n=((int (*)(Unit*,Unit*,int,int))0x800377cc)(a,d,score,elem);
 if(!ok(a)||!ok(d))return n;
 if(menu->armed==a&&menu->target==d&&menu->art&&ultimate(menu->art))return 255;
 Skill*k=get(a,0);
 switch(role(a)){
  case 114:case 131:n+=k->extra;show(a,k);break;
  case 121:if(!moved(a))n+=proc(a,k);break;
 }
 if(role(d)==144)n-=proc(d,get(d,0));
 if(has(a,10)&&!moved(a))n+=10;
 return n-st(a)->blind;
}
static int aura(Unit*a,Unit*d,int magic){
 int atk=0,def=0,fear=0;
 each(v)if(live(v)){
  if(knight(v)){
   if(v->side==a->side&&monster(a)&&v->leader==a->leader){
    if(has(v,12))atk=max(atk,5);
    if(has(v,14))atk=max(atk,8);
   }
   if(v->side==d->side){
    if((has(v,1)||(magic&&has(v,9)))&&dist(d,v)<=2)def=max(def,8);
    if(monster(d)&&v->leader==d->leader){
     if(has(v,14))def=max(def,8);
     if(has(v,23))def=max(def,10);
    }
   }
  }
  Skill*k=get(v,0);if(!k)continue;
  if(v->side==a->side){
   if((v->id==132&&dist(a,v)<=k->extra)||((v->id==123||v->id==125)&&monster(a)&&a->leader==v->leader))
    atk=max(atk,proc(v,k));
  }else if(v->side==d->side){
   if(((v->id==112||(magic&&v->id==120))&&dist(d,v)<=k->extra)||(v->id==125&&monster(d)&&v->leader==d->leader))
    def=max(def,proc(v,k));
   if(v->id==135&&dist(a,v)<=k->extra)fear=max(fear,proc(v,k));
  }
 }
 return atk-def-fear;
}
static void status(Unit*d,int mask,int duration,int chance){
 if(!(d->flags&0x40)&&roll(d->id==109?chance/2:chance)){
  State*s=st(d);
  if(mask==1){if(!(d->status&1)||s->stun)s->stun=duration+1;}
  else if(!(d->status&16)||s->poison)s->poison=duration+1;
  d->status|=mask;
 }
}
static void effect(Unit*a,Unit*d,Skill*k){
 int q=k->extra,t=k->turns;
 switch(a->id){
 case 112:case 124:case 129:status(d,1,t,q);break;
 case 115:debuff(d,t,0,q,0);break;
 case 119:case 126:case 128:case 133:case 137:
  status(d,16,t,q);if(a->id==137&&(d->status&16))st(d)->venom=t;break;
 case 144:if(roll(q))debuff(d,t,0,0,25);break;
 }
}
static int revive(Unit*d,int damage){
 if(damage>=d->hp&&role(d)==139&&!st(d)->used&&!(d->flags&0x40)){
  st(d)->used=1;d->hp=max(1,pct(d->maxHP,proc(d,get(d,0))));return 0;
 }
 return damage;
}
static int inBlast(Unit*a,Unit*d,Skill*k,Unit*v){
 int r=0,line=0;Unit*center=d;
 switch(a->id){
 case 114:r=k->extra;center=a;break;
 case 129:r=1;center=a;break;
 case 120:case 125:case 139:case 142:case 145:r=k->extra;break;
 case 124:case 131:r=1;break;
 case 121:case 132:r=k->extra;center=a;line=1;break;
 case 141:r=2;center=a;break;
 default:return 0;
 }
 return dist(v,center)<=r&&(!line||dist(a,d)+dist(d,v)==dist(a,v));
}
static int limitFor(Unit*a,Skill*k){return a->id==141?k->extra-1:42;}
static void splash(Unit*a,Unit*d,Skill*k,int damage){
 int limit=limitFor(a,k);
 each(v)if(limit>0&&v!=d&&live(v)&&a->side!=v->side&&inBlast(a,d,k,v)){
  effect(a,v,k);limit--;
  int n=revive(v,damage);
  if(n>=v->hp&&!(v->flags&0x40))defeat(a,v);
  if(n)apply(v,n);
 }
}
static int elemental(Unit*d,int n,int element){
 return ((int(*)(Unit*,int,int))0x80037830)(d,n,element);
}
static int infused(Unit*a,Unit*d,int n){
 switch(a->id){
 case 112:case 120:case 122:case 127:case 134:return elemental(d,n,3);
 case 113:case 130:case 135:case 144:case 145:return elemental(d,n,24);
 case 123:case 139:return elemental(d,n,192);
 case 125:return elemental(d,n,0x410);
 case 136:return elemental(d,n,0x88);
 case 142:return elemental(d,n,0x3000);
 case 143:return elemental(d,n,0x2001);
 case 140:{
  int best=0;
  for(int e=3;e<=0x3000;e*=8)best=max(best,elemental(d,n,e));
  return best;
 }
 default:return n;
 }
}
#include "artfight.h"
void impact(Unit*d,int base,Unit*a,int magic){
 if(ok(a))st(a)->noCounter=0;
 if(!ok(a)||!ok(d)||a->side==d->side||base<=0||!live(a)||!live(d)){apply(d,base);return;}
 Skill*p=get(a,0),*k=get(a,1),*guard=get(d,0);
 int id=role(a),enemy=role(d),bonus=0,drain=0;
 State*x=st(a),*y=st(d);
 int armed=menu->armed==a&&menu->target==d;
 Art*art=armed?menu->art:0;
 int sure=art&&ultimate(art);
 if(!sure&&!magic&&enemy==117&&roll(guard->power)){show(d,guard);return;}
 switch(id){
 case 113:if(!magic)drain=proc(a,p);break;
 case 114:case 121:case 144:
  if((id!=121||!moved(a))&&roll(id==114?p->power:p->extra)){bonus=50;show(a,p);}break;
 case 116:if(!d->flight)bonus=proc(a,p);break;
 case 118:if(d->hp<pct(d->maxHP,p->extra))bonus=proc(a,p);break;
 case 119:if(a->maxHP)bonus=proc(a,p)*(100-a->hp*100/a->maxHP)/max(1,p->extra);break;
 case 122:bonus=min(proc(a,p)*moved(a),p->extra);break;
 case 126:if((d->status&0x77)||y->weak)bonus=proc(a,p);break;
 case 127:if(!x->follow){x->follow=min(proc(a,p),15-min(a->move,15));a->move+=x->follow;}break;
 case 129:if(a->hp<pct(a->maxHP,p->extra))bonus=proc(a,p);break;
 case 133:if(!magic&&roll(p->power)){bonus=p->extra;show(a,p);}break;
 case 136:if(d->status&17)bonus=proc(a,p);break;
 }
 int cast=0;
 if(armed){
  menu->armed=0;menu->art=0;
  cast=art?payArt(a,art):spend(a,k);
  if(!cast)art=0;
 }
 if(art){
  magic=art->kind==1;
  base=artBase(a,d,art,base);
  drain=max(drain,art->drain);
  if(art->ops&NOCOUNTER)x->noCounter=1;
  if(roll(art->crit))bonus+=50;
  if(d->hp<pct(d->maxHP,30))bonus+=art->exec;
 }else if(cast){
  magic=k->magic;
  int power=k->power,q=k->extra;
  if(magic)base=max(1,power+a->intel-d->intel/2);
  else{
   if(a->id==117||a->id==136)power*=q;
   if(a->id==119||a->id==133)power*=2;
   if(a->id==118){base+=pct(d->def,q);if(!magic)x->noCounter=1;}
   if(a->id==113)a->hp=max(1,a->hp-pct(a->hp,q));
   if(a->id==122&&(((int(*)(Unit*))0x80037a54)(d)&56))bonus+=q;
   if(a->id==138)drain=q;
   base=pct(base,power);
  }
  base=infused(a,d,base);
 }
 if(!sure&&((!magic&&has(d,6)&&roll(12))||(has(d,19)&&2*d->hp<d->maxHP&&roll(15))))return;
 bonus+=rankBonus(a);
 if(has(a,2)&&!magic)drain=max(drain,12);
 if(has(a,3)&&roll(10))bonus+=50;
 if(has(a,5)&&!d->flight)bonus+=12;
 if(has(a,7)&&d->hp<pct(d->maxHP,30))bonus+=25;
 if(has(a,8)&&a->maxHP)bonus+=2*((100-a->hp*100/a->maxHP)/10);
 if(has(a,11))bonus+=min(18,3*moved(a));
 if(has(a,15)&&((d->status&0x77)||y->weak))bonus+=15;
 if(has(a,16)&&!x->follow&&a->move<15){x->follow=1;a->move++;}
 if(has(d,17)&&(((int(*)(Unit*))0x80037a54)(a)&63))bonus-=20;
 earn(a,cast?5:2);
 if(!sure)charge(a,10);
 charge(d,6+min(30,50*min(base,d->hp)/max(1,d->maxHP)));
 bonus+=aura(a,d,magic)+x->atk-x->down+y->vulnerable-y->shield-(magic?y->ward:0);
 if(enemy==143||(enemy==128&&!magic))bonus-=proc(d,guard);
 if(!bonus&&!cast&&!id&&!enemy&&!drain&&base<d->hp){apply(d,base);return;}
 int n=min(9999,max(1,pct(base,max(10,100+bonus))));
 if(art){hex(a,d,art);artSplash(a,d,art,n);showArt(d,art,0);}
 else if(cast){effect(a,d,k);splash(a,d,k,n);show(a,k);}
 n=revive(d,n);if(!n)return;
 int dealt=min(n,d->hp),kill=n>=d->hp&&!(d->flags&0x40);
 if(kill){defeat(a,d);if(!sure)charge(a,15);}
 if(drain)a->hp=min(a->maxHP,a->hp+pct(dealt,drain));
 if(kill&&(id==115||id==145))heal(a,proc(a,p),p->extra);
 if(enemy==130&&magic)a->hp=max(1,a->hp-pct(dealt,proc(d,guard)));
 if(enemy==137&&dist(a,d)==1)status(a,16,guard->turns,proc(d,guard));
 apply(d,n);
}
// Called instead of the melee-distance check just before the counter branch.
int counter(Unit*a,int y,int ax,int ay){
 if(ok(a)&&st(a)->noCounter){st(a)->noCounter=0;return 2;}
 return ((int(*)(int,int,int,int))0x800395cc)(*(volatile int*)0x80205ff4,y,ax,ay);
}
void reach(int x,int y,int range,int flags){
 Unit*u=*(Unit**)0x800a6b84;
 if(ok(u)){
  Art*art=menu->pending==u?menu->art:0;
  Skill*k=menu->pending==u&&!art?get(u,1):0;
  if(role(u)==131){range+=get(u,0)->power;show(u,get(u,0));}
  if(k&&u->mp>=price(u,k)){
   if(k->magic)range=max(range,3);
   switch(u->id){
   case 116:case 121:case 127:case 131:case 132:range=max(range,k->extra);break;
  }
   }
  if(art&&artReady(u,art))range=max(range,art->range);
  if(k||art||role(u)==131)range=min(12,range);
 }
 ((void(*)(int,int,int,int))0x800c976c)(x,y,range,flags);
}
#include "menu.h"
#include "ai.h"

#include "overlay.h"
