using System;
using System.Collections.Generic;
using Colossal.Localization;
using Game.Modding;
using Game.SceneFlow;
using Game.Settings;
using Game.UI;
using Game.UI.Localization;
using UnityEngine;

namespace PierBuilder
{
    // The mod's page in the game's options: the last refusal and the log file.
    public sealed class PierSettings : ModSetting
    {
        internal static string Last="";
        public PierSettings(IMod mod):base(mod){}
        public override void SetDefaults(){}
        public string LastRefusal=>Last.Length==0?"Отказов не было":Last;
        [SettingsUIButton]
        public bool OpenLog{set{Application.OpenURL(new Uri(Application.persistentDataPath+"/Logs/PierBuilder.log").AbsoluteUri);}}

        internal void Install(){
            RegisterInOptionsUI();
            var words=new Dictionary<string,string>{
                [GetSettingsLocaleID()]="PierBuilder",
                [GetOptionLabelLocaleID(nameof(LastRefusal))]="Последний отказ",
                [GetOptionDescLocaleID(nameof(LastRefusal))]="Почему пирс или парк не создался в последний раз после запуска игры.",
                [GetOptionLabelLocaleID(nameof(OpenLog))]="Открыть журнал",
                [GetOptionDescLocaleID(nameof(OpenLog))]="Открывает файл PierBuilder.log. В нём записаны причины всех отказов."
            };
            // The mod speaks Russian only, so the page reads the same under every game language.
            var manager=GameManager.instance.localizationManager;
            foreach(var locale in manager.GetSupportedLocales())manager.AddSource(locale,new MemorySource(words));
        }
    }
    internal static class Refusal
    {
        internal static void Show(string title,string reason){
            PierSettings.Last=reason;
            PierLog.Warn(title+": "+reason);
            GameManager.instance.userInterface.appBindings.ShowMessageDialog(
                new MessageDialog(LocalizedString.Value(title),LocalizedString.Value(reason),LocalizedString.Id("Common.OK")),null);
        }
    }
}
