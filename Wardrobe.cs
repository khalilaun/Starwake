using UnityEngine;
using static UnityEngine.Mathf;
public partial class Starwake {
 readonly string[] shell={"FFF6FF","89DEFF","FFC07C","F690C2","99EDC2","514976"};
 readonly string[] trim={"8663D4","3661BB","C34558","9A3C9E","1F827E","25203D"};
 readonly string[] lining={"FF79AD","74F6F5","FFD458","FFDEED","C4FF65","B590FF"};
 readonly string[] lights={"80FFFF","FFABCB","FFF471","92FFAA","CF9AFF","FFFFFF"};
 readonly string[] styles={"Bunny","Fox","Bear","Antenna"};
 readonly string[] extras={"None","Halo","Wings","Orbit"};
 int suit,glow,style,extra;
 float facing=203;
 bool spinning=true;
 void LoadLook(){
  suit=Clamp(PlayerPrefs.GetInt("suit"),0,5);glow=Clamp(PlayerPrefs.GetInt("glow"),0,5);
  style=Clamp(PlayerPrefs.GetInt("ears"),0,3);extra=Clamp(PlayerPrefs.GetInt("extra"),0,3);
 }
 void SaveLook(){
  PlayerPrefs.SetInt("suit",suit);PlayerPrefs.SetInt("glow",glow);
  PlayerPrefs.SetInt("ears",style);PlayerPrefs.SetInt("extra",extra);PlayerPrefs.Save();
  mode=Mode.Home;
 }
 void Refit(){
  var pos=bunny.position;var rot=bunny.rotation;var size=bunny.localScale;
  bunny.gameObject.SetActive(false);Destroy(bunny.gameObject);
  MakeBunny();bunny.SetPositionAndRotation(pos,rot);bunny.localScale=size;
 }
 void Headpiece(Transform ear,int side){
  string main=shell[suit],inner=lining[suit];
  if(style==0){
   Part(ear,main,0,.39f,0,.279f,1,.26f);
   Part(ear,inner,0,.425f,.069f,.17f,.74f,.17f);
  }else if(style==1){
   ear.localPosition=new Vector3(side*.36f,1.78f,0);
   Part(ear,main,0,.15f,0,.405f,.405f,.22f,true).Rotate(0,0,45);
   Part(ear,inner,0,.135f,.095f,.252f,.252f,.064f,true).Rotate(0,0,45);
  }else if(style==2){
   ear.localPosition=new Vector3(side*.41f,1.82f,0);
   Part(ear,main,0,.05f,0,.425f,.425f,.25f);
   Part(ear,inner,0,.05f,.086f,.27f,.27f,.14f);
  }else{
   Part(ear,trim[suit],0,.35f,0,.062f,.69f,.062f,true);
   Part(ear,lights[glow],0,.68f,0,.21f,.21f,.21f,false,true);
   Part(ear,main,0,.18f,0,.15f,.19f,.15f);
  }
 }
 void Accessory(){
  if(extra==0)return;
  if(extra==2){
   for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++){
    var wing=Group("Prism",body);
    wing.localPosition=new Vector3(s*(.58f-.047f*j),.94f-.135f*j,-.39f);
    wing.localRotation=Quaternion.Euler(0,0,-s*(49+18*j));
    Part(wing,trim[suit],0,0,0,.18f,1.04f-.16f*j,.13f);
    Part(wing,lights[glow],0,.05f,-.05f,.125f,.91f-.16f*j,.087f,false,true);
    Part(wing,shell[suit],0,.05f,.047f,.13f,.92f-.16f*j,.085f);
   }
   return;
  }
  var ring=Group("Satellite",body);
  ring.localPosition=Vector3.up*(extra==1?(style==0?2.87f:style==3?2.7f:2.42f):1.44f);
  ring.localRotation=Quaternion.Euler(extra==1?10:14,0,extra==1?-7:23);
  float radius=extra==1?.48f:.89f;
  for(int i=0;i<40;i++){
   float a=i*PI/20;
   Part(ring,lights[glow],Cos(a)*radius,0,Sin(a)*radius,.044f,.046f,radius*.168f,true,true).Rotate(0,-a*Rad2Deg,0);
  }
  if(extra==3)Part(ring,lining[suit],radius,0,0,.24f,.24f,.24f);
 }
 void Wardrobe(){
  Box(new Rect(65,57,589,608),panel,32);
  Text(new Rect(107,85,510,62),"Customize Nova",38,Color.white,true);
  int old=suit*1000+glow*100+style*10+extra;
  for(int row=0;row<2;row++){
   float top=165+row*93;
   Text(new Rect(109,top,120,30),row==0?"SUIT":"GLOW",16,ice,true);
   for(int i=0;i<6;i++){
    float a=110+86*i;
    Rect r=new Rect(a,top+34,64,41);
    if(i==(row==0?suit:glow))Box(new Rect(a-4,top+30,72,49),Color.white,19);
    Box(r,ink,15);Box(new Rect(a+3,top+37,58,35),Hex(row==0?shell[i]:lights[i]),12);
    if(GUI.Button(r,"",GUIStyle.none)){if(row==0)suit=i;else glow=i;Bell(659);}
   }
  }
  for(int row=0;row<2;row++){
   float top=355+row*92;
   Text(new Rect(109,top,380,28),row==0?"HELMET":"ACCESSORY",16,ice,true);
   for(int i=0;i<4;i++){
    if(Btn(109+i*128,top+33,116,row==0?styles[i]:extras[i],i==(row==0?style:extra),44)){
     if(row==0)style=i;else extra=i;
    }
   }
  }
  if(Btn(108,567,153,"Shuffle")){suit=Random.Range(0,6);glow=Random.Range(0,6);style=Random.Range(0,4);extra=Random.Range(0,4);}
  if(Btn(273,567,130,"Reset"))suit=glow=style=extra=0;
  if(Btn(414,567,197,"Save look",true))SaveLook();
  if(Btn(773,609,158,spinning?"Stop spin":"Spin",false,46))spinning=!spinning;
  if(Btn(946,609,146,"Turn",false,46)){spinning=false;facing+=90;}
  if(old!=suit*1000+glow*100+style*10+extra)Refit();
 }
}
