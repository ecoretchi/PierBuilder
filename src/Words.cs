using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace PierBuilder
{
    // The mod is written in Russian. A text is translated only where it is shown, so what is saved and compared stays the same in every language.
    // lang/<language>.json holds whole texts and forms like "До тропы {0}, для перехода нужно {1}".
    // {0#} takes only what begins with a digit, so that "Вход {0#}" leaves a name like "Вход в порт" alone.
    // The panel does the same with the same dictionary, see `say` in UI/PierBuilder.mjs. Tests/words.json keeps the two alike.
    internal static class Words
    {
        sealed class Form { public Regex ask; public string say; public int weight; }
        static readonly Regex Russian=new Regex("[А-Яа-яЁё]"),Comma=new Regex("(\\d),(\\d)"),Hole=new Regex("\\{(\\d)(#?)\\}");
        static Dictionary<string,string> exact;
        static readonly List<Form> forms=new List<Form>();
        static readonly Dictionary<string,string> known=new Dictionary<string,string>();

        // Null brings the Russian back.
        internal static void Load(Dictionary<string,string> words){
            exact=words;forms.Clear();known.Clear();
            if(words==null)return;
            foreach(var pair in words){
                if(!Hole.IsMatch(pair.Key))continue;
                var ask=new StringBuilder("^");int from=0,weight=0;
                foreach(Match hole in Hole.Matches(pair.Key)){
                    ask.Append(Regex.Escape(pair.Key.Substring(from,hole.Index-from))).Append(hole.Groups[2].Length>0?"([-+]?\\d.*?)":"(.+?)");
                    weight+=hole.Index-from;from=hole.Index+hole.Length;
                }
                weight+=pair.Key.Length-from;
                forms.Add(new Form{ask=new Regex(ask.Append(Regex.Escape(pair.Key.Substring(from))).Append("$").ToString(),RegexOptions.CultureInvariant|RegexOptions.Singleline),say=pair.Value,weight=weight});
            }
            // The form with the most words of its own is the closest one.
            forms.Sort((a,b)=>b.weight!=a.weight?b.weight.CompareTo(a.weight):string.CompareOrdinal(a.ask.ToString(),b.ask.ToString()));
        }
        // What is not in the dictionary, such as a name given by the player, stays as it is.
        internal static string Of(string text){
            if(exact==null||string.IsNullOrEmpty(text))return text;
            if(known.TryGetValue(text,out var before))return before;
            if(known.Count>2000)known.Clear();
            return known[text]=Russian.IsMatch(text)?Find(text)??text:text;
        }
        static string Find(string text){
            if(exact.TryGetValue(text,out var whole))return whole;
            var bare=text.Trim();
            if(bare.Length<text.Length){int at=text.IndexOf(bare,StringComparison.Ordinal);return text.Substring(0,at)+Of(bare)+text.Substring(at+bare.Length);}
            if(text.Contains(" · "))return string.Join(" · ",Array.ConvertAll(text.Split(new[]{" · "},StringSplitOptions.None),Of));
            var found=Fill(text);
            if(found!=null)return found;
            // In the middle of a sentence the same words begin with a small letter.
            string big=char.ToUpperInvariant(text[0])+text.Substring(1);
            if(big==text)return null;
            found=exact.TryGetValue(big,out whole)?whole:Fill(big);
            return found==null?null:char.ToLowerInvariant(found[0])+found.Substring(1);
        }
        static string Fill(string text){
            foreach(var form in forms){
                var match=form.ask.Match(text);
                if(match.Success)return Hole.Replace(form.say,hole=>Part(match.Groups[hole.Groups[1].Value[0]-'0'+1].Value));
            }
            return null;
        }
        static string Part(string text)=>Russian.IsMatch(text)?Of(text):Comma.Replace(text,"$1.$2");
    }
}
