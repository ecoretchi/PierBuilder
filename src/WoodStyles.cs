using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PierBuilder
{
    [Serializable]
    internal sealed class WoodPair
    {
        public int color, color2, color3;
        public bool twoBoards=true, threeBoards;
        public string name;
        public Style style;
    }

    [Serializable]
    internal sealed class WoodLibrary
    {
        public string[] woods;
        public List<WoodPair> styles;
        public Style[] templates;
    }

    internal static class WoodStyles
    {
        internal static string DefaultPath=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),@"AppData\LocalLow\Colossal Order\Cities Skylines II\Mods\PierBuilder\wood-styles.json");

        internal static string[] DefaultWoodNames(){
            var names=new string[Style.Names.Length];
            Array.Copy(Style.Names,names,names.Length);
            return names;
        }

        internal static List<WoodPair> Load(string path)=>Load(path,out _,out _);

        internal static List<WoodPair> Load(string path,out string[] woods)=>Load(path,out woods,out _);

        internal static List<WoodPair> Load(string path,out string[] woods,out Style[] templates){
            woods=DefaultWoodNames();
            templates=FreshTemplates();
            var styles=new List<WoodPair>();
            try{
                if(string.IsNullOrEmpty(path)||!File.Exists(path))return styles;
                var token=JToken.Parse(File.ReadAllText(path));
                List<WoodPair> loaded=null;
                if(token is JArray)loaded=token.ToObject<List<WoodPair>>();
                else if(token is JObject){
                    var library=token.ToObject<WoodLibrary>();
                    loaded=library?.styles;
                    woods=MergeWoodNames(library?.woods);
                    templates=MergeTemplates(library?.templates);
                }
                if(loaded==null)return styles;
                foreach(var item in loaded){
                    if(item==null)continue;
                    var saved=item.style??new Style{color=item.color,color2=item.color2,color3=item.color3,twoBoards=item.twoBoards||item.color!=item.color2,threeBoards=item.threeBoards};
                    saved.Ensure();
                    saved.entries=null;
                    var pair=Capture(saved);
                    pair.name=CleanName(item.name);
                    if(pair.name.Length==0)pair.name=FallbackName(pair);
                    styles.Add(pair);
                }
            }catch(Exception error){PierLog.Warn("wood styles: "+error.Message);}
            return styles;
        }

        internal static void Save(string path,List<WoodPair> styles)=>Save(path,styles,null,null);

        internal static void Save(string path,List<WoodPair> styles,string[] woods)=>Save(path,styles,woods,null);

        internal static void Save(string path,List<WoodPair> styles,string[] woods,Style[] templates){
            try{
                var folder=Path.GetDirectoryName(path);
                if(!string.IsNullOrEmpty(folder))Directory.CreateDirectory(folder);
                File.WriteAllText(path,JsonConvert.SerializeObject(new WoodLibrary{woods=MergeWoodNames(woods),styles=styles??new List<WoodPair>(),templates=MergeTemplates(templates)}));
            }catch(Exception error){PierLog.Warn("wood styles save: "+error.Message);}
        }

        internal static Style FreshWood(int wood){
            wood=Math.Max(0,Math.Min(Style.Names.Length-1,wood));
            var style=new Style{color=wood,color2=wood,color3=wood,twoBoards=false,threeBoards=false};
            style.Ensure();
            return style;
        }

        internal static Style[] FreshTemplates(){
            var templates=new Style[Style.Names.Length];
            for(int i=0;i<templates.Length;i++)templates[i]=FreshWood(i);
            return templates;
        }

        internal static Style[] MergeTemplates(Style[] saved){
            var templates=FreshTemplates();
            if(saved==null)return templates;
            for(int i=0;i<templates.Length&&i<saved.Length;i++){
                if(saved[i]==null)continue;
                var copy=saved[i].Copy();
                copy.entries=null;
                copy.color=i;copy.color2=i;copy.color3=i;copy.twoBoards=false;copy.threeBoards=false;
                copy.Ensure();
                templates[i]=copy;
            }
            return templates;
        }

        internal static Style ApplyWood(Style[] templates,int wood,Style current){
            wood=Math.Max(0,Math.Min(Style.Names.Length-1,wood));
            var saved=templates!=null&&wood<templates.Length&&templates[wood]!=null?templates[wood]:FreshWood(wood);
            var next=Apply(new WoodPair{color=wood,color2=wood,color3=wood,twoBoards=false,threeBoards=false,style=saved},current);
            next.color=wood;next.color2=wood;next.color3=wood;next.twoBoards=false;next.threeBoards=false;
            next.Ensure();
            return next;
        }

        internal static WoodPair Capture(Style style){
            var copy=style.Copy();
            copy.entries=null;
            copy.Ensure();
            return new WoodPair{color=copy.color,color2=copy.color2,color3=copy.color3,twoBoards=copy.twoBoards,threeBoards=copy.threeBoards,style=copy};
        }

        internal static Style Apply(WoodPair item,Style current){
            var next=(item?.style??new Style{color=item?.color??1,color2=item?.color2??1,color3=item?.color3??1,twoBoards=item!=null&&item.twoBoards,threeBoards=item!=null&&item.threeBoards}).Copy();
            next.entries=current?.entries;
            next.openEntry=current!=null&&current.openEntry;
            next.entryEdge=current?.entryEdge??0;
            next.entryT=current?.entryT??.5f;
            next.walking=current==null||current.walking;
            if(current!=null){
                next.park=current.park;
                next.walkWidth=current.walkWidth;next.tileSize=current.tileSize;
                next.attraction=current.attraction;
                next.leisure=current.leisure;
                next.coverage=current.coverage;
                next.capacity=current.capacity;
                next.wellbeing=current.wellbeing;
            }
            next.Ensure();
            return next;
        }

        internal static string CleanName(string name){
            if(string.IsNullOrEmpty(name))return "";
            name=name.Trim().Replace("\r","").Replace("\n","");
            return name.Length<=32?name:name.Substring(0,32);
        }

        internal static string FallbackName(WoodPair item){
            int color=Math.Max(0,Math.Min(Style.Names.Length-1,item?.color??1));
            int color2=Math.Max(0,Math.Min(Style.Names.Length-1,item?.color2??color));
            int color3=Math.Max(0,Math.Min(Style.Names.Length-1,item?.color3??color2));
            if(item==null||(!item.twoBoards&&!item.threeBoards))return Style.Names[color];
            if(item.threeBoards)return Style.Names[color]+" / "+Style.Names[color2]+" / "+Style.Names[color3];
            if(color==color2)return Style.Names[color];
            return Style.Names[color]+" / "+Style.Names[color2];
        }

        internal static string NextName(List<WoodPair> styles){
            const string basis="Новый стиль";
            if(!NameTaken(styles,basis))return basis;
            for(int i=2;i<100;i++){
                string name=basis+" "+i;
                if(!NameTaken(styles,name))return name;
            }
            return basis;
        }

        internal static string[] MergeWoodNames(string[] woods){
            var names=DefaultWoodNames();
            if(woods==null)return names;
            for(int i=0;i<names.Length&&i<woods.Length;i++){
                string name=CleanName(woods[i]);
                if(name.Length>0)names[i]=name;
            }
            return names;
        }

        static bool NameTaken(List<WoodPair> styles,string name){
            if(styles==null)return false;
            foreach(var item in styles)if(item!=null&&item.name==name)return true;
            return false;
        }

        internal static int Find(List<WoodPair> styles,Style style){
            if(styles==null||style==null)return -1;
            for(int i=0;i<styles.Count;i++){
                var item=styles[i];
                if(item==null||item.color!=style.color||item.twoBoards!=style.twoBoards||item.threeBoards!=style.threeBoards)continue;
                if(style.twoBoards&&item.color2!=style.color2)continue;
                if(style.threeBoards&&item.color3!=style.color3)continue;
                return i;
            }
            return -1;
        }
    }
}
