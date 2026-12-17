using System.Collections.Generic;
using UnityEngine;
public class Route {
 public struct Strip {
  public float from,to;
  public int mask;
  public Strip(float start,float end,int lanes){from=start;to=end;mask=lanes;}
 }
 public List<Strip> road=new List<Strip>();
 public float speed,end;
 public const float Half=3.9f, Width=7.8f;
 // Keep the turn count so the camera continues smoothly past 360 degrees.
 public static int Turn(float x)=>Mathf.FloorToInt((x+Half)/Width);
 public static int Face(float x)=>(Turn(x)%4+4)%4;
 public static float Local(float x)=>x-Turn(x)*Width;
 public static Vector3 Surface(float u,float z){
  var basis=Quaternion.AngleAxis(90*Face(u),Vector3.forward);
  return new Vector3(0,Half,z)+basis*new Vector3(Local(u),-Half,0);
 }
 readonly List<int[]> faces=new List<int[]>();
 public int Mask(int index,int face)=>index<0||index>=faces.Count?7:faces[index][face];
 // Each silhouette leaves at least one continuous path across the opening.
 static readonly int[][] cuts={
  new[]{5,5,5},new[]{6,4,6},new[]{3,1,3},new[]{6,2,3},
  new[]{3,2,6},new[]{5,1,1},new[]{4,4,5},new[]{6,6,6},
  new[]{3,3,3},new[]{5,4,6},new[]{3,1,5},new[]{2,2,2}
 };
 public Route(int level){

  var random=new System.Random(8317*level);
  float d=(level-1)/119f;
  speed=7.8f+5.6f*d;

  void Add(float length,int floor,int left,int top,int right){
   road.Add(new Strip(end,end+length,floor));
   faces.Add(new[]{floor,right,top,left});end+=length;
  }
  void Solid(float length)=>Add(length,7,7,7,7);
  Solid(speed*(3.4f+.12f*(level%5)-.3f*d));
  int[] openings={0,7,8,3,1,2,4,9,10,5,6,11};
  int previous=-1;
  for(int j=0;j<6+level/14;j++){
   bool gap=j==2+(level-1)%3 || (j>3 && (j%4==2 || random.Next(5)==0));
   if(gap){
    Add(speed*(.31f+d*.24f+.055f*(float)random.NextDouble()),0,0,0,0);
    Solid(speed*1.12f);
   }else{
    int pool=level<4?5:level<9?9:cuts.Length;
    int first=j==0?openings[(level-1+5*((level-1)/12))%12]:random.Next(pool);
    if(first==previous)first=(first+1)%pool;
    previous=first;
    int top=j==0?openings[(level*5+2+7*((level-1)/12))%12]:random.Next(pool);
    if(top==first)top=(top+1)%cuts.Length;
    int left=random.Next(pool),right=random.Next(pool);
    float length=speed*(.78f+.34f*d+.52f*(float)random.NextDouble());
    float start=.18f+.19f*(float)random.NextDouble();
    float finish=.18f+.17f*(float)random.NextDouble();
    for(int k=0;k<3;k++){
     float fraction=k==0?start:k==1?1-start-finish:finish;
     Add(length*fraction,cuts[first][k],cuts[left][k],cuts[top][k],cuts[right][k]);
    }
   }
   Solid(speed*(1.62f-d*.30f+.35f*(float)random.NextDouble()));
  }
  Solid(10);
 }
 public bool Floor(float x,float z){
  int i=0;
  while(i<road.Count&&z>=road[i].to)i++;
  int column=Mathf.Clamp(Mathf.RoundToInt(Local(x)/2.6f)+1,0,2);
  return (Mask(i,Face(x))&(1<<column))!=0;
 }
}
