using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
public partial class Starwake:MonoBehaviour {
 Camera cam; Transform bunny,road,shade,body;
 Transform[] legs=new Transform[2],arms=new Transform[2],ears=new Transform[2];
 Dictionary<string,Material> mats=new Dictionary<string,Material>();
 Material cosmos;
 Texture2D nextSky;
 int World=>(level-1)/10;
 Texture2D Sky(int index)=>Resources.Load<Texture2D>(index==0?"sky":"sky"+index);
 string[] decks={"7556AC","A74772","217C81","AA533B","365DA3","6335AD","996128","217578","A63D55","375EA3","833E9F","96678F"};
 string[] hues={"82F5FF","FFAFDF","A5F9CC","FFCE83","ADB7FF","EBAAFF","FFF398","8EFFDE","FFAE90","86EDFF","FFACE6","FFF0C8"};
 string[] names={"Violet Dawn","Rose Orbit","Jade Sea","Amber Drift","Blue Hour","Eclipse","Solar Garden","Tidal Glass","Ember Moon","Twin Suns","Orchid Rift","Last Light"};
 Route route;
 static Color Hex(string s){ColorUtility.TryParseHtmlString("#"+s,out var c);return c;}
 Transform Part(Transform root,string color,float x,float y,float z,float w,float h,float d,bool box=false,bool lit=false){
  var o=GameObject.CreatePrimitive(box?PrimitiveType.Cube:PrimitiveType.Sphere);
  Destroy(o.GetComponent<Collider>());
  string key=color+lit;
  if(!mats.TryGetValue(key,out var m)){
   m=new Material(Resources.Load<Shader>("Velvet"));m.color=Hex(color);m.SetFloat("_Glow",lit?1:0);mats[key]=m;
  }
  o.GetComponent<Renderer>().sharedMaterial=m;
  var t=o.transform;t.SetParent(root,false);t.localPosition=new Vector3(x,y,z);t.localScale=new Vector3(w,h,d);return t;
 }
 Transform Group(string n,Transform p=null){var t=new GameObject(n).transform;t.SetParent(p,false);return t;}
 void MakeBunny(){
  bunny=Group("Nova");body=Group("Suit",bunny);
  string white=shell[suit],ink="272052",pink=lining[suit],mint=lights[glow];
  Part(body,white,0,.69f,0,.74f,.85f,.65f);
  Part(body,ink,0,.7f,-.31f,.56f,.56f,.25f);
  Part(body,trim[suit],0,.71f,-.39f,.46f,.43f,.17f);
  Part(body,mint,0,.73f,-.48f,.22f,.08f,.02f,true,true);
  Part(body,white,0,.43f,-.41f,.28f,.28f,.28f);
  Part(body,pink,0,1,0,.9f,.24f,.86f);
  Part(body,white,0,1.45f,0,1.23f,1.08f,1.08f);
  Part(body,trim[suit],0,1.43f,.206f,1.145f,.9f,.84f);
  Part(body,"201941",0,1.43f,.26f,1.12f,.84f,.81f);
  Part(body,"AC96FA",.29f,1.65f,.535f,.195f,.066f,.042f).Rotate(0,25,-24);
  for(int i=0;i<2;i++){
   int s=i*2-1;
   Part(body,mint,s*.196f,1.43f,.639f,.078f,.194f,.06f,false,true);
   Part(body,pink,s*.321f,1.3f,.569f,.111f,.045f,.041f);
   Part(body,trim[suit],s*.575f,1.42f,0,.22f,.5f,.5f);
   Part(body,mint,s*.66f,1.42f,0,.086f,.29f,.29f,false,true);
   var ear=ears[i]=Group("Ear",body);ear.localPosition=new Vector3(s*.216f,1.79f,0);
   Headpiece(ear,s);
   var arm=arms[i]=Group("Arm",body);arm.localPosition=new Vector3(.366f*s,.91f,0);
   Part(arm,white,0,-.2f,0,.265f,.547f,.29f);Part(arm,trim[suit],0,-.41f,0,.27f,.24f,.295f);
   var leg=legs[i]=Group("Boot",bunny);leg.localPosition=new Vector3(s*.183f,.46f,0);
   Part(leg,white,0,-.16f,0,.274f,.459f,.273f);Part(leg,trim[suit],0,-.335f,.075f,.31f,.253f,.468f);
   Part(leg,mint,0,-.39f,.075f,.309f,.14f,.466f,false,true);
  }
  Accessory();
  if(!shade)shade=Part(null,"33205B",0,.016f,0,1.3f,.025f,.84f);
 }
 void Track(){
  if(road){
   road.gameObject.SetActive(false);
   foreach(var mesh in batches)Destroy(mesh);
   batches.Clear();
   Destroy(road.gameObject);
  }
  road=Group("Orbit");route=new Route(level);
  string hue=hues[World];
  cosmos.mainTexture=Sky(World);
  nextSky=Sky(Min(11,World+1));
  string deck=decks[World],border=ColorUtility.ToHtmlStringRGB(Hex(deck)*.81f);
  for(int face=0;face<4;face++){
   var surface=Group(face==0?"Runway":face==2?"Ceiling":face==3?"Left wall":"Right wall",road);
   surface.localPosition=Route.Surface(face*Route.Width,0);
   surface.localRotation=Quaternion.AngleAxis(90*face,Vector3.forward);
   string fill=face==0?deck:face==2?ColorUtility.ToHtmlStringRGB(Hex(deck)*.63f):border;
   string line=ColorUtility.ToHtmlStringRGB(Color.Lerp(Hex(fill),Hex(hue),.31f));
   for(int j=0;j<route.road.Count;j++){
    var strip=route.road[j];
    float a=j==0?-12:strip.from,b=j==route.road.Count-1?strip.to+10:strip.to;
    int mask=route.Mask(j,face),next=route.Mask(j+1,face);
    for(int i=-1;i<=1;i++){
     int bit=1<<(i+1);
     if((mask&bit)==0)continue;
     float u=i*2.6f,mid=(a+b)*.5f,d=b-a;
     Part(surface,fill,u,-.21f,mid,2.6f,.42f,d,true);
     for(int k=-1;k<=1;k+=2){
      bool edge=Abs(i+k)>1||(mask&(1<<(i+k+1)))==0;
      Part(surface,edge?hue:line,u+k*1.265f,0,mid,edge?.07f:.022f,.025f,d,true,true);
     }
     if((next&bit)==0)Part(surface,"FFB89E",u,.018f,b-.15f,2.56f,.036f,.30f,true,true);
     for(float t=a+2;t<b-.5f;t+=4.2f)
      Part(surface,line,u,.005f,t,2.5f,.012f,.054f,true,true);
    }
   }
  }
  for(int j=0;j<56;j++){
   float a=j*PI/28;
   Part(road,hue,3.84f*Cos(a),3.9f+3.84f*Sin(a),route.end,.12f,.43f,.18f,true,true).Rotate(0,0,a*Rad2Deg);
  }
  var rand=new System.Random(level);
  for(int i=0;i<105;i++){
   float size=.07f+(float)rand.NextDouble()*.38f;
   Part(road,i%3==0?hue:"E1BCFF",(i%2==0?1:-1)*rand.Next(6,31),rand.Next(-13,10),rand.Next(4,(int)route.end+27),size,size*1.6f,size,true,true).Rotate(45,45,32);
  }
  BatchRoad();
 }
 readonly List<Mesh> batches=new List<Mesh>();
 void BatchRoad(){
  var groups=new Dictionary<Material,List<CombineInstance>>();
  foreach(var f in road.GetComponentsInChildren<MeshFilter>()){
   var mat=f.GetComponent<Renderer>().sharedMaterial;
   if(!groups.ContainsKey(mat))groups[mat]=new List<CombineInstance>();
   groups[mat].Add(new CombineInstance{mesh=f.sharedMesh,transform=f.transform.localToWorldMatrix});
  }
  foreach(Transform t in road){t.gameObject.SetActive(false);Destroy(t.gameObject);}
  foreach(var pair in groups){
   var mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
   mesh.CombineMeshes(pair.Value.ToArray());batches.Add(mesh);
   var obj=Group("Track mesh",road).gameObject;
   obj.AddComponent<MeshFilter>().sharedMesh=mesh;
   obj.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
  }
 }
 void Start(){
  Application.targetFrameRate=90;
  if(!TryGetComponent(out cam))cam=gameObject.AddComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Hex("160D36");cam.fieldOfView=55;cam.farClipPlane=155;cam.nearClipPlane=.09f;
  if(!GetComponent<AudioListener>())gameObject.AddComponent<AudioListener>();
  var backdrop=cam.transform.Find("Starfield");var sky=backdrop?backdrop.gameObject:GameObject.CreatePrimitive(PrimitiveType.Quad);sky.transform.SetParent(cam.transform,false);sky.transform.localPosition=Vector3.forward;
  var m=new Material(Resources.Load<Shader>("Cosmos"));cosmos=m;sky.GetComponent<Renderer>().sharedMaterial=m;
  logo=Resources.Load<Texture2D>("logo");
  music=gameObject.AddComponent<AudioSource>();music.clip=Resources.Load<AudioClip>("Drift");music.loop=true;music.volume=.65f;music.Play();
  fx=gameObject.AddComponent<AudioSource>();
  unlocked=Clamp(PlayerPrefs.GetInt("reach",1),1,121);
  music.mute=PlayerPrefs.GetInt("music")==1;fx.mute=PlayerPrefs.GetInt("fx")==1;
  hard=PlayerPrefs.GetInt("hard",0)==1;LoadLook();MakeBunny();Home();
 }
}
