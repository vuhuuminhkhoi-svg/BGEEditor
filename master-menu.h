// Phase 10 borrows the attack window. It never commits an action.
typedef struct { W previous; int row,confirm,result; } Manager;
#define mgr ((Manager*)0x80205990)
static const char* passiveName(int p){
 static const char*const hidden[]={"Twilight Soul","Blade Saint","Phantom","Life and Death","Sky Dominator","Arcane Genius","Spirit Guardian"};
 if(p>16&&p<=23)return hidden[p-17];
 if(p<1||p>16)return "Empty";
 return (const char*)(0x8020e500+32*settings[(p-1)*3].fx);
}
static void manager(Unit*u,int empty){
 B*r=profile(u);int xp=field(r,job(u)),white=0x2335,gray=0x22f5;
 if(phase!=10){
  mgr->previous=empty?~0u:phase;mgr->row=mgr->confirm=mgr->result=0;phase=10;
 }else if(pad&64){
  if(mgr->confirm)mgr->confirm=0;
  else{phase=mgr->previous;if(phase==~0u)cursor=~0u;return;}
 }else if(!mgr->confirm&&(pad&0x5000)){
  mgr->row=(mgr->row+(pad&0x1000?5:1))%6;mgr->result=0;
 }else if(mgr->row<2&&(pad&0xa000)&&u->level>=10+mgr->row*10){
  int c=60+mgr->row,p=field(r,c);
  do{p=(p+((pad&0x2000)?1:23))%24;}
  while(p&&(p==field(r,61-mgr->row)||u->id==111+p||!learned(r,p)));
  put(r,c,p);syncMove(u);mgr->result=0;
 }else if(mgr->row>=2&&(pad&32)){
  if(!mgr->confirm)mgr->confirm=1;
  else{
   int slot=(mgr->row-2)/2,save=mgr->row&1;
   mgr->confirm=0;lastError=card(slot,save);mgr->result=lastError?-1:1;
   if(!lastError){
    autoCard=slot+1;
    if(!save)each(v)if(live(v)&&knight(v))syncMove(v);
   }
  }
 }
 panel(10,22,300,194,82);
 text("MASTERY",20,30,83,white);digits(xp,115,30,white);
 text(xp==300?"Master":xp>=200?"Elite":xp>=120?"Expert":xp>=50?"Apprentice":"Novice",172,30,83,white);
 for(int i=0;i<6;i++){
  int y=54+i*21;
  if(mgr->row==i)text(">",20,y,83,white);
  if(i<2){
   int p=field(r,60+i);
   text(i?"L20":"L10",37,y,83,white);
   text(passiveName(p),84,y,83,(p&&!has(u,p))||u->level<10+i*10?gray:white);
  }else text(i==2?"Load A":i==3?"Save A":i==4?"Load B":"Save B",38,y,83,white);
 }
 text(autoCard==1?"Auto A":autoCard==2?"Auto B":"Manual",180,108,83,gray);
 text(mgr->confirm?"Confirm and auto save?":lastError?"Card error":mgr->result?"OK":mgr->row<2?"Left / Right":"Select twice",24,186,83,white);
 finishPanel();
}
