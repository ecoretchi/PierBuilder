using Colossal.UI.Binding;
using Game.UI;
using UnityEngine;
using Game.Prefabs;
using System.Globalization;
using System.Collections.Generic;
namespace PierBuilder
{
    public partial class PierUI : UISystemBase
    {
        ValueBinding<string> binding,words,pictures;
        string previous;
        // The whole state is written anew each time, prices and all, so ten times a second is enough. A command shows at once.
        const float Rest=.1f;
        float next;
        protected override void OnCreate(){
            base.OnCreate();
            AddBinding(binding=new ValueBinding<string>("PierBuilder","state","{}"));
            Language.Follow();
            AddBinding(words=new ValueBinding<string>("PierBuilder","words",Language.Json));
            AddBinding(pictures=new ValueBinding<string>("PierBuilder","pictures","{}"));
            AddBinding(new TriggerBinding<string>("PierBuilder","action",Dispatch));
        }
        void Dispatch(string action){
            var t=PierTool.Instance;
            if(t!=null && t.Ready)t.Command(action);
            next=0;
        }
        protected override void OnUpdate(){
            base.OnUpdate();
            WoodTexture.Finish();
            if(UnityEngine.Time.unscaledTime<next)return;
            next=UnityEngine.Time.unscaledTime+Rest;
            if(Language.Follow())words.Update(Language.Json);
            var t=PierTool.Instance;
            if(t!=null && t.Ready && GameWood.Step())pictures.Update(GameWood.Json);
            string json=t!=null && t.Ready?t.State():"{}";
            if(json!=previous){binding.Update(json);previous=json;}
        }
    }
    [System.Serializable] class ContourMark { public string name; public bool on; public string kind,note; }
    public partial class PierTool
    {
        [System.Serializable] class UiState {
            public bool placing,confirming,confirmReset,fromBulldozer,drawing,ready=true,active,editing,editNodes,right,grid,magnet,guides,angle45;
            public bool edge,road,objectSide,zone;
            public int liftCm,liftStep,lengthStep,selected,count,price,due,upkeep,attraction,leisure,appealMax,coverage,capacity;
            public int attractionSuggested,leisureSuggested,coverageSuggested,capacitySuggested;
            public int attractionMin,attractionMax,leisureMin,leisureMax,coverageMin,coverageMax,capacityMin,capacityMax;
            public float wellbeing,wellbeingSuggested,wellbeingMin,wellbeingMax;
            public string service,warning;
            public int efficiency,maintenance,visitors,visitorPlaces;
            public string name;
            public bool nameable,routes;
            public int benches,seats,piles,loungers,deckCost,railCost,furnitureCost;
            public bool unlimited;
            public float area,height,heightTop;
            public string status,surface;
            // The status is a warning and not a hint.
            public bool alarm;
            public Style style;
            public RailChoice[] railTypes;
            public int deleteContour;
            public ContourMark[] contours;
            // Grows with every contour chosen on the pier itself.
            public int contourPick;
            // The panel offers the choice between piles and a pontoon. addingKind is that of the contour being drawn.
            public bool pontoons=true;public string addingKind;
            public bool adding,doorsMany;public DoorMark[] doors;
            public bool pathMode;
            public float pathWidth;
            // For the contours to come. That of the chosen one is in its style.
            public float walkWidth;
            // Of the chosen ready walkway, zero for a contour. lineLost: it was a walkway and can be one again.
            public float lineWidth;public bool lineLost;
            // The chosen contour is a walkway, or one is being drawn.
            public bool walkway;
            // Its boards turn with it.
            public bool turnBoards;
            // Loungers can stand on a pier too, so the panel shows their section.
            public bool pierFurniture=true;
            public WoodPair[] styles;
            public string[] woodNames;
            public bool makingStyle;
            public int styleSlot=-1;
            public int readyWood=1;
            public string namingKind;
            public int namingIndex=-1;
            public TextureCard[] textures;
            public int textureEdit=-1;
            public string textureSide;
            // Left out for every pier without a pontoon.
            [Newtonsoft.Json.JsonProperty(NullValueHandling=Newtonsoft.Json.NullValueHandling.Ignore)] public MarinaState marina;
        }
        // Set by SyncMarina while a pier with a closed contour is in the editor.
        internal MarinaPanel marina=null;
        List<WoodPair> woodStyles;
        string[] woodNames;
        Style[] woodTemplates;
        int woodSlot=-1;
        int readyWood=1;
        bool makingStyle;
        string namingKind;
        int namingIndex=-1;
        TextureLibrary textureLibrary;
        List<TextureCard> customTextures=>textureLibrary?.custom;
        int textureEdit=-1;
        string textureSide;
        readonly List<int> textureBack=new List<int>();
        void ReadyStyles(){
            bool numbered=false;
            if(woodStyles==null){
                woodStyles=WoodStyles.Load(WoodStyles.DefaultPath,out woodNames,out woodTemplates);
                numbered=CardPick.Number(woodStyles);
            }
            if(woodNames==null)woodNames=WoodStyles.DefaultWoodNames();
            if(woodTemplates==null)woodTemplates=WoodStyles.FreshTemplates();
            if(numbered)SaveStyles();
        }
        void SaveStyles()=>WoodStyles.Save(WoodStyles.DefaultPath,woodStyles,woodNames,woodTemplates);
        void ReadyTextures(){if(textureLibrary==null)textureLibrary=TextureStyles.Load(TextureStyles.DefaultPath);}
        void SaveTextures()=>TextureStyles.Save(TextureStyles.DefaultPath,textureLibrary);
        TextureCard[] TextureCards(){ReadyTextures();return TextureStyles.Cards(customTextures);}
        TextureCard[] TextureCardsForUi(){
            var cards=TextureCards();
            if(textureEdit<2||textureEdit>=TextureStyles.PresetCount||textureEdit>=cards.Length)return cards;
            var card=cards[textureEdit];
            bool posts=textureSide=="post";
            card.grain=posts?style.postTextureGrain:style.textureGrain;
            card.knots=posts?style.postTextureKnots:style.textureKnots;
            card.knotSize=posts?style.postTextureKnotSize:style.textureKnotSize;
            card.noise=posts?style.postTextureNoise:style.textureNoise;
            card.wave=posts?style.postTextureWave:style.textureWave;
            card.sharp=posts?style.postTextureSharp:style.textureSharp;
            card.scale=posts?style.postTextureScale:style.textureScale;
            TextureStyles.Clamp(card);
            return cards;
        }
        TextureCard TextureAt(int slot){
            var cards=TextureCards();
            if(slot<0||slot>=cards.Length)return cards[0];
            return cards[slot];
        }
        void ApplyTextureSlot(Style target,int slot,bool posts){
            if(target==null)return;
            TextureStyles.Apply(target,TextureAt(slot),slot,posts);
        }
        void TouchTextureUsers(int slot){
            ReadyTextures();
            var card=TextureAt(slot);
            bool Paint(Style target){
                if(target==null)return false;
                target.Ensure();
                if(target.textureSlot==slot)TextureStyles.Apply(target,card,slot,false);
                if(target.postTextureSlot==slot)TextureStyles.Apply(target,card,slot,true);
                return target.textureSlot==slot||target.postTextureSlot==slot;
            }
            Paint(style);
            if(store!=null)foreach(var pier in store.Items){
                bool wears=Paint(pier.Style);
                if(pier.Plan?.parts!=null)foreach(var part in pier.Plan.parts)wears|=Paint(part.style);
                if(wears)RedrawPier(pier);
            }
            ReadyStyles();
            if(woodStyles!=null)foreach(var item in woodStyles)Paint(item?.style);
            if(woodTemplates!=null)foreach(var item in woodTemplates)Paint(item);
        }
        bool RedrawPier(Pier item){
            if(item==null||store==null||mats==null)return false;
            try{
                var view=store.View(item);
                var heights=terrain.GetHeightData(true);
                bool network=item.Plan.parts.Exists(part=>part.Railed&&!RailPath.CustomFenceType(part.style.railFence));
                System.Func<int,UnityEngine.Vector2,UnityEngine.Vector2,bool> benches=null;
                if(surfaces!=null&&surfaces.TryGetValue(item.Id,out var area))benches=BenchFactory(area,view);
                view.Draw(item.Plan,q=>Game.Simulation.TerrainUtils.SampleHeight(ref heights,new Unity.Mathematics.float3(q.x,item.Plan.height,q.y)),benches,!network,Built(item));
                return true;
            }catch(System.Exception error){PierLog.Warn("texture redraw: "+error.Message);return false;}
        }
        void RememberTextureSlot(){
            style.Ensure();
            if(textureBack.Count==0||textureBack[textureBack.Count-1]!=style.textureSlot)textureBack.Add(style.textureSlot);
        }
        int PreviousTextureSlot(int removed){
            while(textureBack.Count>0){
                int prev=textureBack[textureBack.Count-1];
                textureBack.RemoveAt(textureBack.Count-1);
                if(prev==removed)continue;
                if(prev>removed)prev--;
                if(prev>=0)return prev;
            }
            return removed>0?removed-1:0;
        }
        void ShiftTextureUsers(int removed,int fallback){
            void Shift(Style target){
                if(target==null)return;
                target.Ensure();
                bool deck=target.textureSlot==removed;
                bool posts=target.postTextureSlot==removed;
                TextureStyles.ShiftSlot(ref target.textureSlot,removed,deck&&target==style?fallback:removed>0?removed-1:0);
                TextureStyles.ShiftSlot(ref target.postTextureSlot,removed,removed>0?removed-1:0);
                if(deck)ApplyTextureSlot(target,target.textureSlot,false);
                if((posts||target.postTextureSlot>=TextureStyles.PresetCount)&&target.postTextureSlot>=0)ApplyTextureSlot(target,target.postTextureSlot,true);
            }
            Shift(style);
            foreach(var old in kept.All){Shift(old.style);foreach(var part in old.shapes)Shift(part.style);Shift(old.reopened?.style);}
            if(store!=null)foreach(var pier in store.Items){
                Shift(pier.Style);
                if(pier.Plan?.parts!=null)foreach(var part in pier.Plan.parts)Shift(part.style);
                RedrawPier(pier);
            }
            ReadyStyles();
            if(woodStyles!=null)foreach(var item in woodStyles)Shift(item?.style);
            if(woodTemplates!=null)foreach(var item in woodTemplates)Shift(item);
        }
        string CardNow(){ReadyStyles();return CardPick.Name(woodStyles,woodSlot,readyWood);}
        void MatchCard(){
            ReadyStyles();
            style.Ensure();
            CardPick.Find(woodStyles,style,out woodSlot,out readyWood);
            style.card=CardNow();
            makingStyle=false;
        }
        void RememberStyle(){
            style.card=CardNow();
            if(woodSlot>=0&&woodSlot<woodStyles.Count){
                string keep=woodStyles[woodSlot].name;
                var saved=WoodStyles.Capture(style);
                saved.name=string.IsNullOrEmpty(keep)?WoodStyles.FallbackName(saved):keep;
                saved.id=woodStyles[woodSlot].id;
                woodStyles[woodSlot]=saved;
                makingStyle=false;
                SaveStyles();
                return;
            }
            if(readyWood<0||readyWood>=woodTemplates.Length)return;
            var ready=WoodStyles.Capture(style);
            ready.style.color=readyWood;ready.style.color2=readyWood;ready.style.color3=readyWood;ready.style.twoBoards=false;ready.style.threeBoards=false;
            ready.color=readyWood;ready.color2=readyWood;ready.color3=readyWood;ready.twoBoards=false;ready.threeBoards=false;
            woodTemplates[readyWood]=ready.style;
            makingStyle=false;
            SaveStyles();
        }
        internal string State(){
            var plan=selected?.Plan??LivePlan(true);
            var current=selected?.Style??style;
            current.Ensure();
            ReadyStyles();
            ReadyTextures();
            var quote=ParkQuote.Calculate(plan,current);
            var marks=new ContourMark[selected!=null?selected.Plan.parts.Count:shapes.Count];
            for(int i=0;i<marks.Length;i++){
                var part=(selected!=null?selected.Plan.parts:shapes)[i];
                marks[i]=new ContourMark{name=(i+1).ToString(),on=selected==null&&i==activeContour,kind=part.floats?"pontoon":"piles",note=selected==null&&part.floats?part.note:null};
            }
            if(current.park)parks?.Ready(quote);
            var look=selected!=null?store.View(selected):preview??(editing!=null?store.View(editing):null);
            var life=LifeOf(selected);
            ReadClearance(plan);
            return Newtonsoft.Json.JsonConvert.SerializeObject(new UiState{
                efficiency=life.efficiency,maintenance=life.maintenance,visitors=life.visitors,visitorPlaces=life.places,name=NameOf(selected),nameable=Nameable(selected),routes=Ways.routesVisible,
                warning=GateWarning(),benches=look==null?0:look.Benches,seats=look==null?0:look.Seats,piles=look==null?0:look.Piles,loungers=look==null?0:look.Loungers,
                deckCost=quote.deckCost,railCost=quote.railCost,furnitureCost=quote.furnitureCost,
                service=ServiceStatus(),price=quote.price,due=UnityEngine.Mathf.Max(0,quote.price-Paid()),upkeep=quote.upkeep,leisure=quote.leisure,attraction=quote.attraction,appealMax=quote.attractionMax,wellbeing=quote.wellbeing,coverage=quote.coverage,capacity=quote.capacity,unlimited=FreePlay(),
                attractionSuggested=quote.attractionSuggested,leisureSuggested=quote.leisureSuggested,wellbeingSuggested=quote.wellbeingSuggested,coverageSuggested=quote.coverageSuggested,capacitySuggested=quote.capacitySuggested,
                attractionMin=quote.attractionMin,attractionMax=quote.attractionMax,leisureMin=quote.leisureMin,leisureMax=quote.leisureMax,wellbeingMin=quote.wellbeingMin,wellbeingMax=quote.wellbeingMax,coverageMin=quote.coverageMin,coverageMax=quote.coverageMax,capacityMin=quote.capacityMin,capacityMax=quote.capacityMax,
                liftCm=liftCm,liftStep=LiftSteps[liftIndex],lengthStep=lengthStep,placing=placing,confirming=confirming,confirmReset=confirmReset,fromBulldozer=bulldozer!=null,drawing=DrawingEnabled,active=Active,editing=Editing,editNodes=EditNodes,right=right,grid=grid,magnet=magnet,guides=guides,angle45=angle45,
                edge=EnabledSnap(Game.Tools.Snap.ExistingGeometry),road=EnabledSnap(Game.Tools.Snap.NetSide),
                objectSide=EnabledSnap(Game.Tools.Snap.ObjectSide),zone=EnabledSnap(Game.Tools.Snap.ZoneGrid),
                selected=selected?.Id??0,count=selected?.Plan.Nodes()??NodeTotal,
                area=selected?.Area??quote.area,height=clearLow,heightTop=clearHigh,
                status=Line,alarm=Hints.Alarm(Line),surface=SurfaceStatus(),style=selected?.Style??style,railTypes=RailChoices(),styles=woodStyles.ToArray(),woodNames=woodNames,makingStyle=makingStyle,styleSlot=woodSlot,readyWood=readyWood,namingKind=namingKind,namingIndex=namingIndex,
                deleteContour=removingContour+1,contours=marks,contourPick=contourPick,addingKind=selected==null&&Starting?drawFloat?"pontoon":"piles":null,adding=Adding||pathMode&&drawFloat,doors=Doors(),doorsMany=doorPick.Many,pathMode=pathMode,pathWidth=pathWidth,walkWidth=walkWidth,lineWidth=LineWidth(),lineLost=LineLost(),walkway=Walkway,turnBoards=Turning,
                textures=TextureCardsForUi(),textureEdit=textureEdit,textureSide=textureSide,
                marina=selected==null?MarinaNow()?.State():null
            });
        }
        bool Walkway=>pathMode||activeContour>=0&&activeContour<shapes.Count&&shapes[activeContour].axis?.Count>1;
        bool Turning=>Walkway&&(pathMode?style.turnWide>0:TurnBoards.On(style,shapes[activeContour].pathWidth));
        internal void Command(string command){
            if(command=="over"||command=="out"){Controller.hover=command=="over";return;}
            if(command.StartsWith("pierName:")){
                int cut=command.IndexOf(':',9);
                if(cut>0&&int.TryParse(command.Substring(9,cut-9),out int named))RenamePier(named,command.Substring(cut+1));
                return;
            }
            if(confirming){
                if(command=="confirm")removeNow=true;
                if(command=="cancelRemove")ResolveRemoval(false);
                return;
            }
            if(command=="toggle"){Controller.hover=false;Toggle();return;}
            if(!Active)return;
            if(command=="remove"){AskRemoval();return;}
            if(command=="edit"||command=="new"||command=="finish")Controller.hover=false;
            if(selected!=null){
                switch(command){
                    case "surface":attachId=selected.Id;break;
                    case "edit":BeginEdit();break;
                    case "new":StartNew();break;
                    case "focus":FocusPier(selected);break;case "routes":ToggleRoutes();break;

                }
                return;
            }
            if(command.StartsWith("marina:")){if(MarinaNow()!=null&&marina.Receive(command.Substring(7)))dirty=true;return;}
            if(command=="zonePreview"){PreviewZones(LivePlan(true),null);return;}
            var parts=command.Split(':');
            if(command=="newStyle"){
                ReadyStyles();
                RememberStyle();
                Style source=style;
                if(woodSlot>=0&&woodSlot<woodStyles.Count&&woodStyles[woodSlot].style!=null)source=woodStyles[woodSlot].style;
                var created=WoodStyles.Capture(source);
                created.name=WoodStyles.NextName(woodStyles);created.id=CardPick.Fresh();
                woodStyles.Add(created);
                woodSlot=woodStyles.Count-1;
                readyWood=-1;
                style=WoodStyles.Apply(created,style);
                makingStyle=false;namingKind="style";namingIndex=woodSlot;
                SaveStyles();RememberActive();dirty=true;return;
            }
            if(command=="nameCancel"){namingKind=null;namingIndex=-1;dirty=true;return;}
            if(parts[0]=="nameEdit"&&parts.Length>2&&int.TryParse(parts[2],out int editIndex)){
                namingKind=parts[1]=="wood"||parts[1]=="style"?parts[1]:null;
                namingIndex=namingKind==null?-1:editIndex;
                dirty=true;return;
            }
            if(command.StartsWith("styleName:")||command.StartsWith("woodName:")){
                bool builtin=command.StartsWith("woodName:");
                string rest=command.Substring(builtin?9:10);
                int cut=rest.IndexOf(':');
                if(cut<=0||!int.TryParse(rest.Substring(0,cut),out int nameIndex))return;
                string next=WoodStyles.CleanName(rest.Substring(cut+1));
                ReadyStyles();
                if(builtin){
                    if(nameIndex<0||nameIndex>=woodNames.Length)return;
                    if(next.Length>0)woodNames[nameIndex]=next;
                }else{
                    if(nameIndex<0||nameIndex>=woodStyles.Count)return;
                    if(next.Length>0)woodStyles[nameIndex].name=next;
                }
                namingKind=null;namingIndex=-1;SaveStyles();dirty=true;return;
            }
            if(parts[0]=="wood"&&parts.Length>1&&int.TryParse(parts[1],out int wood)){
                RememberStyle();
                ReadyStyles();
                wood=Mathf.Clamp(wood,0,Style.LastColor);
                style=WoodStyles.ApplyWood(woodTemplates,wood,style);
                readyWood=wood;woodSlot=-1;makingStyle=false;namingKind=null;namingIndex=-1;
                RememberActive();dirty=true;return;
            }
            if(parts[0]=="pickStyle"&&parts.Length>1&&int.TryParse(parts[1],out int slot)){
                ReadyStyles();
                if(slot<0||slot>=woodStyles.Count)return;
                RememberStyle();
                style=WoodStyles.Apply(woodStyles[slot],style);
                woodSlot=slot;readyWood=-1;makingStyle=false;namingKind=null;namingIndex=-1;
                RememberActive();dirty=true;return;
            }
            if(parts[0]=="deleteStyle"&&parts.Length>1&&int.TryParse(parts[1],out int drop)){
                ReadyStyles();
                if(drop<0||drop>=woodStyles.Count)return;
                woodStyles.RemoveAt(drop);
                if(woodSlot==drop){woodSlot=readyWood=-1;makingStyle=false;style.card=CardPick.None;}
                else if(woodSlot>drop)woodSlot--;
                if(namingKind=="style"){
                    if(namingIndex==drop){namingKind=null;namingIndex=-1;}
                    else if(namingIndex>drop)namingIndex--;
                }
                SaveStyles();dirty=true;return;
            }
            if(parts[0]=="removeContour"&&parts.Length==2&&int.TryParse(parts[1],out int removeIndex)){AskContourRemoval(removeIndex);return;}
            if(parts[0]=="contour"&&parts.Length>1&&int.TryParse(parts[1],out int contour)){ChooseContour(contour);return;}
            if(DoorCommand(parts))return;
            if(parts[0]=="lineTick"){LineCommand("lineTick",0);return;}
            if(parts[0]=="lineWidth"&&parts.Length>1&&float.TryParse(parts[1],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out float line)){
                if(!float.IsNaN(line))LineCommand("lineWidth",line);
                return;
            }
            if(command=="path"){
                if(placing)SetPlacement(false);
                TogglePath();return;
            }
            if(parts[0]=="pathWidth"&&parts.Length>1&&float.TryParse(parts[1],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out float wide)){
                pathWidth=Mathf.Clamp(wide,1f,WalkPath.Widest);dirty=true;return;
            }
            if(parts[0]=="renameTexture"&&parts.Length>=3&&int.TryParse(parts[1],out int renameSlot)){
                ReadyTextures();
                int index=renameSlot-TextureStyles.PresetCount;
                if(index<0||index>=customTextures.Count||renameSlot!=textureEdit)return;
                var label=TextureStyles.CleanName(string.Join(":",parts,2,parts.Length-2));
                if(label.Length==0)return;
                var cards=TextureCards();
                for(int i=0;i<cards.Length;i++)
                    if(i!=renameSlot&&string.Equals(cards[i].name,label,System.StringComparison.OrdinalIgnoreCase))return;
                customTextures[index].name=label;
                textureLibrary.IncludeName(label);
                SaveTextures();dirty=true;return;
            }
            if(command=="closeTexture"){textureEdit=-1;textureSide=null;dirty=true;return;}
            if((parts[0]=="pickTexture"||parts[0]=="addTexture"||parts[0]=="dropTexture"||parts[0]=="editTexture"||parts[0]=="resetTexture")&&parts.Length>1){
                bool posts=parts[1]=="post";
                style.Ensure();
                ReadyTextures();
                if(parts[0]=="pickTexture"&&parts.Length>2&&int.TryParse(parts[2],out int pick)){
                    var cards=TextureCards();
                    if(pick<0||pick>=cards.Length)return;
                    RememberTextureSlot();
                    ApplyTextureSlot(style,pick,posts);
                    textureEdit=cards[pick].photo==0?pick:-1;
                    textureSide=posts?"post":"deck";
                    RememberStyle();RememberActive();dirty=true;return;
                }
                if(parts[0]=="addTexture"){
                    var created=TextureStyles.Capture(style,posts);
                    if(!textureLibrary.TryAdd(created))return;
                    RememberTextureSlot();
                    int textureSlot=TextureStyles.PresetCount+customTextures.Count-1;
                    ApplyTextureSlot(style,textureSlot,posts);
                    textureEdit=textureSlot;textureSide=posts?"post":"deck";
                    SaveTextures();RememberStyle();RememberActive();dirty=true;return;
                }
                if(parts[0]=="dropTexture"){
                    if(customTextures.Count==0)return;
                    int dropSlot=TextureStyles.PresetCount+customTextures.Count-1;
                    if(parts.Length>2){
                        if(!int.TryParse(parts[2],out dropSlot)||dropSlot<TextureStyles.PresetCount)return;
                    }
                    int custom=dropSlot-TextureStyles.PresetCount;
                    if(custom<0||custom>=customTextures.Count)return;
                    int fallback=PreviousTextureSlot(dropSlot);
                    customTextures.RemoveAt(custom);
                    ShiftTextureUsers(dropSlot,fallback);
                    if(textureEdit==dropSlot){textureEdit=-1;textureSide=null;}
                    else if(textureEdit>dropSlot)textureEdit--;
                    SaveTextures();RememberStyle();RememberActive();dirty=true;return;
                }
                if(parts[0]=="editTexture"&&parts.Length>2&&int.TryParse(parts[2],out int edit)){
                    var cards=TextureCards();
                    if(edit<2||edit>=cards.Length||cards[edit].photo!=0)return;
                    RememberTextureSlot();
                    ApplyTextureSlot(style,edit,posts);
                    textureEdit=edit;textureSide=posts?"post":"deck";
                    RememberStyle();RememberActive();dirty=true;return;
                }
                if(parts[0]=="resetTexture"&&parts.Length>2&&int.TryParse(parts[2],out int reset)){
                    var cards=TextureCards();
                    if(reset<2||reset>=TextureStyles.PresetCount||reset>=cards.Length||cards[reset].photo!=0)return;
                    int current=posts?style.postTextureSlot:style.textureSlot;
                    if(current!=reset&&textureEdit!=reset)return;
                    ApplyTextureSlot(style,reset,posts);
                    if(textureEdit==reset)textureSide=posts?"post":"deck";
                    RememberStyle();RememberActive();dirty=true;return;
                }
                return;
            }
            if(parts[0]=="railType"&&parts.Length>1&&RailPath.SelectableFence(parts[1])){
                style.rail=true;style.railFence=parts[1];
                style.Ensure();RememberStyle();dirty=true;return;
            }
            if(parts[0]=="railBar"||parts[0]=="railBaluster"||parts[0]=="railV"||parts[0]=="railCross"){
                style.rail=true;style.Ensure();style.railFence=RailPath.CustomFence;style.railParts=true;
                if(parts[0]=="railBar")style.railBar=!style.railBar;
                else if(parts[0]=="railV"||parts[0]=="railCross")style.ToggleDiagonal(parts[0]=="railCross");
                else if(!style.railBaluster){
                    if(style.railStep>=.8f)style.railPostStep=style.railStep;
                    style.railStep=.25f;style.railBaluster=true;
                }else{
                    style.railBaluster=false;
                    style.railStep=style.railPostStep>=.8f?style.railPostStep:2f;
                }
                style.Ensure();RememberStyle();dirty=true;return;
            }
            // The only word among the numbers.
            string kind=parts[0]=="addContour"&&parts.Length>1?parts[1]:null;
            float v=0;
            if(kind==null&&parts.Length>1 && (!float.TryParse(parts[1],NumberStyles.Float,CultureInfo.InvariantCulture,out v)||float.IsNaN(v)||float.IsInfinity(v)))return;
            switch(parts[0]){
                case "finish":requestFinish=true;break;
                case "entrance":if(!placing&&!LeavePath())return;SetPlacement(!placing);break;
                case "addContour":AddContour(kind=="pontoon");break;
                case "nodes":
                    if(placing)SetPlacement(false);
                    if(pathMode){
                        if(!LeavePath())return;
                        if(Editing)EditNodes=true;else DrawingEnabled=true;
                    }
                    else if(adding&&Count==0&&PointsOn)StopAdding();
                    else if(Editing)ToggleNodes();
                    else DrawingEnabled=!DrawingEnabled;
                    break;
                case "back":if(placing)SetPlacement(false);else if(Editing)CancelEdit();else Undo();break;
                case "liftStep":liftIndex=(liftIndex+1)%LiftSteps.Length;break;
                case "up":Raise(1);break;
                case "down":Raise(-1);break;
                case "reset":AskReset();break;
                case "attraction":
                case "leisure":
                case "coverage":
                case "capacity":
                case "wellbeing":
                    style.Ensure();
                    SetParkStat(parts[0],v);
                    break;
                case "park":style.park=!style.park;if(style.park){style.Ensure();if(!style.openEntry){style.entries.Add(new Opening());style.Ensure();}}break;
                case "rail":style.rail=!style.rail;break;
                case "openEntry":style.openEntry=!style.openEntry;break;
                case "walkWidth":walkWidth=FitWalk(v);if(Starting)style.walkWidth=walkWidth;PreviewZones(LivePlan(true),null);return;
                case "passageWidth":if(ChosenPart==null)return;style.walkWidth=FitWalk(v);RememberActive();PreviewZones(LivePlan(true),null);return;
                case "tileSize":style.tileSize=Style.SnapTileSize(v);SyncPark(style);PreviewZones(LivePlan(true),null);return;
                case "entryWidth":NextDoors(look=>look.entryWidth=Style.FitDoor(v));break;
                case "climb":NextDoors(look=>look.climb=Mathf.Clamp(Mathf.RoundToInt(v),0,3));break;
                case "seating":if(v==1||v==2||v==4||v==8)style.seating^=(int)v;break;
                case "seatSwap":style.seatSwap=!style.seatSwap;break;
                case "randomSeats":
                    style.randomSeats=!style.randomSeats;
                    if(style.randomSeats)style.furnitureSeed=System.Environment.TickCount;
                    break;
                case "railHeight":style.SetRailHeight(v);break;
                case "railMid":style.Ensure();style.railMid=Mathf.Clamp(v,.18f,style.railHeight-.18f);break;
                case "railStep":style.Ensure();style.railStep=style.railBaluster?Mathf.Clamp(Mathf.Round(v/.05f)*.05f,.20f,.50f):Mathf.Clamp(v,.8f,3f);break;
                case "railPostStep":style.railPostStep=Mathf.Clamp(v,.8f,3f);break;
                case "seatSpacing":style.seatSpacing=Mathf.Clamp(v,2.5f,15);break;
                case "skipChance":style.Ensure();style.skipChance=Style.FitSkipChance(Mathf.RoundToInt(v));style.skipChanceSet=true;break;
                case "width":style.width=Style.Centimeters(v,20,150);break;
                case "gap":style.gap=Style.Centimeters(v,1,10);break;
                case "tone":style.tone=Mathf.RoundToInt(Mathf.Clamp(v,-70,50));break;
                case "shade":style.shade=Mathf.RoundToInt(Mathf.Clamp(v,0,200));style.shadePercent=true;break;
                case "shade2":style.shade2=Mathf.RoundToInt(Mathf.Clamp(v,0,200));style.shadePercent=true;break;
                case "shade3":style.shade3=Mathf.RoundToInt(Mathf.Clamp(v,0,200));style.shadePercent=true;break;
                case "level":if(Floating)return;style.level=Style.FitLevel(v);nextGateCheck=0;break;
                case "overWater":if(!Floating)return;style.overWater=Afloat.Fit(v);nextGateCheck=0;break;
                case "moorPosts":style.moorPosts=!style.moorPosts;break;
                case "guidePiles":style.guidePiles=!style.guidePiles;break;
                case "parasols":if(v==1||v==2||v==4){style.Ensure();style.parasolKinds^=(int)v;style.parasols=style.parasolKinds!=0;}break;
                case "moorStep":style.moorStep=Afloat.FitStep(v);break;
                case "moorHeight":style.moorHeight=Afloat.FitHeight(v);break;
                case "moorColor":style.moorColor=Style.FitCoat((int)v);break;
                case "pileColor":style.pileColor=Style.FitCoat((int)v);break;
                case "gangColor":style.gangColor=Style.FitCoat((int)v);break;
                case "pileHeight":style.pileHeight=Afloat.FitPile(v);break;
                case "loungers":if(v==1||v==2||v==4)style.loungers^=(int)v;break;
                case "loungerLayout":style.loungerLayout=v>=1?2:0;style.Ensure();break;
                case "loungerRows":style.loungerRows=Mathf.Clamp(Mathf.RoundToInt(v),1,Lounge.Rows);break;
                case "loungerTurn":style.loungerTurn=Lounge.FitTurn(v);break;
                case "loungerNoise":style.loungerNoise=Mathf.Clamp(Mathf.RoundToInt(v),0,Lounge.Noise);break;
                case "loungerReset":style.loungerTurn=style.loungerNoise=style.loungerShift=0;style.loungerGap=0;style.loungerEdge=false;style.loungerRows=1;style.loungerStep=Lounge.Rest;break;
                case "loungerShift":style.loungerShift=Mathf.Clamp(Mathf.RoundToInt(v),0,Lounge.Noise);break;
                case "loungerGap":style.loungerGap=Lounge.FitGap(v);break;
                case "loungerEdge":style.loungerEdge=v>=1;break;
                case "loungerStep":style.loungerStep=Lounge.Fit(v);break;
                case "rim":if(Floating)return;style.rim=Mathf.Clamp(v,0,1.5f);break;
                case "thickness":style.thickness=Mathf.Clamp(v,.04f,.4f);break;
                case "braceHeight":style.braceHeight=Mathf.Clamp(v,.5f,4.5f);break;
                case "braces":style.braces=!style.braces;break;
                case "posts":style.posts=!style.posts;break;
                case "spacing":style.spacing=Mathf.Clamp(v,2,12);break;
                case "diameter":style.diameter=Mathf.Clamp(v,.15f,.8f);break;
                case "color":style.color=Mathf.Clamp((int)v,0,Style.LastColor);if(!style.twoBoards){style.color2=style.color;style.color3=style.color;}RememberStyle();break;
                case "color2":style.color2=Mathf.Clamp((int)v,0,Style.LastColor);style.twoBoards=true;RememberStyle();break;
                case "color3":style.color3=Mathf.Clamp((int)v,0,Style.LastColor);style.twoBoards=true;style.threeBoards=true;RememberStyle();break;
                case "railColor":if(v<0)style.railColorSet=false;else{style.railColor=Mathf.Clamp((int)v,0,Style.LastColor);style.railColorSet=true;}RememberStyle();break;
                case "addBoard":style.AddBoard();RememberStyle();break;
                case "dropBoard":style.DropBoard();RememberStyle();break;
                case "twoBoards":style.twoBoards=!style.twoBoards;if(!style.twoBoards){style.threeBoards=false;style.color2=style.color;style.color3=style.color;}RememberStyle();break;
                case "variation":style.variation=!style.variation;break;
                case "randomShades":
                    style.randomShades=!style.randomShades;
                    if(style.randomShades)style.shadeSeed=System.Environment.TickCount;
                    break;
                case "boardTurn":style.boardTurn=!style.boardTurn;break;
                case "turnBoards":style.turnWide=Turning?0:TurnBoards.Widest;break;
                case "boardMix":style.boardMix=!style.boardMix;break;
                case "boardLength":style.boardLength=v;style.Ensure();break;
                case "boardEnds":style.boardEnds=v;style.Ensure();break;
                case "boardChance":style.boardChance=Mathf.RoundToInt(v);style.Ensure();break;
                // Both ends at once: the keys of the compact view and the slider with two knobs.
                case "boardShorts":
                    if(parts.Length<3||!float.TryParse(parts[2],NumberStyles.Float,CultureInfo.InvariantCulture,out float upper))return;
                    style.boardShortFrom=v;style.boardShortTo=upper;
                    style.Ensure();break;
                case "textureTurn":style.textureTurn=!style.textureTurn;break;
                case "postTextureTurn":style.Ensure();style.postTextureTurn=!style.postTextureTurn;break;
                case "textureGrain":
                case "textureKnots":
                case "textureKnotSize":
                case "textureNoise":
                case "textureWave":
                case "textureSharp":
                case "textureScale":
                    ReadyTextures();
                    if(textureEdit<2)break;
                    bool posts=textureSide=="post";
                    if(textureEdit<TextureStyles.PresetCount){
                        if(parts[0]=="textureGrain"){if(posts)style.postTextureGrain=Mathf.Clamp(Mathf.RoundToInt(v),1,4);else style.textureGrain=Mathf.Clamp(Mathf.RoundToInt(v),1,4);}
                        else if(parts[0]=="textureKnots"){if(posts)style.postTextureKnots=Mathf.Clamp(Mathf.RoundToInt(v),0,5);else style.textureKnots=Mathf.Clamp(Mathf.RoundToInt(v),0,5);}
                        else if(parts[0]=="textureKnotSize"){if(posts)style.postTextureKnotSize=Mathf.Clamp(Mathf.RoundToInt(v),1,6);else style.textureKnotSize=Mathf.Clamp(Mathf.RoundToInt(v),1,6);}
                        else if(parts[0]=="textureNoise"){if(posts)style.postTextureNoise=Mathf.Clamp(Mathf.RoundToInt(v),1,10);else style.textureNoise=Mathf.Clamp(Mathf.RoundToInt(v),1,10);}
                        else if(parts[0]=="textureWave"){if(posts)style.postTextureWave=Mathf.Clamp(Mathf.RoundToInt(v),1,6);else style.textureWave=Mathf.Clamp(Mathf.RoundToInt(v),1,6);}
                        else if(parts[0]=="textureSharp"){if(posts)style.postTextureSharp=Mathf.Clamp(Mathf.RoundToInt(v),1,6);else style.textureSharp=Mathf.Clamp(Mathf.RoundToInt(v),1,6);}
                        else if(posts)style.postTextureScale=v;else style.textureScale=v;
                        style.Ensure();
                        RememberStyle();RememberActive();
                        break;
                    }
                    int custom=textureEdit-TextureStyles.PresetCount;
                    if(custom<0||custom>=customTextures.Count)break;
                    var edited=customTextures[custom];
                    if(parts[0]=="textureGrain")edited.grain=Mathf.Clamp(Mathf.RoundToInt(v),1,4);
                    else if(parts[0]=="textureKnots")edited.knots=Mathf.Clamp(Mathf.RoundToInt(v),0,5);
                    else if(parts[0]=="textureKnotSize")edited.knotSize=Mathf.Clamp(Mathf.RoundToInt(v),1,6);
                    else if(parts[0]=="textureNoise")edited.noise=Mathf.Clamp(Mathf.RoundToInt(v),1,10);
                    else if(parts[0]=="textureWave")edited.wave=Mathf.Clamp(Mathf.RoundToInt(v),1,6);
                    else if(parts[0]=="textureSharp")edited.sharp=Mathf.Clamp(Mathf.RoundToInt(v),1,6);
                    else edited.scale=v;
                    TextureStyles.Clamp(edited);
                    TouchTextureUsers(textureEdit);
                    SaveTextures();
                    break;
                case "edge":ChangeSnap(Game.Tools.Snap.ExistingGeometry);break;
                case "road":ChangeSnap(Game.Tools.Snap.NetSide);break;
                case "objectSide":ChangeSnap(Game.Tools.Snap.ObjectSide);break;
                case "zone":ChangeSnap(Game.Tools.Snap.ZoneGrid);break;
                case "right":ChangeSnap(Game.Tools.Snap.StraightDirection);break;
                case "magnet":magnet=!magnet;break;
                case "lengthStep":lengthStep=Mathf.Clamp(Mathf.RoundToInt(v),1,6);grid=true;break;
                case "grid":grid=!grid;break;
                case "guides":ChangeSnap(Game.Tools.Snap.GuideLines);break;
                case "angle45":angle45=!angle45;break;
            }
            RememberStyle();
            RememberActive();
            if(parts[0]=="park"||parts[0]=="attraction"||parts[0]=="leisure"||parts[0]=="coverage"||parts[0]=="capacity"||parts[0]=="wellbeing")SyncPark(style);
            dirty=true;
        }
        // The lowest deck of a pier, or with a side of 1 the highest.
        static float Reach(Plan plan,int side){
            float level=plan.Level(0);
            for(int i=1;i<plan.parts.Count;i++)level=side<0?Mathf.Min(level,plan.Level(i)):Mathf.Max(level,plan.Level(i));
            return level;
        }
        internal ZoneLayout zonePreview;
        void PreviewZones(Plan plan,List<Link> links){
            zonePreview=null;
            if(plan.parts.Count==0||plan.parts.Exists(p=>p.points.Count<3||p.style.Error(p.points)!=null))return;
            try{zonePreview=ZoneLayout.Create(plan,style.park,links??Links(plan));}
            catch(System.Exception e){PierLog.Error(e);}
        }
        void SetParkStat(string id,float v){
            var quote=ParkQuote.Calculate(LivePlan(true),style);
            if(id=="wellbeing"){
                float next=v<=0?0:Mathf.Clamp(Mathf.Round(v*2)/2f,1,30);
                style.wellbeing=next<=0||Mathf.Abs(next-quote.wellbeingSuggested)<.01f?0:next;
                return;
            }
            int suggested=id=="leisure"?quote.leisureSuggested:id=="coverage"?quote.coverageSuggested:id=="capacity"?quote.capacitySuggested:quote.attractionSuggested;
            int min=id=="leisure"?1:id=="coverage"?250:id=="capacity"?100:1;
            int max=id=="leisure"?300:id=="coverage"?20000:id=="capacity"?50000:100;
            int step=id=="coverage"||id=="capacity"?50:1;
            int nextValue=v<=0?0:Mathf.Clamp(Mathf.RoundToInt(v/step)*step,min,max);
            if(nextValue==suggested)nextValue=0;
            if(id=="leisure")style.leisure=nextValue;
            else if(id=="coverage")style.coverage=nextValue;
            else if(id=="capacity")style.capacity=nextValue;
            else style.attraction=nextValue;
        }
    }
}


