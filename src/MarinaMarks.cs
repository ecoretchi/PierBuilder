using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // Boat: a place that is filled and whose model is there. Missing: filled, but the model is gone. Free: open and not filled.
    // Barred: closed by the player.
    internal enum MarkKind { Axis, Arrow, Boat, Missing, Free, Barred }

    // One line of the preview in plan. Drawn every frame, stored nowhere.
    internal struct Mark
    {
        internal MarkKind kind;
        internal MarinaSection section;
        // Null for the axis.
        internal Berth berth;
        internal List<Vector2> points;
        internal bool closed;
    }

    internal static class MarinaMarks
    {
        // The outlines are those of the layout itself, not copies worked out again.
        internal static List<Mark> Of(MarinaScene scene,Berths layout){
            var marks=new List<Mark>();
            foreach(var section in scene.sections){
                Direction(section,marks);
                foreach(var b in layout.all)if(b.branch==section.id&&b.Open)
                    marks.Add(new Mark{kind=b.barred?MarkKind.Barred:!b.filled?MarkKind.Free:b.visible?MarkKind.Boat:MarkKind.Missing,section=section,berth=b,points=b.hull,closed=true});
            }
            return marks;
        }
        // Left and right go by this direction. The nodes are read, never turned round or merged.
        static void Direction(MarinaSection section,List<Mark> marks){
            if(section.axis==null||section.axis.Count<2)return;
            marks.Add(new Mark{kind=MarkKind.Axis,section=section,points=new List<Vector2>(section.axis)});
            for(int i=1;i<section.axis.Count;i++){
                var a=section.axis[i-1];var span=section.axis[i]-a;float length=span.magnitude;
                if(length<.5f)continue;
                var u=span/length;var side=new Vector2(-u.y,u.x);
                float size=Math.Min(length*.3f,Mathf.Clamp(section.width*.35f,.4f,1.2f));
                var tip=(a+section.axis[i]+u*size)*.5f;var back=tip-u*size;
                marks.Add(new Mark{kind=MarkKind.Arrow,section=section,points=new List<Vector2>{back+side*(size*.6f),tip,back-side*(size*.6f)}});
            }
        }
    }
}
