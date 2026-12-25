static Unit* cycle(Unit*u,Unit*from,int delta){
 int i=ok(from)?(int)(from-units):0;
 for(int j=0;j<42;j++){
  i+=delta;
  if(i<0)i=41;if(i>=42)i=0;
  if(menu->art?artEligible(u,menu->art,units+i):eligible(u,units+i))return units+i;
 }
 return 0;
}
// Compact local hex projection. Coordinates use the native odd column offset.
static void mark(Unit*d,Unit*v,const char*glyph,int color){
 int dx=v->x-d->x,dy=2*(v->y-d->y)+(v->x&1)-(d->x&1);
 if(absval(dx)<=4&&absval(dy)<=8)text(glyph,63+dx*12,76+dy*6,83,color);
}
static void preview(Unit*a,Unit*d,int help){
 Art*art=menu->art;
 Skill*k=art?0:get(a,help?2:1);
 if((!k&&!art)||!ok(d))return;
 const int bright=0x2335,dim=0x22f5;
 int hit=0,limit=art?42:limitFor(a,k);
 const int reachOut=art?(art->shape?art->radius:0):radius(a);
 panel(6,13,help?308:126,help?149:131,82);
 for(int x=-4;x<=4;x++)for(int y=-4;y<=4;y++){
  Unit cell;
  cell.x=d->x+x;cell.y=d->y+y;
  if(cell.x<0||cell.y<0||cell.x>=32||cell.y>=32)continue;
  if(help?dist(d,&cell)<=reachOut:art?artBlast(a,d,art,&cell):inBlast(a,d,k,&cell))mark(d,&cell,".",dim);
 }
 each(v)if(live(v)){
  int affected=help?art?artArea(a,art,d,v):inSupport(a,d,v):v==d;
  if(!help&&limit>0&&v!=d&&v->side!=a->side&&(art?artBlast(a,d,art,v):inBlast(a,d,k,v))){limit--;affected=1;}
  if(affected)hit++;
  if(v!=d&&dist(d,v)<=4)mark(d,v,affected?"X":v==a?"A":"o",affected?bright:dim);
 }
 mark(d,d,"+",bright);
 text("Hits",19,126,83,bright);digits(hit,76,126,bright);
 if(help){
  text(art?ultimate(art)?"ULTIMATE":"UNIQUE":"SUPPORT",142,23,83,bright);
  const char*name=*(const char**)(0x80099960+48*d->id);
  if(d->id<146&&(W)name>=0x80010000&&(W)name<0x800a6800)text(name,142,43,83,bright);
  text("HP",142,62,83,bright);digits(d->hp,176,62,bright);
  text("X",142,81,83,bright);digits(d->x,161,81,bright);
  text("Y",210,81,83,bright);digits(d->y,230,81,bright);
  text("Radius",142,100,83,bright);digits(reachOut,225,100,bright);
  text("Up / Down",142,119,83,bright);
  text("OK = End turn",142,138,83,bright);
 }
 finishPanel();
}
void previewAttack(void){
 ((void(*)(void))0x800cdb94)();
 Unit*a=current;
 if(!menuUser(a)||menu->pending!=a)return;
 int x=*(volatile B*)0x800e7c55,y=*(volatile B*)0x800e7c56;
 each(v)if(live(v)&&v->x==x&&v->y==y&&v->side!=a->side){preview(a,v,0);break;}
}
static void selectSupport(Unit*u){
 Art*art=menu->art;
 Skill*k=art?0:get(u,2);
 Unit*v=menu->focus;
 if((pad&64)||(!k&&!art)){menu->focus=0;menu->art=0;phase=7;sound(4);return;}
 if(!ok(v)||!(art?artEligible(u,art,v):eligible(u,v))){
  menu->focus=art?artNearest(u,art):nearest(u);if(!menu->focus)phase=7;return;
 }
 if(pad&0xf000)v=cycle(u,v,(pad&0x9000)?-1:1);
 else if(pad&32){
  if(!(art?castArt(u,art,v):support(u,k,v))){sound(4);phase=7;return;}
  menu->focus=0;menu->art=0;sound(1);phase=0;
  REG(0x800a6920)=5;
  ((void(*)(void))0x800c44e4)();
  return;
 }
 menu->focus=v;preview(u,v,1);
}
