using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // The walkers' line of a pier: along the axis of every walkway, and from it through the marked exits. Geometry only,
    // nothing here makes anything in the game. Contours without an axis have no line of their own.
    internal sealed class WalkNet
    {
        internal struct Spot
        {
            // x, height and z.
            internal Vector3 at;
            // The contour it lies on, -1 beyond the edge of the pier.
            internal int part;
        }
        internal struct Span
        {
            internal int from,to;
            // On the axis, or on the way through an exit.
            internal int exitPart,exit;
            internal bool Axis=>exit<0;
            // The least and the greatest height over the land below, the bed of a river included.
            internal float low,high;
        }
        internal readonly List<Spot> spots=new List<Spot>();
        internal readonly List<Span> spans=new List<Span>();
        // Where the line had to be left out, and why.
        internal readonly List<string> gaps=new List<string>();
        // An end without an exit stops inside the walking area, which keeps this far off the edge.
        internal const float Inset=.6f;
        // Shorter pieces are not worth a node of their own.
        internal const float Shortest=.5f;
        const float Straight=.98f;

        readonly Plan plan;
        readonly List<Link> links;
        readonly Func<Vector2,float> ground;
        readonly float longest;
        readonly Dictionary<(int,int,int),int> known=new Dictionary<(int,int,int),int>();
        WalkNet(Plan plan,List<Link> links,Func<Vector2,float> ground,float longest){
            this.plan=plan;this.links=links;this.ground=ground;this.longest=Math.Max(1,longest);
        }

        internal static WalkNet Create(Plan plan,List<Link> links,List<Aim> aims,Func<Vector2,float> ground,float longest=32){
            plan.Ensure();
            var net=new WalkNet(plan,links??new List<Link>(),ground,longest);
            var axes=new List<Vector2>[plan.parts.Count];
            // First every place an axis has to have a node at, the exits of the neighbours included.
            var stops=new List<Vector2>[plan.parts.Count];
            for(int i=0;i<axes.Length;i++){axes[i]=Clean(plan.parts[i].axis);stops[i]=new List<Vector2>();}
            for(int i=0;i<axes.Length;i++)if(axes[i]!=null&&Lounge.Of(plan,i,net.links) is Lounge rest)axes[i]=Clean(rest.Detour(plan.parts[i].pathWidth));
            var ways=new List<(Aim aim,List<Vector2> line)>();
            var ends=new HashSet<(int,bool)>();
            var done=new HashSet<Flight>();
            foreach(var aim in aims??new List<Aim>()){
                if(aim.kind==AimKind.None||aim.reason!=null)continue;
                bool own=axes[aim.part]!=null,other=aim.neighbour>=0&&axes[aim.neighbour]!=null;
                if(!own&&!other)continue;
                // Two exits may share one flight.
                if(aim.flight!=null&&!done.Add(aim.flight))continue;
                var line=new List<Vector2>();
                if(own)line.Add(net.Meet(axes[aim.part],aim.part,aim.center,-aim.outward,stops[aim.part],ends));
                else line.Add(aim.At(0,-Past(aim,-1)));
                Join(line,aim.center);
                if(aim.neighbour>=0){
                    // Straight over a bridge first, then on to the axis.
                    if(aim.flight?.shore!=null)Join(line,aim.target);
                    if(other)Join(line,net.Meet(axes[aim.neighbour],aim.neighbour,aim.flight?.shore!=null?aim.target:aim.center,aim.outward,stops[aim.neighbour],ends));
                    else Join(line,aim.At(0,Past(aim,1)));
                }else{
                    // Down to the land, or up to the place where the join to the path starts.
                    float far=aim.flight==null?0:Math.Max(aim.flight.Beyond,Vector2.Dot(aim.target-aim.center,aim.outward));
                    // The line over steps that end right at the edge comes down half a step past it, on the path itself.
                    if(aim.flight!=null&&aim.flight.within&&aim.flight.approach==0)far=Math.Max(far,.2f);
                    Join(line,aim.At(0,far));
                }
                ways.Add((aim,line));
            }
            for(int i=0;i<axes.Length;i++){
                if(axes[i]==null)continue;
                var line=Trim(axes[i],!ends.Contains((i,false)),!ends.Contains((i,true)));
                if(line==null){net.gaps.Add("Дорожка "+(i+1)+" слишком короткая");continue;}
                net.Lay(line,stops[i],i,-1,-1);
            }
            foreach(var (aim,line) in ways)net.Lay(line,null,aim.part,aim.part,aim.entry);
            return net;
        }
        // How far from the edge the floor is level again: past stairs cut into the contour on that side.
        static float Past(Aim aim,float way){
            float past=Flight.Clear;var f=aim.flight;
            if(f!=null&&f.cut!=null)foreach(float depth in new[]{0,f.run})past=Math.Max(past,Vector2.Dot(f.At(0,depth)-aim.center,aim.outward)*way+Flight.Clear);
            return f?.shore!=null&&way>0?Math.Max(past,aim.free+Flight.Clear):past;
        }
        static void Join(List<Vector2> line,Vector2 q){
            if((q-line[line.Count-1]).magnitude>.05f)line.Add(q);
        }
        static List<Vector2> Clean(List<Vector2> axis){
            if(axis==null)return null;
            var clean=new List<Vector2>();
            foreach(var q in axis)if(clean.Count==0||(q-clean[clean.Count-1]).magnitude>.1f)clean.Add(q);
            return clean.Count<2?null:clean;
        }
        static List<Vector2> Trim(List<Vector2> axis,bool start,bool end){
            var line=new List<Vector2>(axis);
            foreach(bool last in new[]{false,true}){
                if(last?!end:!start)continue;
                if(last)line.Reverse();
                float cut=Inset;
                while(line.Count>1&&(line[1]-line[0]).magnitude<=cut){cut-=(line[1]-line[0]).magnitude;line.RemoveAt(0);}
                if(line.Count<2)return null;
                line[0]+=(line[1]-line[0]).normalized*cut;
                if(last)line.Reverse();
            }
            return line;
        }
        // Where the way from an exit meets the axis: an end of it when the exit lies there, else straight across the walkway.
        Vector2 Meet(List<Vector2> axis,int part,Vector2 exit,Vector2 inward,List<Vector2> stops,HashSet<(int,bool)> ends){
            foreach(bool last in new[]{false,true}){
                var tip=last?axis[axis.Count-1]:axis[0];var next=last?axis[axis.Count-2]:axis[1];
                if((tip-exit).magnitude>Math.Max(.5f,plan.parts[part].pathWidth*.5f)||Vector2.Dot((next-tip).normalized,inward)<.7f)continue;
                ends.Add((part,last));return tip;
            }
            var best=axis[0];float near=float.MaxValue;
            for(int i=1;i<axis.Count;i++){
                var span=axis[i]-axis[i-1];
                var q=axis[i-1]+span*Mathf.Clamp01(Vector2.Dot(exit-axis[i-1],span)/span.sqrMagnitude);
                if((q-exit).magnitude<near){near=(q-exit).magnitude;best=q;}
            }
            // Beside a corner or an end the way goes to that very node.
            foreach(var q in axis)if((q-best).magnitude<Shortest)best=q;
            foreach(bool last in new[]{false,true}){
                var tip=last?axis[axis.Count-1]:axis[0];var next=last?axis[axis.Count-2]:axis[1];
                if((best-tip).magnitude<Inset+Shortest)best=tip+(next-tip).normalized*Math.Min(Inset,(next-tip).magnitude);
            }
            foreach(var q in stops)if((q-best).magnitude<Shortest)return q;
            stops.Add(best);return best;
        }

        void Lay(List<Vector2> line,List<Vector2> stops,int part,int exitPart,int exit){
            for(int i=1;i<line.Count;i++){
                var a=line[i-1];var span=line[i]-a;float length=span.magnitude;
                if(length<.01f)continue;
                var u=span/length;
                var fixedMarks=new List<float>{0,length};var soft=new List<float>();var shut=new List<Vector2>();
                if(stops!=null)foreach(var q in stops){
                    float t=Vector2.Dot(q-a,u);
                    if(t>.01f&&t<length-.01f&&(a+u*t-q).magnitude<.02f)fixedMarks.Add(t);
                }
                foreach(var link in links){
                    var f=link.flight;if(f==null||f.cut==null)continue;
                    float along=Vector2.Dot(u,f.inward);bool aligned=Math.Abs(along)>Straight;
                    float side=Vector2.Dot(a-f.foot,f.along),depth=Vector2.Dot(a-f.foot,f.inward),half=f.width*.5f;
                    if(aligned){
                        if(Math.Abs(side)>half)continue;
                        // A node wherever the stairs begin, end or have a pad.
                        foreach(var knot in Walkway.Knots(f)){
                            float t=(knot.x-depth)/along;
                            if(t>.01f&&t<length-.01f)soft.Add(t);
                        }
                        continue;
                    }
                    // Across the stairs there is a hole in the deck or a slope, the line stops on either side of them.
                    float t0=0,t1=length;
                    if(!Clip(side,Vector2.Dot(u,f.along),-half-Walkway.Side,half+Walkway.Side,ref t0,ref t1)||!Clip(depth,along,-.2f,f.run+.2f,ref t0,ref t1)||t1-t0<.02f)continue;
                    shut.Add(new Vector2(t0,t1));fixedMarks.Add(t0);fixedMarks.Add(t1);
                }
                fixedMarks.Sort();
                var marks=new List<float>();
                foreach(float t in fixedMarks)if(marks.Count==0||t-marks[marks.Count-1]>.01f)marks.Add(t);
                soft.Sort();
                foreach(float t in soft)if(!marks.Exists(m=>Math.Abs(m-t)<Shortest*.5f))marks.Add(t);
                marks.Sort();
                for(int k=1;k<marks.Count;k++){
                    float t0=marks[k-1],t1=marks[k],middle=(t0+t1)*.5f;
                    if(shut.Exists(s=>middle>s.x&&middle<s.y)){
                        string why=exit<0?"Дорожку "+(part+1)+" пересекает лестница":"Путь выхода пересекает лестница";
                        if(!gaps.Contains(why))gaps.Add(why);
                        continue;
                    }
                    int pieces=Math.Max(1,(int)Math.Ceiling((t1-t0)/longest-.0001f));
                    for(int n=0;n<pieces;n++)Add(a+u*Mathf.Lerp(t0,t1,n/(float)pieces),a+u*Mathf.Lerp(t0,t1,(n+1)/(float)pieces),exitPart,exit);
                }
            }
        }
        static bool Clip(float at,float speed,float low,float high,ref float t0,ref float t1){
            if(Math.Abs(speed)<1e-5f)return at>low&&at<high;
            float a=(low-at)/speed,b=(high-at)/speed;
            t0=Math.Max(t0,Math.Min(a,b));t1=Math.Min(t1,Math.Max(a,b));
            return t1>t0;
        }
        void Add(Vector2 a,Vector2 b,int exitPart,int exit){
            int from=At(a),to=At(b);
            if(from==to||spans.Exists(s=>s.from==from&&s.to==to||s.from==to&&s.to==from))return;
            var span=new Span{from=from,to=to,exitPart=exitPart,exit=exit,low=float.MaxValue,high=float.MinValue};
            var p=spots[from].at;var q=spots[to].at;
            int steps=Math.Max(1,(int)Math.Ceiling((b-a).magnitude));
            for(int i=0;i<=steps;i++){
                var at=Vector3.Lerp(p,q,i/(float)steps);
                float over=ground==null?0:at.y-ground(new Vector2(at.x,at.z));
                span.low=Math.Min(span.low,over);span.high=Math.Max(span.high,over);
            }
            spans.Add(span);
        }
        int At(Vector2 q){
            float height=Height(q,out int part);
            (int,int,int) Key(int dx,int dz,int dy)=>(Mathf.RoundToInt(q.x*50)+dx,Mathf.RoundToInt(q.y*50)+dz,Mathf.RoundToInt(height*50)+dy);
            for(int dx=-1;dx<=1;dx++)for(int dz=-1;dz<=1;dz++)for(int dy=-1;dy<=1;dy++)if(known.TryGetValue(Key(dx,dz,dy),out int found)&&Math.Abs(spots[found].at.y-height)<.05f)return found;
            known[Key(0,0,0)]=spots.Count;
            spots.Add(new Spot{at=new Vector3(q.x,height,q.y),part=part});
            return spots.Count-1;
        }
        // The stairs come first, then the deck underfoot.
        internal float Height(Vector2 q,out int part){
            part=-1;
            for(int i=0;i<plan.parts.Count&&part<0;i++)if(plan.parts[i].points.Count>2&&Picking.Contains(plan.parts[i].points,q))part=i;
            Flight close=null;float near=float.MaxValue,level=0;
            foreach(var link in links){
                var f=link.flight;if(f==null||f.cut==null)continue;
                float side=Math.Abs(Vector2.Dot(q-f.foot,f.along))-f.width*.5f,depth=Vector2.Dot(q-f.foot,f.inward);
                if(side>.02f)continue;
                var knots=Walkway.Knots(f);
                float first=knots.Count>0?knots[0].x:0,last=knots.Count>0?knots[knots.Count-1].x:f.run;
                float off=Math.Max(0,Math.Max(first-depth,depth-last));
                if(off<near){near=off;close=f;level=Walkway.Level(knots,depth,f);}
            }
            if(close!=null&&(near<.001f||part<0))return level;
            // Right on an edge a point may count as outside.
            if(part<0){
                float best=float.MaxValue;
                for(int i=0;i<plan.parts.Count;i++){
                    var ring=plan.parts[i].points;
                    for(int k=0;k<ring.Count;k++){
                        var a=ring[k];var span=ring[(k+1)%ring.Count]-a;
                        float d=(a+span*Mathf.Clamp01(Vector2.Dot(q-a,span)/Math.Max(1e-6f,span.sqrMagnitude))-q).magnitude;
                        if(d<best){best=d;part=i;}
                    }
                }
                if(best>.05f){int nearest=part;part=-1;return plan.Level(nearest);}
            }
            return plan.Level(part);
        }
        // Separate nets the line falls into.
        internal int Groups(){
            var root=new int[spots.Count];for(int i=0;i<root.Length;i++)root[i]=i;
            int Top(int i){while(root[i]!=i)i=root[i];return i;}
            foreach(var s in spans)root[Top(s.from)]=Top(s.to);
            int count=0;for(int i=0;i<root.Length;i++)if(root[i]==i)count++;
            return count;
        }
        internal string Text(){
            var text=new System.Text.StringBuilder();
            foreach(var s in spots)text.Append(Mathf.RoundToInt(s.at.x*50)).Append(' ').Append(Mathf.RoundToInt(s.at.y*50)).Append(' ').Append(Mathf.RoundToInt(s.at.z*50)).Append(';');
            foreach(var s in spans)text.Append(s.from).Append('-').Append(s.to).Append(';');
            return text.ToString();
        }
    }
}
