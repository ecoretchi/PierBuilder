using System;
using System.Collections.Generic;
using UnityEngine;
namespace PierBuilder
{
    internal static class Furnish
    {
        // Reserve the selected opening for access.
        internal static void Layout(List<Vector2> border,Style s,
            Action<Vector2,Vector2,float,float,float,float> box, Action<bool> placed=null, Func<int,Vector2,Vector2,bool> native=null,
            Action<Vector2,Vector2,float,float,float,float> railBox=null,List<Vector2>[] shared=null,
            Action<Vector2,Vector2,float,float> railDiag=null,List<List<Vector2>> keep=null,List<Vector2>[] railCuts=null)
        {
            s.Ensure(border.Count);
            if(!s.rail && s.seating==0)return;
            railBox=railBox??box;
            float signed=0;
            for(int i=1;i<border.Count-1;i++){
                var a=border[i]-border[0];var b=border[i+1]-border[0];
                signed+=a.x*b.y-b.x*a.y;
            }
            var models=new List<int>(4);
            foreach(int bit in new[]{1,4,8,2})if((s.seating&bit)!=0)models.Add(bit);
            var seats=new List<Vector2>();
            var stretches=models.Count==0?null:Seating.Stretches(border,s,shared);
            var random=s.randomSeats?new System.Random(s.furnitureSeed):null;
            for(int i=0;i<border.Count;i++){
                var a=border[i];var b=border[(i+1)%border.Count];
                var u=(b-a).normalized;float length=(b-a).magnitude;
                var v=new Vector2(-u.y,u.x)*Math.Sign(signed);
                void Rail(float start,float end){
                    if(!s.rail||end-start<.25f)return;
                    float step=s.railStep>0?s.railStep:2f;
                    float posts=s.railBaluster?(s.railPostStep>0?s.railPostStep:2.2f):step;
                    int n=(int)Math.Ceiling((end-start)/Math.Max(.4f,Math.Min(3f,posts)));
                    for(int j=0;j<=n;j++)
                        railBox(a+u*(start+(end-start)*j/n)+v*.065f,u,.106f,.106f,0,s.railHeight);
                    var center=a+u*((start+end)*.5f)+v*.065f;
                    railBox(center,u,end-start,.125f,s.railHeight,.085f);
                    if(s.railBaluster){
                        float span=end-start;
                        int slats=Math.Max(1,(int)Math.Floor(span/Math.Max(.20f,step)));
                        for(int j=1;j<slats;j++)
                            railBox(a+u*(start+span*j/slats)+v*.065f,u,.055f,.055f,.04f,s.railHeight-.08f);
                    }
                    if(s.railBar)railBox(center,u,end-start,.065f,s.railMid,.07f);
                    if((s.railV||s.railCross)&&railDiag!=null){
                        float mid=s.railMid+.07f,top=s.railHeight,span=end-start;
                        var o=v*.065f;
                        for(int j=0;j<n;j++){
                            float x0=start+span*j/n,x1=start+span*(j+1)/n;
                            var p0=a+u*x0+o;var p1=a+u*x1+o;
                            if(s.railCross){
                                railDiag(p0,p1,mid,top);
                                railDiag(p0,p1,top,mid);
                            }
                            if(s.railV){
                                var pm=a+u*((x0+x1)*.5f)+o;
                                railDiag(p0,pm,top,mid);
                                railDiag(pm,p1,mid,top);
                            }
                        }
                    }
                }
                var gaps=s.OnEdge(i);
                var cuts=shared!=null&&i<shared.Length?shared[i]:null;
                bool entrance=gaps.Count>0;
                bool passage=cuts!=null&&cuts.Count>0;
                foreach(var span in RailPath.Intervals(s,i,length,railCuts!=null&&i<railCuts.Length?railCuts[i]:cuts))
                    Rail(Math.Max(span.x,.08f),Math.Min(span.y,length-.08f));
                if(models.Count==0 || entrance || passage)continue;

                int count=Math.Max(1,(int)(length/s.seatSpacing));
                for(int k=0;k<count;k++){
                    // Roll once per spacing interval, including single-type layouts.
                    if(random!=null&&s.skipChance>0&&(s.skipChance>=100||random.Next(100)<s.skipChance))continue;
                    int model=models[random?.Next(models.Count)??(seats.Count%models.Count)];
                    bool bench=model!=2;
                    float width=bench?1.75f:.46f;
                    if(length<width+1.4f){
                        if((s.seating&2)==0||length<1.86f)continue;
                        bench=false;width=.46f;
                    }
                    var center=a+u*((k+.5f)*length/count)+v*.87f;
                    bool fits=Seating.Fits(stretches,i,(k+.5f)*length/count-width*.5f,(k+.5f)*length/count+width*.5f);
                    foreach(int side in new[]{-1,0,1})
                        foreach(float d in new[]{-.35f,.35f,1.35f})
                            if(!Picking.Contains(border,center+u*(side*width*.5f)+v*d))fits=false;
                    if(fits&&keep!=null&&keep.Count>0){
                        var half=u*(width*.5f);
                        fits=!Passage.Meets(new[]{center-half-v*.35f,center+half-v*.35f,center+half+v*.35f,center-half+v*.35f},keep);
                    }
                    if(!fits||seats.Exists(q=>(q-center).sqrMagnitude<4))continue;
                    seats.Add(center);placed?.Invoke(bench);
                    if(bench&&native!=null&&native(model,center,v))continue;
                    for(int r=-1;r<=1;r++)box(center+v*(r*.16f),u,width,.146f,.43f,.075f);
                    foreach(int sign in new[]{-1,1}){
                        var support=center+u*(sign*(width/2-.10f));
                        box(support+v*.16f,u,.09f,.09f,0,.43f);
                        box(support-v*.16f,u,.09f,.09f,0,bench&&model!=4?.95f:.43f);
                    }
                    if(bench&&model==8)foreach(int side in new[]{-1,1})
                        box(center+u*(side*(width/2-.10f)),v,.51f,.07f,.68f,.06f);
                    if(bench&&model!=4)for(int r=0;r<2;r++)box(center-v*.215f,u,width,.065f,.64f+r*.17f,.145f);
                }
            }
        }
    }
}
