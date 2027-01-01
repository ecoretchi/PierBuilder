using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // The marina of one contour inside the saved pier. Plain values only: a model that is gone keeps its measures here.
    [Serializable] internal sealed class SavedBoat
    {
        public string key,name;
        // Lower corner, then upper corner.
        public float[] box;
        public float lift;
        public bool floating;
    }
    [Serializable] internal sealed class SavedMarina
    {
        public bool on,started,alongside,random;
        public int sides,seed;
        public float interval,fill;
        // Null in older saves; zero is a real setting.
        public int? swaySpeed,swayAmount;
        public SavedBoat[] types;
        // x and y of every closed place in turn. Null in saves made before there were any.
        public float[] bars;

        // Null for a contour whose marina was never touched, as in every older save.
        internal static SavedMarina Of(MarinaSettings s){
            if(s==null||!s.started&&!s.on)return null;
            var spots=new List<float>();
            foreach(var q in s.bars){spots.Add(q.x);spots.Add(q.y);}
            return new SavedMarina{bars=spots.Count>0?spots.ToArray():null,on=s.on,started=s.started,alongside=s.alongside,random=s.random,sides=(int)s.sides,seed=s.seed,interval=s.interval,fill=s.fill,swaySpeed=s.swaySpeed,swayAmount=s.swayAmount,
                types=s.types.ConvertAll(m=>new SavedBoat{key=m.key,name=m.name,lift=m.lift,floating=m.floating,
                    box=new[]{m.min.x,m.min.y,m.min.z,m.max.x,m.max.y,m.max.z}}).ToArray()};
        }
        internal MarinaSettings Read(){
            var s=new MarinaSettings{on=on,started=started,alongside=alongside,random=random,seed=seed,
                sides=sides>=1&&sides<=3?(MoorSide)sides:MoorSide.Both,
                interval=Within(interval,MarinaPanel.MaxInterval,3),fill=Within(fill,1,.75f),
                swaySpeed=Mathf.Clamp(swaySpeed??MarinaSettings.DefaultSwaySpeed,0,100),swayAmount=Mathf.Clamp(swayAmount??MarinaSettings.DefaultSwayAmount,0,100)};
            if(types!=null)foreach(var t in types){
                if(t?.box==null||t.box.Length!=6)continue;
                var model=BoatCatalog.Restore(new BoatSource{id=t.key,name=t.name,lift=t.lift,floating=t.floating,
                    min=new Vector3(t.box[0],t.box[1],t.box[2]),max=new Vector3(t.box[3],t.box[4],t.box[5])});
                if(model!=null&&!s.types.Exists(o=>o.key==model.key))s.types.Add(model);
            }
            for(int i=0;bars!=null&&i+1<bars.Length;i+=2)
                if(!float.IsNaN(bars[i]+bars[i+1])&&!float.IsInfinity(bars[i]+bars[i+1]))s.bars.Add(new Vector2(bars[i],bars[i+1]));
            return s;
        }
        static float Within(float v,float most,float otherwise)=>float.IsNaN(v)||float.IsInfinity(v)?otherwise:Mathf.Clamp(v,0,most);
    }
}
