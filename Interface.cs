using UnityEngine;
using static UnityEngine.Mathf;
public partial class Starwake {
 Texture2D logo;
 Color ink=Hex("211942"),ice=Hex("A1FAFF"),panel=new Color(.077f,.046f,.19f,.88f);
 void Box(Rect r,Color c,float radius=14){GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);}
 void Text(Rect r,string t,int size,Color c,bool left=false){
  var style=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=FontStyle.Bold,alignment=left?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter};
  style.normal.textColor=c;GUI.Label(r,t,style);
 }
 bool Btn(float a,float b,float w,string t,bool prime=false,float h=52){
  var r=new Rect(a,b,w,h);bool hover=r.Contains(Event.current.mousePosition);
  Box(r,hover?Color.white:prime?ice:panel,h*.45f);
  Text(r,t,20,prime||hover?ink:Color.white);
  if(!GUI.Button(r,"",GUIStyle.none))return false;
  Bell(784);return true;
 }
 void Sound(){
  if(Btn(892,32,164,music.mute?"Music off":"Music on",false,44)){music.mute=!music.mute;PlayerPrefs.SetInt("music",music.mute?1:0);}
  if(Btn(1066,32,154,fx.mute?"Effects off":"Effects on",false,44)){fx.mute=!fx.mute;PlayerPrefs.SetInt("fx",fx.mute?1:0);}
 }
 void OnGUI(){
  float scale=Min(Screen.width/1280f,Screen.height/720f);
  GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2),Quaternion.identity,Vector3.one*scale);
  Color white=Color.white;
  if(mode==Mode.Style){Wardrobe();return;}
  if(mode==Mode.Home){
   Sound();
   Text(new Rect(93,156,600,40),"O R B I T A L    /    R U N N E R",17,ice,true);
   GUI.DrawTexture(new Rect(90,207,602,97),logo,ScaleMode.ScaleToFit);
   Text(new Rect(94,312,670,40),names[World]+"     /     Level "+level+" of 120",23,white,true);
   Text(new Rect(95,380,104,48),"SPEED",18,white,true);
   if(Btn(202,380,170,"Fast   3.1x",!hard,48))SetSpeed(false);
   if(Btn(384,380,170,"Hard   3.5x",hard,48))SetSpeed(true);
   if(Btn(94,458,266,unlocked==1?"Start journey":unlocked==121?"Replay finale":"Continue",true,64))Run(level);
   if(Btn(376,458,178,"Levels",false,64)){page=World;mode=Mode.Map;}
   if(Btn(735,547,226,"Customize Nova",false,48)){mode=Mode.Style;facing=193;spinning=true;}
   if(Btn(94,609,116,"Quit",false,44))Application.Quit();
   Text(new Rect(240,609,800,44),"A / D   Run around the tunnel        Space   Jump        Esc   Pause",18,white,true);
   return;
  }
  if(mode==Mode.Map){
   Box(new Rect(-900,-900,3200,2600),panel);
   Text(new Rect(0,65,1280,74),names[page],48,white);
   Text(new Rect(0,141,1280,40),"WORLD  "+(page+1)+"   /   12",18,ice);
   for(int i=0;i<10;i++){
    int n=page*10+i+1;float a=305+i%5*136,b=257+i/5*86;
    if(n<=unlocked){if(Btn(a,b,122,n.ToString(),n==unlocked,68))Run(n);}
    else{var r=new Rect(a,b,122,68);Box(r,Hex("342951"));Text(r,n.ToString(),21,Hex("9888B3"));}
   }
   if(page>0&&Btn(305,575,174,"Previous"))page--;
   if(Btn(547,575,186,"Main menu",true))Home();
   if(page<11&&Btn(801,575,174,"Next"))page++;
   return;
  }
  if(mode==Mode.Warp){
   float alpha=SmoothStep(0,1,Clamp01((.5f-Abs(warp-.5f))*2.35f));
   int dest=level%10==0?World+1:World;
   var old=GUI.color;
   GUI.color=new Color(1,1,1,alpha);
   GUI.DrawTexture(new Rect((1280-Screen.width/scale)/2,(720-Screen.height/scale)/2,Screen.width/scale,Screen.height/scale),level%10==0?nextSky:cosmos.mainTexture);
   Text(new Rect(0,263,1280,55),"WORLD  "+(dest+1)+"   /   12",22,ice);
   Text(new Rect(0,312,1280,96),names[dest],60,white);
   GUI.color=old;return;
  }
  if(mode==Mode.Play){
   Box(new Rect(48,35,218,54),panel);Text(new Rect(48,35,218,54),"Level "+level+" / 120    "+(hard?"Hard":"Fast"),18,white);
   Text(new Rect(48,90,218,36),names[World]+"   "+(route.speed*Pace(hard)).ToString("0.0")+" m/s",16,white);
   Box(new Rect(388,55,504,12),panel,6);Box(new Rect(388,55,Max(12,504*z/route.end),12),ice,6);
   if(Btn(1090,35,138,"Pause"))mode=Mode.Pause;
   if(level==1&&z<route.road[0].to)Text(new Rect(280,635,720,50),"Space to jump   •   Hold A or D to reach the ceiling",22,white);
   return;
  }
  if(mode==Mode.Lost||mode==Mode.Win){
   Box(new Rect(435,162,410,84),panel);Text(new Rect(435,162,410,84),mode==Mode.Lost?"Try again":"Level "+level+" complete",32,ice);return;
  }
  Box(new Rect(-900,-900,3200,2600),panel);Sound();
  bool done=mode==Mode.Done;
  Text(new Rect(0,145,1280,92),done?"All 120 levels complete":"Paused",53,white);
  if(Btn(491,274,298,done?"Play again":"Resume",true)){if(done)Run(1);else mode=Mode.Play;}
  if(Btn(491,344,298,"Restart level"))Run(level);
  if(Btn(491,414,298,"Main menu"))Home();
  Text(new Rect(0,530,1280,50),"A / D or arrows   Steer       Space   Jump       R   Restart",20,white);
 }
}
