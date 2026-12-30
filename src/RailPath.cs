using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal static class RailPath
    {
        internal const string DefaultFence="FenceCityParkHigh01";
        internal const string CustomFence="custom";
        internal const string CustomBaluster="customBaluster";
        internal const string CustomDiagonal="customDiagonal";
        internal static readonly string[] CustomFences={CustomFence,CustomBaluster,CustomDiagonal};
        internal static readonly string[] Preferred={
            "FenceCityParkHigh01","FenceCityParkLow01",
            "FenceResidentialLow01","FenceResidentialLow02","FenceResidentialHigh01","FenceResidentialHigh02",
            "FenceIndustrialLow01","FenceIndustrialLow02","FenceIndustrialHigh01","FenceIndustrialHigh02",
            "FenceNatureLow01","FenceNatureLow02","FenceZooLow01","FenceZooLow02","FenceZooHigh01","FenceZooHigh02","FenceZooHigh03",
            "FenceAmusementHigh01","FenceAmusementHigh02","FenceAmusementHigh03"
        };
        internal static bool NetworkFence(string name){
            if(string.IsNullOrEmpty(name)||name.IndexOf("Piece",StringComparison.Ordinal)>=0)return false;
            return name.StartsWith("Fence",StringComparison.Ordinal)
                ||name.StartsWith("NA_Fence",StringComparison.Ordinal)
                ||name.StartsWith("EU_Fence",StringComparison.Ordinal);
        }
        internal static bool CustomFenceType(string name)=>name==CustomFence||name==CustomBaluster||name==CustomDiagonal;
        internal static bool BalusterFence(string name)=>name==CustomBaluster;
        internal static bool DiagonalFence(string name)=>name==CustomDiagonal;
        internal static bool SelectableFence(string name)=>CustomFenceType(name)||NetworkFence(name);
        internal static string Label(string name){
            switch(name){
                case CustomFence:return "Кастомные перила";
                case CustomBaluster:return "Кастомные балясины";
                case CustomDiagonal:return "Кастомные диагонали";
                case "FenceCityParkHigh01":return "Парковые перила";
                case "FenceCityParkLow01":return "Низкие парковые перила";
                case "FenceResidentialLow01":return "Штакетник";
                case "FenceResidentialLow02":return "Низкая металлическая ограда";
                case "FenceResidentialHigh01":return "Высокий деревянный забор";
                case "FenceResidentialHigh02":return "Высокая металлическая ограда";
                case "FenceIndustrialLow01":return "Низкая промышленная деревянная";
                case "FenceIndustrialLow02":return "Низкая промышленная металлическая";
                case "FenceIndustrialHigh01":return "Сетка-рабица";
                case "FenceIndustrialHigh02":return "Высокая стальная ограда";
                case "FenceNatureLow01":return "Низкая природная ограда";
                case "FenceNatureLow02":return "Ограда для животных";
                case "FenceZooLow01":return "Низкая ограда зоопарка";
                case "FenceZooLow02":return "Низкие перила зоопарка";
                case "FenceZooHigh01":return "Высокая ограда зоопарка";
                case "FenceZooHigh02":return "Перила зоопарка";
                case "FenceZooHigh03":return "Высокие перила зоопарка";
                case "FenceAmusementHigh01":return "Ограда парка аттракционов";
                case "FenceAmusementHigh02":return "Фанерная ограда";
                case "FenceAmusementHigh03":return "Низкая ограда аттракционов";
                default:return name??DefaultFence;
            }
        }
        internal static string Icon(string name){
            switch(name){
                case CustomFence:return "rail";
                case CustomBaluster:return "customBaluster";
                case CustomDiagonal:return "customDiagonal";
                case "FenceCityParkHigh01":return "cityParkHigh";
                case "FenceCityParkLow01":return "cityParkLow";
                case "FenceResidentialLow01":return "picketLow";
                case "FenceResidentialLow02":return "metalLow";
                case "FenceResidentialHigh01":return "woodHigh";
                case "FenceResidentialHigh02":return "metalHigh";
                case "FenceIndustrialHigh01":return "chainHigh";
                case "FenceIndustrialHigh02":return "steelHigh";
                default:return "rail";
            }
        }
        // Continuous fence runs along the deck edge. Shared corners stay in one run so net nodes join.
        internal static List<List<Vector2>> Runs(List<Vector2> border,Style s,List<Vector2>[] shared=null){
            var runs=new List<List<Vector2>>();
            if(border==null||border.Count<3||s==null||!s.rail)return runs;
            s.Ensure(border.Count);
            List<Vector2> current=null;
            void Flush(){
                if(current!=null&&current.Count>=2)runs.Add(current);
                current=null;
            }
            void Add(Vector2 p){
                if(current==null){current=new List<Vector2>{p};return;}
                if((current[current.Count-1]-p).sqrMagnitude>1e-6f)current.Add(p);
            }
            for(int i=0;i<border.Count;i++){
                var a=border[i];var b=border[(i+1)%border.Count];
                var span=b-a;float length=span.magnitude;
                if(length<.05f){Flush();continue;}
                var u=span/length;
                var intervals=Intervals(s,i,length,shared!=null&&i<shared.Length?shared[i]:null);
                if(intervals.Count==0){Flush();continue;}
                foreach(var interval in intervals){
                    var start=a+u*interval.x;var end=a+u*interval.y;
                    if(current!=null&&(current[current.Count-1]-start).sqrMagnitude<=1e-6f)Add(end);
                    else {Flush();Add(start);Add(end);}
                }
            }
            Flush();
            if(runs.Count>=2){
                var first=runs[0];var last=runs[runs.Count-1];
                if((last[last.Count-1]-first[0]).sqrMagnitude<=1e-6f){
                    last.RemoveAt(last.Count-1);
                    last.AddRange(first);
                    runs[0]=last;runs.RemoveAt(runs.Count-1);
                }
            }
            return runs;
        }
        internal static List<Vector2> Intervals(Style s,int edge,float length,List<Vector2> shared=null){
            var list=new List<Vector2>();
            var gaps=s.OnEdge(edge);
            float cursor=0;
            if(gaps.Count==0)list.Add(new Vector2(0,length));
            else{
                foreach(var gap in gaps){
                    float center=s.Center(length,gap),half=Math.Min(length,s.DoorWidth(gap))*.5f;
                    if(center-half-cursor>=.4f)list.Add(new Vector2(cursor,center-half));
                    cursor=Math.Max(cursor,center+half);
                }
                if(length-cursor>=.4f)list.Add(new Vector2(cursor,length));
            }
            if(shared==null||shared.Count==0)return list;
            var open=new List<Vector2>();
            foreach(var span in list){
                float start=span.x;
                foreach(var cut in shared){
                    float a=Math.Max(span.x,cut.x),b=Math.Min(span.y,cut.y);
                    if(b-a<.05f)continue;
                    if(a-start>=.4f)open.Add(new Vector2(start,a));
                    start=Math.Max(start,b);
                }
                if(span.y-start>=.4f)open.Add(new Vector2(start,span.y));
            }
            return open;
        }
    }
}
