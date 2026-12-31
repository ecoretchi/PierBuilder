using System;
using System.Collections.Generic;
using System.IO;
using Game.SceneFlow;
using Newtonsoft.Json;

namespace PierBuilder
{
    // The mod speaks the language of the game if lang/<language>.json is built into the DLL, otherwise English.
    internal static class Language
    {
        const string Common="en",Own="ru";
        static string locale;
        // For the panel: the dictionary, or an empty object for Russian.
        internal static string Json {get;private set;}="{}";

        // True when the player has chosen another language.
        internal static bool Follow(){
            var now=GameManager.instance?.localizationManager?.activeLocaleId;
            if(string.IsNullOrEmpty(now)||now==locale)return false;
            locale=now;
            try{var words=For(now);Json=words==null?"{}":JsonConvert.SerializeObject(new{words});Words.Load(words);}
            catch(Exception ex){PierLog.Error(ex);Json="{}";Words.Load(null);}
            return true;
        }
        // Null means Russian, which needs no dictionary.
        internal static Dictionary<string,string> For(string id){
            var tongue=id.Split('-')[0].ToLowerInvariant();
            return tongue==Own?null:Read(id)??Read(tongue)??Read(Common);
        }
        static Dictionary<string,string> Read(string name){
            using(var stream=typeof(Language).Assembly.GetManifestResourceStream("PierBuilder.lang."+name+".json")){
                if(stream==null)return null;
                using(var reader=new StreamReader(stream))return JsonConvert.DeserializeObject<Dictionary<string,string>>(reader.ReadToEnd());
            }
        }
    }
}
