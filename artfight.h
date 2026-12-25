static int artPrice(Unit*u,Art*k){
 int cost=k->mp;
 if(ultimate(k))return 0;
 if(has(u,22))cost-=pct(cost,15);
 return cost;
}
static int artReady(Unit*u,Art*k){
 return ultimate(k)?gauge[u-units]>=FULL:u->mp>=artPrice(u,k);
}
static int payArt(Unit*u,Art*k){
 if(!artReady(u,k))return 0;
 if(ultimate(k))gauge[u-units]=0;
 else{u->mp-=artPrice(u,k);charge(u,12);}
 showArt(u,k,1);return 1;
}
static int artEligible(Unit*u,Art*k,Unit*v){
 return live(v)&&(v->side==u->side)==(k->kind==2)&&dist(u,v)<=k->range;
}
static int artArea(Unit*u,Art*k,Unit*focus,Unit*v){
 if(!live(v)||(v->side==u->side)!=(k->kind==2))return 0;
 return k->shape?dist(focus,v)<=k->radius:v==focus;
}
static int artBlast(Unit*a,Unit*d,Art*k,Unit*v){
 switch(k->shape){
 case 1:return dist(d,v)<=k->radius;
 case 2:return dist(a,v)<=k->radius;
 case 3:return dist(a,v)<=k->radius&&dist(a,d)+dist(d,v)==dist(a,v);
 }
 return 0;
}
// A Unique never refunds MP to its own caster, or it would pay for itself.
static void bless(Unit*u,Unit*v,Art*k){
 heal(v,k->mend,v==u&&!ultimate(k)?0:k->mana);
 State*s=st(v);
 if(k->ops&CLEANSE){v->status&=~16;if(s->stun)v->status&=~1;s->venom=s->stun=s->poison=0;s->weak=0;debuff(v,0,0,0,0);}
 if(!(k->atk|k->def|k->ward|k->agi|k->step))return;
 expire(v);s->buff=k->turns;
 s->atk=k->atk;s->shield=k->def;s->ward=k->ward;
 s->agi=min(255-v->agi,pct(v->agi,k->agi));v->agi+=s->agi;
 step(v,k->step);
}
static void hex(Unit*a,Unit*v,Art*k){
 if(k->ops&DISPEL)expire(v);
 if(k->ops&STUN)status(v,1,k->turns,k->chance);
 if(k->ops&POISON)status(v,16,k->turns,k->chance);
 if(k->weak|k->vuln|k->blind)debuff(v,k->turns,k->weak,k->vuln,k->blind);
 if(k->burn){
  int n=min(v->mp,pct(v->maxMP,k->burn));
  v->mp-=n;a->mp=min(a->maxMP,a->mp+n/4);
 }
}
static int blesses(Art*k){
 return (k->ops&CLEANSE)|k->mend|k->mana|k->atk|k->def|k->ward|k->agi|k->step;
}
static int castArt(Unit*u,Art*k,Unit*focus){
 if(!ok(focus)||!artEligible(u,k,focus)||!payArt(u,k))return 0;
 earn(u,3);
 each(v)if(artArea(u,k,focus,v)){
  if(k->kind==2)bless(u,v,k);else hex(u,v,k);
  showArt(v,k,0);
 }
 return 1;
}
static const H masks[]={0,3,0x18,0xc0,0x600,0x3000};
static int artBase(Unit*a,Unit*d,Art*k,int base){
 if(k->kind==1)base=max(1,k->power+a->intel-d->intel/2);
 else base=pct(base+pct(d->def,k->pierce),k->power);
 return k->elem&&k->elem<6?elemental(d,base,masks[k->elem]):base;
}
// The primary target takes the full hit. Everyone else in the area takes 75%.
static void artSplash(Unit*a,Unit*d,Art*k,int damage){
 damage=max(1,pct(damage,75));
 if(k->shape)each(v)if(v!=d&&live(v)&&v->side!=a->side&&artBlast(a,d,k,v)){
  hex(a,v,k);showArt(v,k,0);
  charge(v,6);
  int n=revive(v,damage);
  if(n>=v->hp&&!(v->flags&0x40)){defeat(a,v);if(!ultimate(k))charge(a,15);}
  if(n)apply(v,n);
 }
 if(blesses(k))each(v)if(live(v)&&v->side==a->side&&dist(a,v)<=2)bless(a,v,k);
}
