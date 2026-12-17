using UnityEngine;
using static UnityEngine.Mathf;
public partial class Starwake {
 enum Mode { Home,Map,Style,Play,Pause,Lost,Win,Warp,Done }
 Mode mode;
 bool hard;
 public static float Pace(bool hard)=>hard?3.5f:3.1f;
 public static float Agility(bool hard)=>hard?2.02f:1.87f;
 void SetSpeed(bool value){
  hard=value;
  PlayerPrefs.SetInt("hard",hard?1:0);
  PlayerPrefs.Save();
 }
 int level,unlocked,page;
 float steer,warp,roll;
 // Each corner blends through half of its 90-degree turn on each face.
 static float Angle(float u,float radius){
  float local=Route.Local(u);
  float blend=SmoothStep(0,1,InverseLerp(Route.Half-radius,Route.Half+radius,Abs(local)));
  return 90*(Route.Turn(u)+Sign(local)*blend);
 }
 public static float Lateral(bool hard)=>hard?18f:16f;
 void Steer(float input,float dt){
  steer=MoveTowards(steer,input,dt*(input==0?30:19));
  x+=steer*Lateral(hard)*dt;
 }
 float x,y,z,v,buffer,grace,clock,wait;
 bool air;
 AudioSource fx,music;
 void Bell(float freq){
  if(fx.mute)return;
  var clip=AudioClip.Create("Glass",24000,1,32000,false);
  var data=new float[24000];for(int i=0;i<data.Length;i++){float t=i/32000f;data[i]=.14f*Sin(t*freq*PI*2)*Exp(-6*t)*Min(1,t*55);}
  clip.SetData(data,0);fx.PlayOneShot(clip);Destroy(clip,1);
 }
 void Home(){level=Min(120,unlocked);mode=Mode.Home;Track();road.gameObject.SetActive(false);shade.gameObject.SetActive(false);}
 void Run(int n){
  if(n!=level){level=n;Track();}
  road.gameObject.SetActive(true);mode=Mode.Play;x=y=z=v=buffer=0;steer=roll=0;air=false;grace=.1f;
 }
 void OnApplicationFocus(bool focused){if(!focused&&mode==Mode.Play)mode=Mode.Pause;}
 bool Key(KeyCode a)=>Input.GetKeyDown(a);
 void Update(){
  float dt=Min(.05f,Time.deltaTime);
  if(mode!=Mode.Pause)clock+=dt;
  if(Key(KeyCode.Escape)||Key(KeyCode.P)){
   if(mode==Mode.Style)SaveLook();else if(mode==Mode.Pause)mode=Mode.Play;else if(mode==Mode.Play)mode=Mode.Pause;else if(mode==Mode.Map||mode==Mode.Done)Home();
  }
  if(mode==Mode.Home&&(Key(KeyCode.Return)||Key(KeyCode.Space)))Run(level);
  else if(mode==Mode.Play){
   if(Key(KeyCode.R)){Run(level);return;}
   bool left=Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow);
   bool right=Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow);
   Steer((right?1:0)-(left?1:0),dt);
   if(Key(KeyCode.Space)||Key(KeyCode.UpArrow)||Key(KeyCode.W))buffer=.135f;

   z+=dt*route.speed*Pace(hard);
   bool floor=route.Floor(x,z);
   if(!air&&floor)grace=.115f;
   if(buffer>0&&grace>0){air=true;v=10.8f;y=0;grace=buffer=0;Bell(523);}
   buffer-=dt;grace-=dt;
   if(!floor)air=true;
   if(air){
    float step=dt*Agility(hard);float prev=y;y+=v*step-12*step*step;v-=24*step;
    if(floor&&y<=0&&v<=0&&prev>=-.15f){y=v=0;air=false;}
   }
   if(y< -4){mode=Mode.Lost;wait=.82f;Bell(196);}
   else if(z>=route.end){
    unlocked=Max(unlocked,level+1);PlayerPrefs.SetInt("reach",unlocked);PlayerPrefs.Save();
    mode=level==120?Mode.Done:level%10==0?Mode.Warp:Mode.Win;warp=0;wait=.85f;Bell(659);Bell(988);
   }
  }else if(mode==Mode.Warp){
   warp+=dt/2.4f;
   if(warp>=.5f && level%10==0){
    Run(level+1);mode=Mode.Warp;
   }
   if(warp>=1)mode=Mode.Play;
  }else if(mode==Mode.Win||mode==Mode.Lost){
   wait-=dt;if(wait<=0||Key(KeyCode.Space))Run(mode==Mode.Win?level+1:level);
  }
  bool dressing=mode==Mode.Style;
  bool menu=mode==Mode.Home||mode==Mode.Map||dressing;
  if(dressing&&spinning)facing+=dt*32;
  bunny.localScale=Vector3.one*(dressing?1.26f:1f);
  float swing=menu?.18f:air?.78f:Sin(clock*14*Agility(hard));
  float angle=Angle(x,1.4f);
  Quaternion gravity=Quaternion.AngleAxis(angle,Vector3.forward);
  Vector3 ground=Route.Surface(x,z);
  float corner=Max(0,1-Abs(Abs(Route.Local(x))-Route.Half)/1.4f);
  Vector3 point=ground+gravity*Vector3.up*(.45f*corner*corner);
  bunny.position=dressing?new Vector3(2.35f,-1.77f+.055f*Sin(clock*2),0):menu?new Vector3(1.63f,-1.51f+.1f*Sin(clock*2),0):point+gravity*Vector3.up*(y+.078f*Abs(swing));
  bunny.rotation=dressing?Quaternion.Euler(0,facing,0):menu?Quaternion.Euler(0,209+8*Sin(clock),-10):gravity*Quaternion.Euler(0,steer*19,-steer*9);
  for(int i=0;i<2;i++){
   int s=i*2-1;
   legs[i].localEulerAngles=new Vector3(s*swing*51,0,0);
   arms[i].localEulerAngles=new Vector3(-s*swing*48,0,s*(menu?55:air?76:16));
   ears[i].localEulerAngles=new Vector3(menu?0:-24+9*Abs(swing),0,-s*(13+4*Sin(clock*3)));
  }
  if(menu){cam.transform.position=new Vector3(0,0,-5.55f);cam.transform.rotation=Quaternion.identity;}
  else{
   shade.gameObject.SetActive(route.Floor(x,z)&&y>=0&&corner<.43f);
   shade.position=ground+gravity*Vector3.up*.025f;shade.rotation=gravity;
   if(mode!=Mode.Pause)roll=Lerp(roll,Angle(x,2.8f),1-Exp(-17*dt));
   var view=Quaternion.AngleAxis(roll,Vector3.forward);
   var pivot=new Vector3(0,Route.Half,z);
   float offset=Vector3.Dot(point-pivot,view*Vector3.right);
   cam.transform.position=pivot+view*new Vector3(offset*.58f,1.05f+Max(0,y)*.22f,-7.6f);
   cam.transform.rotation=view*Quaternion.Euler(16,0,0);
  }
 }
}
