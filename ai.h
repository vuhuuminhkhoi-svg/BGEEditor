// Enter only at the AI's three execution calls, after its position and
// intended action are known. Keep stock targeting for the attack animation.
static int supportScore(Unit*a,Unit*focus){
 int score=0;
 each(v)if(inSupport(a,focus,v)){
  State*s=st(v);
  int hurt=(v->maxHP-v->hp)*100/max(1,v->maxHP);
  if(v->side!=a->side){
   if(!s->weak&&hurt<70)score+=45+min(40,(v->str+v->intel)/4);
  }else{
   if((a->id==120||a->id==134)&&((v->status&16)||s->stun))score+=110;
   if(a->id==120||a->id==139)score+=min(100,hurt*2);
   if(!s->buff){
    if(a->id>=123&&a->id<=125)score+=55+v->str/5;
    else if(a->id==134||a->id==140||a->id==142||a->id==143)score+=34+hurt/2;
    else score+=12;
   }
  }
 }
 return score;
}
// All scores share one scale: about 45 for a plain hit, more for a kill, a
// wounded target, extra targets, or an ally that needs help now.
static int hitScore(Unit*a,Unit*d,int damage){
 int score=45+min(40,40*min(damage,d->hp)/max(1,d->maxHP));
 if(d->hp*3<d->maxHP)score+=20;
 if(damage>=d->hp&&!(d->flags&0x40))score+=hero(d)?90:55;
 return score;
}
static int swing(Unit*a,Unit*d){return max(1,80+a->str-d->def/2);}
// Keep a reserve: a spell that empties the pool is worth less.
static int thrift(Unit*a,int cost){return min(25,25*cost/max(1,a->mp));}
static int artScore(Unit*a,Art*k,Unit*focus){
 int score=0,top=ultimate(k);
 if(k->kind<2){
  int damage=artBase(a,focus,k,swing(a,focus)),spread=pct(damage,75),n=0;
  score=hitScore(a,focus,damage);
  if(k->shape)each(v)if(v!=focus&&live(v)&&v->side!=a->side&&artBlast(a,focus,k,v)){
   n++;score+=20+(spread>=v->hp?hero(v)?60:35:0);
  }
  if((k->ops&3)&&!(focus->status&17))score+=k->chance/8;
  if((k->weak|k->vuln|k->blind)&&!st(focus)->weak)score+=8;
  if(blesses(k))score+=k->mend?min(40,(a->maxHP-a->hp)*60/max(1,a->maxHP)):6;
  // Hold a full gauge for a commander, a crowd, a finishing blow or a crisis.
  if(top&&!n&&!hero(focus)&&damage<focus->hp&&a->hp*3>a->maxHP)return 0;
  if(top&&focus->hp*5<focus->maxHP&&!n)score-=60;
 }else each(v)if(artArea(a,k,focus,v)){
  State*s=st(v);
  int hurt=(v->maxHP-v->hp)*100/max(1,v->maxHP);
  if(k->kind==3){
   if(!s->weak&&(k->weak|k->vuln|k->blind))score+=22+(k->weak+k->vuln+k->blind)/3+(hero(v)?12:0);
   if((k->ops&3)&&!(v->status&17))score+=k->chance/3;
   if((k->ops&DISPEL)&&s->buff)score+=20;
  }else{
   if(k->mend)score+=min(k->mend,hurt)*(hurt>55?5:2);
   if(k->mana&&2*v->mp<v->maxMP)score+=k->mana;
   if((k->ops&CLEANSE)&&((v->status&16)||s->stun))score+=70;
   if(!s->buff&&(k->atk|k->def|k->ward))score+=10+(k->atk+k->def+k->ward/2)/3;
  }
 }
 if(top)return score+(score>70?25:0);
 return score-thrift(a,artPrice(a,k));
}
void aiAction(Unit*a,Unit*d,int kind){
 void(*native)(Unit*,Unit*)=(void(*)(Unit*,Unit*))(kind==0?0x80036398:kind==1?0x80038954:0x80038258);
 if(!menuUser(a)||!ok(d)||!live(d)){native(a,d);return;}
 Skill*off=get(a,1),*help=get(a,2);
 int enemy=a->side!=d->side;
 int attack=off&&enemy&&price(a,off)<=a->mp;
 if(attack&&kind&&dist(a,d)>(off->magic?3:1))attack=0;
 int best=attack?45:15;
 if(attack){
  if(d->hp*3<d->maxHP)best+=60;
  int limit=limitFor(a,off);
  each(v)if(limit&&live(v)&&v!=d&&v->side!=a->side&&inBlast(a,d,off,v)){best+=20;--limit;}
 }
 Unit*focus=0;
 if(help&&a->mp>=price(a,help)){
  each(v)if(eligible(a,v)){
   int score=supportScore(a,v);
   if(score>best){best=score;focus=v;}
  }
 }
 // The game's own action is the floor. A friendly native spell was chosen
 // for a reason, so an art needs a clearly better case to replace it.
 int floor=enemy?hitScore(a,d,swing(a,d)):70;
 if(best<floor)best=floor;
 Art*pick=0;Unit*goal=0;
 for(int top=0;top<2;top++){
  Art*k=artFor(a,top);
  if(!k||!artReady(a,k))continue;
  each(v)if(artEligible(a,k,v)){
   int score=artScore(a,k,v);
   // Prefer the target the game already faces when scores tie.
   if(v==d)score+=4;
   if(score>best){best=score;pick=k;goal=v;}
  }
 }
 if(pick){
  if(pick->kind>=2){if(castArt(a,pick,goal))return;}
  else{
   menu->armed=a;menu->target=goal;menu->art=pick;
   if(kind)impact(goal,swing(a,goal),a,pick->kind==1);
   else native(a,goal);
   menu->armed=menu->target=0;menu->art=0;
   return;
  }
 }
 if(focus&&support(a,help,focus))return;
 if(!attack){native(a,d);return;}
 menu->armed=a;menu->target=d;menu->art=0;
 // Spell and special actions already have a separate MP deduction in
 // their original functions. Resolve the replacement exactly once.
 if(kind)impact(d,swing(a,d),a,off->magic);
 else native(a,d);
 menu->armed=menu->target=0;
}
