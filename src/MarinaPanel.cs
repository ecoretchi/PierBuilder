using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal enum BoatSize { Small, Medium, Large }

    // What the player sets for one pontoon. An empty pontoon keeps all of it, so
    // switching the boats off and on again brings the same marina back.
    internal sealed class MarinaSettings
    {
        internal bool on;
        // The first switching on picks the boats that suit a pontoon. Later ones pick nothing.
        internal bool started;
        internal MoorSide sides=MoorSide.Both;
        internal bool alongside,random=true;
        internal float interval=3,fill=.75f;
        internal const int DefaultSwaySpeed=25,DefaultSwayAmount=50;
        internal int swaySpeed=DefaultSwaySpeed,swayAmount=DefaultSwayAmount;
        internal int seed;
        // With the measures of the time they were picked: a model that is gone keeps its place.
        internal List<BoatModel> types=new List<BoatModel>();
        // Places the player has closed, as spots on the water: numbers of the grid change with the boats.
        internal List<Vector2> bars=new List<Vector2>();
        internal MarinaSettings Copy(){
            var copy=(MarinaSettings)MemberwiseClone();copy.types=new List<BoatModel>(types);copy.bars=new List<Vector2>(bars);return copy;
        }
        // Does nothing a second time. Before the boats of the game are known it leaves the choice to the next switching on.
        internal void Pick(BoatCatalog catalog){
            if(started||catalog==null||catalog.Models.Count==0)return;
            started=true;
            foreach(var model in catalog.Models)if(SizeOf(model)!=BoatSize.Large)types.Add(model);
        }
        // Length of the hull in metres. The boats of the game itself are 26 m long.
        internal static BoatSize SizeOf(BoatModel model)=>model.Length<=9?BoatSize.Small:model.Length<=18?BoatSize.Medium:BoatSize.Large;
        internal Branch Lay(MarinaSection section,BoatCatalog catalog){
            var branch=new Branch{id=section.id,axis=section.axis,width=section.width,ring=section.ring,sides=sides,alongside=alongside,interval=interval,fill=fill,random=random,seed=seed,bars=bars};
            if(on)foreach(var model in types)branch.types.Add(new BoatType{model=model,here=catalog.Holds(model)});
            return branch;
        }
    }

    // One walkway or contour of the plan being edited, on piles or afloat.
    // Its shape belongs to the editor, the panel only reads it.
    internal sealed class MarinaSection
    {
        internal string id;
        internal List<Vector2> axis;
        internal float width;
        // Set for a contour, which has no axis: boats go along all of its outer edges.
        internal List<Vector2> ring;
        // Heights for drawing alone: the deck, and the water once it is known.
        internal float level;
        internal float? water;
        internal MarinaSettings boats=new MarinaSettings();
    }

    // What the panel needs from the editor. There is no panel without it.
    internal sealed class MarinaScene
    {
        internal List<MarinaSection> sections=new List<MarinaSection>();
        internal List<List<Vector2>> decks,zones;
        internal Func<Vector2,float?> depth;
        // Raised by the source of the depth when its measurements have changed.
        internal int depthVersion;
        // False while it is still being measured. What is not known after that stays unknown.
        internal bool depthReady=true;
    }

    [Serializable] public class MarinaTab { public string id,name;public bool on; }
    [Serializable] public class MarinaSize { public string id;public int count,picked; }
    // state: ready, missing (no such model now) or changed (its measures are not those of the layout).
    // An empty icon means there is no thumbnail. A draft below zero is not known.
    [Serializable] public class MarinaBoat { public string key,name,icon,size,state;public float length,width,draft;public bool picked; }
    [Serializable] public class MarinaCount { public string id;public int count; }
    // Read by marinaOf in PierBuilder.mjs. Tests/marina-states.json holds samples both sides are tested with.
    [Serializable] public class MarinaState
    {
        public string selected,side;
        public MarinaTab[] sections;
        // around: a contour, there are no sides to choose from.
        public bool on,alongside,random,around;
        public float interval;
        public int fill,swaySpeed,swayAmount;
        public MarinaSize[] sizes;
        public MarinaBoat[] boats;
        // Grid places, those that can take a boat, those filled and those whose boat can be seen.
        public int places,capacity,filled,visible;
        public MarinaCount[] blocked,notes;
    }

    // Settings of the marinas of one plan while it is edited. One layout serves the counts, the preview and the building.
    internal sealed class MarinaPanel
    {
        internal const float MaxInterval=10;
        static readonly string[] Sizes={"small","medium","large"};
        readonly MarinaScene scene;
        readonly Func<BoatCatalog> source;
        readonly Func<BoatModel,string> icon;
        readonly Dictionary<string,MarinaSettings> before=new Dictionary<string,MarinaSettings>(StringComparer.Ordinal);
        BoatCatalog catalog;
        Berths layout;
        List<Mark> marks;
        int measured;
        MarinaState state;
        MarinaSection chosen;
        // The contour chosen in the editor. Null until the editor has said a word about it.
        string followed;

        internal MarinaPanel(MarinaScene scene,Func<BoatCatalog> source,Func<BoatModel,string> icon=null){
            this.scene=scene;this.source=source;this.icon=icon;
            Remember();
        }
        internal MarinaSection Chosen{get{
            // A contour without a section, or one that is gone, gives its settings to nobody else.
            if(followed!=null)return scene.sections.Find(s=>s.id==followed);
            if(chosen==null||!scene.sections.Contains(chosen))chosen=scene.sections.Count>0?scene.sections[0]:null;
            return chosen;
        }}
        // After an axis, a deck or a passage has changed. The catalog and the depth are watched here.
        internal void Touch(){layout=null;state=null;marks=null;}
        internal void Apply()=>Remember();
        // Every pontoon goes back, not just the chosen one. One added since then goes back to an empty one.
        internal void Cancel(){
            foreach(var section in scene.sections)section.boats=before.TryGetValue(section.id,out var old)?old.Copy():new MarinaSettings();
            Touch();
        }
        void Remember(){
            before.Clear();
            foreach(var section in scene.sections)before[section.id]=section.boats.Copy();
        }
        BoatCatalog Catalog{get{
            var now=source()??BoatCatalog.Build(null);
            if(now!=catalog||scene.depthVersion!=measured){catalog=now;measured=scene.depthVersion;Touch();}
            return catalog;
        }}
        internal Berths Layout{get{
            var boats=Catalog;
            if(layout!=null)return layout;
            var marina=new Marina{decks=scene.decks,zones=scene.zones,depth=scene.depth};
            foreach(var section in scene.sections)marina.branches.Add(section.boats.Lay(section,boats));
            return layout=Berths.Lay(marina);
        }}

        // Lines of the preview, from the same layout as the counts.
        internal List<Mark> Marks{get{var berths=Layout;return marks??(marks=MarinaMarks.Of(scene,berths));}}

        // What is on the water for the player to see and click: the places of the chosen contour alone,
        // or those of its neighbours would lie over them.
        internal List<Mark> Shown{get{
            // By the id: the editor makes the sections anew on every drawing, and the lines may still hold the former ones.
            var all=Marks;string id=Chosen?.id;
            if(shown==null||shownFrom!=all||shownFor!=id){shown=all.FindAll(m=>m.section.id==id);shownFrom=all;shownFor=id;}
            return shown;
        }}
        List<Mark> shown,shownFrom;
        string shownFor;

        // The place under the cursor. The caller tells where the cursor meets a level surface.
        internal Berth Under(Func<float,Vector2?> cursor){
            foreach(var mark in Shown)
                if(mark.berth!=null&&cursor(mark.section.water??mark.section.level) is Vector2 q&&Picking.Contains(mark.points,q))return mark.berth;
            return null;
        }
        // Closes a place for boats or opens it again.
        internal bool Toggle(Berth berth){
            var s=scene.sections.Find(o=>o.id==berth.branch)?.boats;
            if(s==null||berth.hull==null)return false;
            if(s.bars.RemoveAll(q=>Picking.Contains(berth.hull,q))==0)s.bars.Add(Berths.Bar(berth));
            Touch();return true;
        }

        // The editor calls this as soon as its choice changes, before it takes the next command.
        internal void Follow(string id){followed=id??"";}
        // What the panel sends, without the "marina:" prefix: "@id:command", the id being that of the contour
        // whose settings were on the screen. A command that comes late, after the choice has moved on, is dropped:
        // it neither touches the new contour nor brings the old one back.
        internal bool Receive(string command){
            int cut=command==null?-1:command.IndexOf(':');
            if(cut<2||command[0]!='@')return false;
            var section=Chosen;
            if(section==null||Uri.UnescapeDataString(command.Substring(1,cut-1))!=section.id)return false;
            string rest=command.Substring(cut+1);
            // The choice belongs to the list of contours.
            return !rest.StartsWith("select",StringComparison.Ordinal)&&Command(rest);
        }
        // Takes a command for the chosen contour. False when nothing has changed.
        internal bool Command(string command){
            int cut=command.IndexOf(':');
            string verb=cut<0?command:command.Substring(0,cut),value=cut<0?"":command.Substring(cut+1);
            var section=Chosen;
            if(section==null)return false;
            if(verb=="select"){
                var next=scene.sections.Find(s=>s.id==value);
                if(next==null||next==section)return false;
                chosen=next;state=null;return true;
            }
            var s=section.boats;
            if(verb=="on"){
                s.on=!s.on;
                if(s.on)s.Pick(Catalog);
                Touch();return true;
            }
            // A pontoon without boats has no settings to touch.
            if(!s.on||verb=="side"&&section.ring!=null||!Set(s,verb,value))return false;
            Touch();return true;
        }
        bool Set(MarinaSettings s,string verb,string value){
            switch(verb){
                case "side":
                    var side=value=="left"?MoorSide.Left:value=="right"?MoorSide.Right:value=="both"?MoorSide.Both:0;
                    if(side==0||side==s.sides)return false;
                    s.sides=side;return true;
                case "lie":
                    if(value!="end"&&value!="along"||s.alongside==(value=="along"))return false;
                    s.alongside=!s.alongside;return true;
                case "random":s.random=!s.random;return true;
                case "interval":
                    if(!Number(value,out float metres))return false;
                    metres=Mathf.Clamp(Mathf.Round(metres*2)/2f,0,MaxInterval);
                    if(metres==s.interval)return false;
                    s.interval=metres;return true;
                case "fill":
                    if(!Number(value,out float percent))return false;
                    percent=Mathf.Clamp(Mathf.Round(percent),0,100)/100f;
                    if(percent==s.fill)return false;
                    s.fill=percent;return true;
                case "swaySpeed":
                case "swayAmount":
                    if(!Number(value,out float sway))return false;
                    int amount=Mathf.RoundToInt(Mathf.Clamp(sway,0,100));
                    if(verb=="swaySpeed"){if(amount==s.swaySpeed)return false;s.swaySpeed=amount;}
                    else{if(amount==s.swayAmount)return false;s.swayAmount=amount;}
                    return true;
                case "size":return SetSize(s,Array.IndexOf(Sizes,value));
                case "type":return SetType(s,value);
            }
            return false;
        }
        // All of one size at once. A second press takes them away again, the missing ones included.
        bool SetSize(MarinaSettings s,int size){
            if(size<0)return false;
            bool added=false;
            foreach(var model in Catalog.Models)if((int)MarinaSettings.SizeOf(model)==size&&!s.types.Exists(t=>t.key==model.key)){s.types.Add(model);added=true;}
            return added||s.types.RemoveAll(t=>(int)MarinaSettings.SizeOf(t)==size)>0;
        }
        // A changed model is taken anew with its present measures, any other one is added or dropped.
        bool SetType(MarinaSettings s,string key){
            int at=s.types.FindIndex(t=>t.key==key);
            var model=string.IsNullOrEmpty(key)?null:Catalog.Find(key);
            if(at<0){if(model==null)return false;s.types.Add(model);return true;}
            if(model!=null&&!Catalog.Holds(s.types[at]))s.types[at]=model;
            else s.types.RemoveAt(at);
            return true;
        }
        static bool Number(string text,out float value)=>
            float.TryParse(text,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out value)&&!float.IsNaN(value)&&!float.IsInfinity(value);

        // Null without a pontoon. Kept until something changes, for it is asked for on every frame.
        internal MarinaState State(){
            var section=Chosen;
            if(section==null)return null;
            var boats=Catalog;
            if(state!=null&&state.selected==section.id&&state.sections.Length==scene.sections.Count)return state;
            var s=section.boats;var berths=Layout;var count=berths.Of(section.id);
            var next=new MarinaState{selected=section.id,on=s.on,alongside=s.alongside,random=s.random,around=section.ring!=null,interval=s.interval,fill=Mathf.RoundToInt(s.fill*100),swaySpeed=s.swaySpeed,swayAmount=s.swayAmount,
                side=s.sides==MoorSide.Left?"left":s.sides==MoorSide.Right?"right":"both",
                capacity=count.capacity,filled=count.filled,visible=count.visible,
                sections=new MarinaTab[scene.sections.Count],boats=Boats(s,boats),sizes=new MarinaSize[Sizes.Length]};
            for(int i=0;i<next.sections.Length;i++)next.sections[i]=new MarinaTab{id=scene.sections[i].id,name=(i+1).ToString(),on=scene.sections[i].boats.on};
            for(int i=0;i<Sizes.Length;i++){
                var of=Array.FindAll(next.boats,b=>b.size==Sizes[i]);
                next.sizes[i]=new MarinaSize{id=Sizes[i],count=of.Length,picked=Array.FindAll(of,b=>b.picked).Length};
            }
            var blocked=new SortedDictionary<BerthIssue,int>();bool closed=false;
            foreach(var berth in berths.all)if(berth.branch==section.id){
                next.places++;closed|=berth.barred;
                if(berth.Open)continue;
                blocked.TryGetValue(berth.issue,out int n);blocked[berth.issue]=n+1;
            }
            var why=new List<MarinaCount>();
            foreach(var pair in blocked)why.Add(new MarinaCount{id=Name(pair.Key),count=pair.Value});
            next.blocked=why.ToArray();
            next.notes=Notes(s,next,boats,closed).ToArray();
            return state=next;
        }
        static string Name(BerthIssue issue){
            switch(issue){
                case BerthIssue.Deck:return "deck";
                case BerthIssue.Passage:return "passage";
                case BerthIssue.Boat:return "boat";
                case BerthIssue.Land:return "land";
                case BerthIssue.Shallow:return "shallow";
                case BerthIssue.UnknownDepth:return "unknownDepth";
                default:return "unknownDraft";
            }
        }
        // The models of the game and the picked ones that are gone, in an order that does not change when one goes.
        MarinaBoat[] Boats(MarinaSettings s,BoatCatalog boats){
            var all=new List<BoatModel>(boats.Models);
            foreach(var type in s.types)if(boats.Find(type.key)==null)all.Add(type);
            all.Sort((a,b)=>BoatCatalog.Compare(a.name,a.key,b.name,b.key));
            return all.ConvertAll(model=>{
                var picked=s.types.Find(t=>t.key==model.key);
                bool gone=boats.Find(model.key)==null;
                return new MarinaBoat{key=model.key,name=model.name,icon=(gone?null:icon?.Invoke(model))??"",size=Sizes[(int)MarinaSettings.SizeOf(model)],
                    length=model.Length,width=model.Width,draft=model.TryDraft(out float draft)?draft:-1,picked=picked!=null,
                    state=gone?"missing":picked!=null&&!boats.Holds(picked)?"changed":"ready"};
            }).ToArray();
        }
        // What stands in the way, in the order it has to be dealt with. The texts are in the panel.
        // closed: the player has shut some places, so none left is no surprise.
        static List<MarinaCount> Notes(MarinaSettings s,MarinaState now,BoatCatalog boats,bool closed){
            var notes=new List<MarinaCount>();
            void Say(string id,int count=1){if(count>0)notes.Add(new MarinaCount{id=id,count=count});}
            if(!s.on)return notes;
            if(s.types.Count==0){
                bool fitting=false;foreach(var model in boats.Models)fitting|=MarinaSettings.SizeOf(model)!=BoatSize.Large;
                Say(boats.Models.Count==0?"noModels":fitting?"noTypes":"onlyLarge");
                return notes;
            }
            Say("missing",Array.FindAll(now.boats,b=>b.picked&&b.state=="missing").Length);
            Say("changed",Array.FindAll(now.boats,b=>b.picked&&b.state=="changed").Length);
            Say("unknownDraft",Array.FindAll(now.boats,b=>b.picked&&b.draft<0).Length);
            if(now.places==0)Say("noRoom");
            else if(Array.Exists(now.blocked,b=>b.id=="unknownDepth"))Say("unknownDepth");
            else if(now.capacity==0&&!closed)Say("allBlocked");
            return notes;
        }
    }
}
