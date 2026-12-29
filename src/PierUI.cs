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
        ValueBinding<string> binding;
        string previous;
        protected override void OnCreate(){
            base.OnCreate();
            AddBinding(binding=new ValueBinding<string>("PierBuilder","state","{}"));
            AddBinding(new TriggerBinding<string>("PierBuilder","action",Dispatch));
        }
        void Dispatch(string action){
            var t=PierTool.Instance;
            if(t!=null && t.Ready)t.Command(action);
        }
        protected override void OnUpdate(){
            base.OnUpdate();
            var t=PierTool.Instance;
            string json=t!=null && t.Ready?t.State():"{}";
            if(json!=previous){binding.Update(json);previous=json;}
        }
    }
    [System.Serializable] class ContourMark { public string name; public bool on; }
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
            public int benches,seats,piles,deckCost,railCost,furnitureCost;
            public bool unlimited;
            public float area,height;
            public string status,surface;
            public Style style;
            public RailChoice[] railTypes;
            public int deleteContour;
            public ContourMark[] contours;
            public bool pathMode;
            public float pathWidth;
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
        }
        List<WoodPair> woodStyles;
        string[] woodNames;
        Style[] woodTemplates;
        int woodSlot=-1;
        int readyWood=1;
        bool makingStyle;
        string namingKind;
        int namingIndex=-1;
        List<TextureCard> customTextures;
        int textureEdit=-1;
        string textureSide;
        void ReadyStyles(){
            if(woodStyles==null)woodStyles=WoodStyles.Load(WoodStyles.DefaultPath,out woodNames,out woodTemplates);
            if(woodNames==null)woodNames=WoodStyles.DefaultWoodNames();
            if(woodTemplates==null)woodTemplates=WoodStyles.FreshTemplates();
        }
        void SaveStyles()=>WoodStyles.Save(WoodStyles.DefaultPath,woodStyles,woodNames,woodTemplates);
        void ReadyTextures(){if(customTextures==null)customTextures=TextureStyles.Load(TextureStyles.DefaultPath);}
        void SaveTextures()=>TextureStyles.Save(TextureStyles.DefaultPath,customTextures);
        TextureCard[] TextureCards(){ReadyTextures();return TextureStyles.Cards(customTextures);}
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
            void Paint(Style target){
                if(target==null)return;
                target.Ensure();
                if(target.textureSlot==slot)TextureStyles.Apply(target,card,slot,false);
            }
            Paint(style);
            if(store!=null)foreach(var pier in store.Items){
                Paint(pier.Style);
                if(pier.Plan?.parts!=null)foreach(var part in pier.Plan.parts)Paint(part.style);
                RedrawPier(pier);
            }
            ReadyStyles();
            if(woodStyles!=null)foreach(var item in woodStyles)Paint(item?.style);
            if(woodTemplates!=null)foreach(var item in woodTemplates)Paint(item);
        }
        void RedrawPier(Pier item){
            if(item==null||store==null||mats==null)return;
            try{
                var view=store.View(item);
                var heights=terrain.GetHeightData(true);
                bool network=item.Style!=null&&item.Style.rail&&!RailPath.CustomFenceType(item.Style.railFence);
                System.Func<int,UnityEngine.Vector2,UnityEngine.Vector2,bool> benches=null;
                if(surfaces!=null&&surfaces.TryGetValue(item.Id,out var area))benches=BenchFactory(area,item.Plan.height);
                view.Draw(item.Plan,q=>Game.Simulation.TerrainUtils.SampleHeight(ref heights,new Unity.Mathematics.float3(q.x,item.Plan.height,q.y)),benches,!network);
            }catch(System.Exception error){PierLog.Warn("texture redraw: "+error.Message);}
        }
        void ShiftTextureUsers(int removed){
            void Shift(Style target){
                if(target==null)return;
                target.Ensure();
                bool deck=target.textureSlot==removed;
                TextureStyles.ShiftSlot(ref target.textureSlot,removed);
                TextureStyles.ShiftSlot(ref target.postTextureSlot,removed);
                if(deck)ApplyTextureSlot(target,0,false);
            }
            Shift(style);
            if(store!=null)foreach(var pier in store.Items){
                Shift(pier.Style);
                if(pier.Plan?.parts!=null)foreach(var part in pier.Plan.parts)Shift(part.style);
                RedrawPier(pier);
            }
            ReadyStyles();
            if(woodStyles!=null)foreach(var item in woodStyles)Shift(item?.style);
            if(woodTemplates!=null)foreach(var item in woodTemplates)Shift(item);
        }
        void MatchCard(){
            ReadyStyles();
            style.Ensure();
            if(style.Boards()>1){
                woodSlot=WoodStyles.Find(woodStyles,style);
                readyWood=-1;
            }else{
                woodSlot=-1;
                readyWood=Mathf.Clamp(style.color,0,Style.LastColor);
            }
            makingStyle=false;
        }
        void RememberStyle(){
            ReadyStyles();
            if(woodSlot>=0&&woodSlot<woodStyles.Count){
                string keep=woodStyles[woodSlot].name;
                var saved=WoodStyles.Capture(style);
                saved.name=string.IsNullOrEmpty(keep)?WoodStyles.FallbackName(saved):keep;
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
            for(int i=0;i<marks.Length;i++)marks[i]=new ContourMark{name=(i+1).ToString(),on=selected==null&&i==activeContour};
            if(current.park)parks?.Ready(quote);
            return Newtonsoft.Json.JsonConvert.SerializeObject(new UiState{
                warning=GateWarning(),benches=selected==null?0:store.View(selected).Benches,seats=selected==null?0:store.View(selected).Seats,piles=selected==null?0:store.View(selected).Piles,
                deckCost=quote.deckCost,railCost=quote.railCost,furnitureCost=quote.furnitureCost,
                service=ServiceStatus(),price=quote.price,due=UnityEngine.Mathf.Max(0,quote.price-Paid()),upkeep=quote.upkeep,leisure=quote.leisure,attraction=quote.attraction,appealMax=quote.attractionMax,wellbeing=quote.wellbeing,coverage=quote.coverage,capacity=quote.capacity,unlimited=FreePlay(),
                attractionSuggested=quote.attractionSuggested,leisureSuggested=quote.leisureSuggested,wellbeingSuggested=quote.wellbeingSuggested,coverageSuggested=quote.coverageSuggested,capacitySuggested=quote.capacitySuggested,
                attractionMin=quote.attractionMin,attractionMax=quote.attractionMax,leisureMin=quote.leisureMin,leisureMax=quote.leisureMax,wellbeingMin=quote.wellbeingMin,wellbeingMax=quote.wellbeingMax,coverageMin=quote.coverageMin,coverageMax=quote.coverageMax,capacityMin=quote.capacityMin,capacityMax=quote.capacityMax,
                liftCm=liftCm,liftStep=LiftSteps[liftIndex],lengthStep=lengthStep,placing=placing,confirming=confirming,confirmReset=confirmReset,fromBulldozer=bulldozer!=null,drawing=DrawingEnabled,active=Active,editing=Editing,editNodes=EditNodes,right=right,grid=grid,magnet=magnet,guides=guides,angle45=angle45,
                edge=EnabledSnap(Game.Tools.Snap.ExistingGeometry),road=EnabledSnap(Game.Tools.Snap.NetSide),
                objectSide=EnabledSnap(Game.Tools.Snap.ObjectSide),zone=EnabledSnap(Game.Tools.Snap.ZoneGrid),
                selected=selected?.Id??0,count=selected?.Plan.Nodes()??NodeTotal,
                area=selected?.Area??quote.area,height=selected?.Plan.height??draft.height,
                status=Status,surface=SurfaceStatus(),style=selected?.Style??style,railTypes=RailChoices(),styles=woodStyles.ToArray(),woodNames=woodNames,makingStyle=makingStyle,styleSlot=woodSlot,readyWood=readyWood,namingKind=namingKind,namingIndex=namingIndex,
                deleteContour=removingContour+1,contours=marks,pathMode=pathMode,pathWidth=pathWidth,
                textures=TextureCards(),textureEdit=textureEdit,textureSide=textureSide
            });
        }
        internal void Command(string command){
            if(command=="over"||command=="out"){Controller.hover=command=="over";return;}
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


                }
                return;
            }
            if(command=="zonePreview"){PreviewZones();return;}
            var parts=command.Split(':');
            if(command=="newStyle"){
                ReadyStyles();
                RememberStyle();
                Style source=style;
                if(woodSlot>=0&&woodSlot<woodStyles.Count&&woodStyles[woodSlot].style!=null)source=woodStyles[woodSlot].style;
                var created=WoodStyles.Capture(source);
                created.name=WoodStyles.NextName(woodStyles);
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
                if(woodSlot==drop){woodSlot=-1;makingStyle=false;readyWood=style.Boards()>1?-1:Mathf.Clamp(style.color,0,Style.LastColor);}
                else if(woodSlot>drop)woodSlot--;
                if(namingKind=="style"){
                    if(namingIndex==drop){namingKind=null;namingIndex=-1;}
                    else if(namingIndex>drop)namingIndex--;
                }
                SaveStyles();dirty=true;return;
            }
            if(parts[0]=="removeContour"&&parts.Length==2&&int.TryParse(parts[1],out int removeIndex)){AskContourRemoval(removeIndex);return;}
            if(parts[0]=="contour"&&parts.Length>1&&int.TryParse(parts[1],out int contour)){ChooseContour(contour);return;}
            if(command=="path"){
                pathMode=!pathMode;
                if(pathMode){DrawingEnabled=true;draft.points.Clear();}
                dirty=true;return;
            }
            if(parts[0]=="pathWidth"&&parts.Length>1&&float.TryParse(parts[1],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out float wide)){
                pathWidth=Mathf.Clamp(wide,1f,8f);dirty=true;return;
            }
            if(command=="closeTexture"){textureEdit=-1;textureSide=null;dirty=true;return;}
            if((parts[0]=="pickTexture"||parts[0]=="addTexture"||parts[0]=="dropTexture"||parts[0]=="editTexture")&&parts.Length>1){
                bool posts=false;
                style.Ensure();
                ReadyTextures();
                if(parts[0]=="pickTexture"&&parts.Length>2&&int.TryParse(parts[2],out int pick)){
                    var cards=TextureCards();
                    if(pick<0||pick>=cards.Length)return;
                    ApplyTextureSlot(style,pick,posts);
                    textureSide=posts?"post":"deck";
                    RememberStyle();RememberActive();dirty=true;return;
                }
                if(parts[0]=="addTexture"){
                    var created=TextureStyles.Capture(style,posts);
                    created.preset=false;created.photo=0;created.name=TextureStyles.NextName(customTextures);
                    TextureStyles.Clamp(created);
                    customTextures.Add(created);
                    int textureSlot=TextureStyles.PresetCount+customTextures.Count-1;
                    ApplyTextureSlot(style,textureSlot,posts);
                    textureEdit=customTextures.Count-1;textureSide=posts?"post":"deck";
                    SaveTextures();RememberStyle();RememberActive();dirty=true;return;
                }
                if(parts[0]=="dropTexture"){
                    int dropSlot=posts?style.postTextureSlot:style.textureSlot;
                    int custom=dropSlot-TextureStyles.PresetCount;
                    if(custom<0||custom>=customTextures.Count)return;
                    customTextures.RemoveAt(custom);
                    ShiftTextureUsers(dropSlot);
                    if(textureEdit==custom){textureEdit=-1;textureSide=null;}
                    else if(textureEdit>custom)textureEdit--;
                    SaveTextures();RememberStyle();RememberActive();dirty=true;return;
                }
                if(parts[0]=="editTexture"&&parts.Length>2&&int.TryParse(parts[2],out int edit)){
                    int custom=edit-TextureStyles.PresetCount;
                    if(custom<0||custom>=customTextures.Count)return;
                    ApplyTextureSlot(style,edit,posts);
                    textureEdit=custom;textureSide=posts?"post":"deck";
                    RememberStyle();RememberActive();dirty=true;return;
                }
                return;
            }
            if(parts[0]=="railType"&&parts.Length>1&&RailPath.SelectableFence(parts[1])){
                style.rail=true;style.railFence=parts[1];
                if(RailPath.BalusterFence(style.railFence)){if(style.railStep>.4f)style.railStep=.16f;}
                else if(RailPath.CustomFenceType(style.railFence)&&style.railStep<.8f)style.railStep=2.2f;
                style.Ensure();RememberStyle();dirty=true;return;
            }
            float v=0;
            if(parts.Length>1 && (!float.TryParse(parts[1],NumberStyles.Float,CultureInfo.InvariantCulture,out v)||float.IsNaN(v)||float.IsInfinity(v)))return;
            switch(parts[0]){
                case "finish":requestFinish=true;break;
                case "entrance":SetPlacement(!placing);break;
                case "nodes":
                    if(placing)SetPlacement(false);
                    pathMode=false;
                    if(Editing)ToggleNodes();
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
                case "walkWidth":style.walkWidth=Mathf.Clamp(Mathf.Round(v*2f)/2f,1,10);SyncPark(style);PreviewZones();return;
                case "tileSize":style.tileSize=Style.SnapTileSize(v);SyncPark(style);PreviewZones();return;
                case "entryWidth":style.entryWidth=Mathf.Clamp(v,1,12);break;
                case "seating":if(v==1||v==2||v==4||v==8)style.seating^=(int)v;break;
                case "randomSeats":
                    style.randomSeats=!style.randomSeats;
                    if(style.randomSeats)style.furnitureSeed=System.Environment.TickCount;
                    break;
                case "railHeight":style.railHeight=Mathf.Clamp(v,.5f,1.6f);break;
                case "railStep":style.railStep=RailPath.BalusterFence(style.railFence)?Mathf.Clamp(v,.08f,.4f):Mathf.Clamp(v,.8f,4f);break;
                case "seatSpacing":style.seatSpacing=Mathf.Clamp(v,2.5f,15);break;
                case "skipChance":style.Ensure();style.skipChance=Mathf.Clamp(Mathf.RoundToInt(v),0,100);style.skipChanceSet=true;break;
                case "width":style.width=Style.Centimeters(v,20,150);break;
                case "gap":style.gap=Style.Centimeters(v,1,10);break;
                case "tone":style.tone=Mathf.RoundToInt(Mathf.Clamp(v,-70,50));break;
                case "shade":style.shade=Mathf.RoundToInt(Mathf.Clamp(v,0,200));style.shadePercent=true;break;
                case "shade2":style.shade2=Mathf.RoundToInt(Mathf.Clamp(v,0,200));style.shadePercent=true;break;
                case "shade3":style.shade3=Mathf.RoundToInt(Mathf.Clamp(v,0,200));style.shadePercent=true;break;
                case "rim":style.rim=Mathf.Clamp(v,0,1.5f);break;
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
                case "textureTurn":style.textureTurn=!style.textureTurn;break;
                case "postTextureTurn":style.Ensure();style.postTextureTurn=!style.postTextureTurn;break;
                case "textureGrain":
                case "textureKnots":
                case "textureNoise":
                case "textureWave":
                case "textureSharp":
                case "textureScale":
                    ReadyTextures();
                    if(textureEdit<0||textureEdit>=customTextures.Count)break;
                    var edited=customTextures[textureEdit];
                    if(parts[0]=="textureGrain")edited.grain=Mathf.Clamp(Mathf.RoundToInt(v),1,4);
                    else if(parts[0]=="textureKnots")edited.knots=Mathf.Clamp(Mathf.RoundToInt(v),0,5);
                    else if(parts[0]=="textureNoise")edited.noise=Mathf.Clamp(Mathf.RoundToInt(v),1,6);
                    else if(parts[0]=="textureWave")edited.wave=Mathf.Clamp(Mathf.RoundToInt(v),1,6);
                    else if(parts[0]=="textureSharp")edited.sharp=Mathf.Clamp(Mathf.RoundToInt(v),1,6);
                    else edited.scale=v;
                    TextureStyles.Clamp(edited);
                    TouchTextureUsers(TextureStyles.PresetCount+textureEdit);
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
        internal ZoneLayout zonePreview;
        void PreviewZones(){
            zonePreview=null;
            var plan=LivePlan(true);
            if(plan.parts.Count==0||plan.parts.Exists(p=>p.points.Count<3||p.style.Error(p.points)!=null))return;
            try{zonePreview=ZoneLayout.Create(plan,style.park);}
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


