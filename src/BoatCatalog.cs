using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // What a prefab found under a wanted name is worth. A name alone proves nothing.
    public enum BoatIssue { None, Placeholder, Unavailable, Archetype, Size }

    // One prefab as the game reports it. No game references here.
    public struct BoatSource
    {
        public string id,name;
        public int order;
        public BoatIssue issue;
        // Bounds in the axes of the prefab, metres.
        public Vector3 min,max;
        // The game keeps the origin of a floating prefab at the water level plus lift.
        public bool floating;
        public float lift;
    }

    public sealed class BoatModel
    {
        public readonly string key,name;
        public readonly int order;
        public readonly Vector3 min,max;
        public readonly bool floating;
        public readonly float lift;
        internal BoatModel(BoatSource s){key=s.id;name=s.name;order=s.order;min=s.min;max=s.max;floating=s.floating;lift=s.lift;}
        // The hull lies along its longer side. Which end is the bow, the data does not say.
        public bool AlongZ=>max.z-min.z>=max.x-min.x;
        public float Length=>AlongZ?max.z-min.z:max.x-min.x;
        public float Width=>AlongZ?max.x-min.x:max.z-min.z;
        // From the origin of the prefab to the middle of its outline, in local x and z.
        public Vector2 Middle=>new Vector2((min.x+max.x)*.5f,(min.z+max.z)*.5f);
        // Below and above the water level. Known only for a floating prefab:
        // any other one has no water level of its own.
        public bool TryDraft(out float draft){draft=floating?Mathf.Max(0,-(min.y+lift)):0;return floating;}
        public bool TryAir(out float air){air=floating?Mathf.Max(0,max.y+lift):0;return floating;}
    }

    // The boats that can be placed right now. Built anew from every scan, so
    // a package that is gone or back changes the list and nothing is remembered.
    public sealed class BoatCatalog
    {
        // These two ship with the game. Boats of any package are found by themselves, see Boatlike.
        public static readonly string[] Names={"PropBoat01","PropBoat02"};
        // Packages also float docks, buoys and houses. A boat is told from them only by its name.
        static readonly string[] Words={"boat","sail","yacht","ship","dinghy","canoe","kayak","catamaran","vessel","barge","ferry","trawler","tug"};
        static readonly string[] Others={"boathouse","boat house","houseboat","boatway","dock","buoy","trailer","walkway","spawner","lift","ramp","mesh"};
        static bool Has(string name,string[] words){foreach(var w in words)if(name.IndexOf(w,StringComparison.OrdinalIgnoreCase)>=0)return true;return false;}
        public static bool Boatlike(string name)=>!string.IsNullOrEmpty(name)&&Has(name,Words)&&!Has(name,Others);
        // The boats of the game first, then the others by name.
        public static int Compare(string nameA,string keyA,string nameB,string keyB){
            int a=Array.IndexOf(Names,nameA),b=Array.IndexOf(Names,nameB);
            int by=(a<0?Names.Length:a).CompareTo(b<0?Names.Length:b);
            if(by==0)by=string.CompareOrdinal(nameA,nameB);
            return by!=0?by:string.CompareOrdinal(keyA,keyB);
        }
        const float Least=.3f,Most=100;
        readonly List<BoatModel> models=new List<BoatModel>();
        readonly List<KeyValuePair<string,BoatIssue>> rejected=new List<KeyValuePair<string,BoatIssue>>();
        readonly List<string> missing=new List<string>();
        public IReadOnlyList<BoatModel> Models=>models;
        public IReadOnlyList<KeyValuePair<string,BoatIssue>> Rejected=>rejected;
        // Wanted names without any prefab.
        public IReadOnlyList<string> Missing=>missing;

        public static bool Wanted(string name,bool floating)=>name!=null&&(Array.IndexOf(Names,name)>=0||floating&&Boatlike(name));

        public static BoatCatalog Build(IEnumerable<BoatSource> sources){
            var result=new BoatCatalog();var all=new List<BoatSource>();
            if(sources!=null)foreach(var s in sources)if(Wanted(s.name,s.floating)&&!string.IsNullOrEmpty(s.id))all.Add(s);
            all.Sort((a,b)=>{
                int by=Compare(a.name,a.id,b.name,b.id);
                return by!=0?by:a.order.CompareTo(b.order);
            });
            var taken=new HashSet<string>(StringComparer.Ordinal);var seen=new HashSet<string>(StringComparer.Ordinal);
            foreach(var s in all){
                seen.Add(s.name);
                var issue=s.issue!=BoatIssue.None?s.issue:Sound(s)?BoatIssue.None:BoatIssue.Size;
                if(issue!=BoatIssue.None){result.rejected.Add(new KeyValuePair<string,BoatIssue>(s.id,issue));continue;}
                // The same prefab registered twice: the earlier usable one stays.
                if(taken.Add(s.id))result.models.Add(new BoatModel(s));
            }
            foreach(var name in Names)if(!seen.Contains(name))result.missing.Add(name);
            return result;
        }
        // A saved key means that very model or none: a namesake may be another boat.
        // The name decides only without a key, and only while it means a single model.
        public BoatModel Find(string key,string name=null){
            if(!string.IsNullOrEmpty(key)){foreach(var m in models)if(m.key==key)return m;return null;}
            BoatModel only=null;
            if(!string.IsNullOrEmpty(name))foreach(var m in models)if(m.name==name){if(only!=null)return null;only=m;}
            return only;
        }
        // Whether a model taken from an earlier list still has the same key and
        // measures. If not, take it anew by its key and lay the boats out again.
        public bool Holds(BoatModel old){
            var m=old==null?null:Find(old.key);
            return m!=null&&m.min.Equals(old.min)&&m.max.Equals(old.max)&&m.floating==old.floating&&m.lift.Equals(old.lift);
        }
        // The model of a saved boat by its saved measures, whether or not it can be
        // placed now. Null when the measures are broken.
        public static BoatModel Restore(BoatSource saved)=>!string.IsNullOrEmpty(saved.id)&&Sound(saved)?new BoatModel(saved):null;
        static bool Sound(BoatSource s)=>Side(s.min.x,s.max.x)&&Side(s.min.y,s.max.y)&&Side(s.min.z,s.max.z)&&Mathf.Abs(s.lift)<=Most;
        // A comparison with NaN is false, so broken numbers never pass.
        static bool Side(float from,float to)=>to-from>=Least&&to-from<=Most&&Mathf.Abs(from)<=Most&&Mathf.Abs(to)<=Most;
    }
}
