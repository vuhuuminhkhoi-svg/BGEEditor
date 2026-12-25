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
void aiAction(Unit*a,Unit*d,int kind){
 void(*native)(Unit*,Unit*)=(void(*)(Unit*,Unit*))(kind==0?0x80036398:kind==1?0x80038954:0x80038258);
 if(!expanded(a)||!ok(d)||!live(d)){native(a,d);return;}
 Skill*off=get(a,1),*help=get(a,2);
 int attack=off&&a->side!=d->side&&price(a,off)<=a->mp;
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
 if(focus&&support(a,help,focus))return;
 if(!attack){native(a,d);return;}
 menu->armed=a;menu->target=d;
 // Spell and special actions already have a separate MP deduction in
 // their original functions. Resolve the replacement exactly once.
 if(kind)impact(d,max(1,80+a->str-d->def/2),a,off->magic);
 else native(a,d);
 menu->armed=menu->target=0;
}
