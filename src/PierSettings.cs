using System;
using System.Collections.Generic;
using Colossal.IO.AssetDatabase;
using Colossal.Json;
using Colossal.Localization;
using Game.Modding;
using Game.SceneFlow;
using Game.Settings;
using Game.UI;
using Game.UI.Localization;
using UnityEngine;

namespace PierBuilder
{
    // The mod's page in the game's options: how boats and pontoons rock, the last refusal and the log file.
    // The game keeps the values in ModsSettings/PierBuilder, one for all cities.
    [FileLocation("ModsSettings/PierBuilder/PierBuilder")]
    public sealed class PierSettings : ModSetting
    {
        internal static string Last="";
        static PierSettings current;
        internal static int Speed=>current?.BoatSpeed??Rocking.UsualSpeed;
        internal static int Amount=>current?.BoatAmount??Rocking.UsualAmount;
        internal static float Heave=>(current?.PontoonHeave??Rocking.UsualHeave)*.01f;
        public PierSettings(IMod mod):base(mod){SetDefaults();}
        public override void SetDefaults(){BoatSpeed=Rocking.UsualSpeed;BoatAmount=Rocking.UsualAmount;PontoonHeave=Rocking.UsualHeave;}
        [SettingsUISlider(min=0,max=100,step=5,unit=Unit.kPercentage)]
        public int BoatSpeed{get;set;}
        [SettingsUISlider(min=0,max=100,step=5,unit=Unit.kPercentage)]
        public int BoatAmount{get;set;}
        [SettingsUISlider(min=0,max=Rocking.MostHeave,step=1,unit=Unit.kInteger)]
        public int PontoonHeave{get;set;}
        [Exclude]
        public string LastRefusal=>Words.Of(Last.Length==0?"Отказов не было":Last);
        [SettingsUIButton]
        public bool OpenLog{set{Application.OpenURL(new Uri(Application.persistentDataPath+"/Logs/PierBuilder.log").AbsoluteUri);}}

        internal void Install(IMod mod){
            RegisterInOptionsUI();
            var words=new Dictionary<string,string>{
                [GetSettingsLocaleID()]="PierBuilder",
                [GetOptionLabelLocaleID(nameof(BoatSpeed))]="Скорость качания судов",
                [GetOptionDescLocaleID(nameof(BoatSpeed))]="Как быстро качаются суда у всех пирсов. При 0 % они стоят неподвижно.",
                [GetOptionLabelLocaleID(nameof(BoatAmount))]="Амплитуда качания судов",
                [GetOptionDescLocaleID(nameof(BoatAmount))]="Как сильно качаются суда у всех пирсов. При 0 % они стоят неподвижно.",
                [GetOptionLabelLocaleID(nameof(PontoonHeave))]="Высота качания понтонов, см",
                [GetOptionDescLocaleID(nameof(PontoonHeave))]="На сколько сантиметров понтоны поднимаются и опускаются на волнах. При 0 они стоят неподвижно. Большие и низкие понтоны качаются слабее.",
                [GetOptionLabelLocaleID(nameof(LastRefusal))]="Последний отказ",
                [GetOptionDescLocaleID(nameof(LastRefusal))]="Почему пирс или парк не создался в последний раз после запуска игры.",
                [GetOptionLabelLocaleID(nameof(OpenLog))]="Открыть журнал",
                [GetOptionDescLocaleID(nameof(OpenLog))]="Открывает файл PierBuilder.log. В нём записаны причины всех отказов."
            };
            var manager=GameManager.instance.localizationManager;
            foreach(var locale in manager.GetSupportedLocales()){
                var spoken=Language.For(locale);
                if(spoken==null){manager.AddSource(locale,new MemorySource(words));continue;}
                var page=new Dictionary<string,string>();
                foreach(var pair in words)page[pair.Key]=spoken.TryGetValue(pair.Value,out var word)?word:pair.Value;
                manager.AddSource(locale,new MemorySource(page));
            }
            current=this;
            AssetDatabase.global.LoadSettings("PierBuilder",this,new PierSettings(mod));
        }
    }
    internal static class Refusal
    {
        internal static void Show(string title,string reason){
            PierSettings.Last=reason;
            title=Words.Of(title);reason=Words.Of(reason);
            PierLog.Warn(title+": "+reason);
            GameManager.instance.userInterface.appBindings.ShowMessageDialog(
                new MessageDialog(LocalizedString.Value(title),LocalizedString.Value(reason),LocalizedString.Id("Common.OK")),null);
        }
    }
}
