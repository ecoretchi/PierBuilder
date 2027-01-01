using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal static class Deck
    {
        static float Cross(Vector2 a, Vector2 b) => a.x*b.y-a.y*b.x;
        internal static bool Touch(Vector2 a,Vector2 b,Vector2 c,Vector2 d)
        {
            if(Math.Max(a.x,b.x)<Math.Min(c.x,d.x)||Math.Max(c.x,d.x)<Math.Min(a.x,b.x)
             ||Math.Max(a.y,b.y)<Math.Min(c.y,d.y)||Math.Max(c.y,d.y)<Math.Min(a.y,b.y)) return false;
            return Cross(b-a,c-a)*Cross(b-a,d-a)<=0 && Cross(d-c,a-c)*Cross(d-c,b-c)<=0;
        }
        internal static string Check(List<Vector2> p)
        {
            int n=p.Count;
            if(n<3) return "Нужно минимум три точки";
            float area=0;
            for(int i=0;i<n;i++)
            {
                var a=p[i]; var b=p[(i+1)%n];
                if((b-a).sqrMagnitude<0.09f) return "Слишком короткая сторона";
                if((a-p[0]).sqrMagnitude>65536) return "Предел от первой точки — 256 м";
                area+=Cross(a-p[0],b-p[0]);
                for(int j=i+2;j<n;j++)
                    if(!(i==0 && j==n-1) && Touch(a,b,p[j],p[(j+1)%n])) return "Стороны пересекаются";
            }
            return Math.Abs(area)<2 ? "Площадь меньше 1 м²" : null;
        }

        // Thinner leftovers are float noise along the cut, not boards.
        internal const float Sliver=.002f;
        // What is left of one board after the holes: convex pieces wound like the board. The board itself comes back untouched when no hole reaches it.
        internal static List<Vector2[]> Rest(Vector2[] board,List<List<Vector2>> holes,Vector2 along=default){
            var left=new List<Vector2[]>{board};
            if(holes==null)return left;
            var length=board[board.Length-1]-board[0];
            if(board.Length>3&&(board[2]-board[1]).sqrMagnitude>length.sqrMagnitude)length=board[2]-board[1];
            // A short board may be wider than long.
            if(along!=Vector2.zero)length=along;
            foreach(var hole in holes){
                if(hole==null||hole.Count<3)continue;
                float turn=Math.Sign(Twice(hole));
                if(turn==0)continue;
                // Cuts across the board go first, so both ends stay whole boards.
                var order=new List<int>();
                for(int i=0;i<hole.Count;i++)order.Add(i);
                float Lean(int i){var side=(hole[(i+1)%hole.Count]-hole[i]).normalized;return Math.Abs(Vector2.Dot(side,length));}
                order.Sort((a,b)=>{int by=Lean(a).CompareTo(Lean(b));return by!=0?by:a.CompareTo(b);});
                var next=new List<Vector2[]>();
                foreach(var piece in left){
                    var inside=piece;var outside=new List<Vector2[]>();
                    foreach(int i in order){
                        var a=hole[i];var side=(hole[(i+1)%hole.Count]-a).normalized*turn;
                        if(side==Vector2.zero)continue;
                        var away=Half(inside,a,side,-1);
                        if(away!=null)outside.Add(away);
                        inside=Half(inside,a,side,1);
                        if(inside==null)break;
                    }
                    if(inside==null)next.Add(piece);else next.AddRange(outside);
                }
                left=next;
            }
            return left;
        }
        // What a convex piece and a convex hole share, null when they only touch.
        internal static Vector2[] Common(Vector2[] piece,List<Vector2> hole){
            if(hole==null||hole.Count<3)return null;
            float turn=Math.Sign(Twice(hole));
            if(turn==0)return null;
            for(int i=0;i<hole.Count&&piece!=null;i++){
                var side=(hole[(i+1)%hole.Count]-hole[i]).normalized*turn;
                if(side!=Vector2.zero)piece=Half(piece,hole[i],side,1);
            }
            return piece;
        }
        // Part of a convex piece on one side of a line, null when nothing but a sliver is there.
        internal static Vector2[] Half(Vector2[] piece,Vector2 origin,Vector2 side,int sign){
            var kept=new List<Vector2>();
            void Add(Vector2 q){if(kept.Count==0||(q-kept[kept.Count-1]).sqrMagnitude>1e-8f)kept.Add(q);}
            for(int i=0;i<piece.Length;i++){
                var a=piece[i];var b=piece[(i+1)%piece.Length];
                float da=Cross(side,a-origin)*sign,db=Cross(side,b-origin)*sign;
                if(da>=0)Add(a);
                if(da>0&&db<0||da<0&&db>0)Add(a+(b-a)*(da/(da-db)));
            }
            if(kept.Count>1&&(kept[0]-kept[kept.Count-1]).sqrMagnitude<=1e-8f)kept.RemoveAt(kept.Count-1);
            if(kept.Count<3)return null;
            float longest=0;
            for(int i=0;i<kept.Count;i++)longest=Math.Max(longest,(kept[(i+1)%kept.Count]-kept[i]).magnitude);
            return Math.Abs(Twice(kept))*.5f<longest*Sliver?null:kept.ToArray();
        }
        static float Twice(List<Vector2> ring){
            float sum=0;
            for(int i=1;i<ring.Count-1;i++)sum+=Cross(ring[i]-ring[0],ring[i+1]-ring[0]);
            return sum;
        }

        // Slice at each corner as well as each board edge. Within a slice,
        // ordered pairs of crossings give all interior spans, including concave bays.
        internal static void Generate(List<Vector2> world, Action<Vector2,Vector2,Vector2,Vector2,int> plank, Action<Vector2> pile, Style style=null, Action<Vector2,Vector2> span=null)
        {
            var o=world[0];
            var along=(world[1]-o).normalized;
            var across=new Vector2(-along.y,along.x);
            var u=style!=null&&style.boardTurn?across:along;
            var v=new Vector2(-u.y,u.x);
            Vector2 Local(Vector2 q)=>new Vector2(Vector2.Dot(q-o,u),Vector2.Dot(q-o,v));
            Vector2 Point(float x,float z)=>o+u*x+v*z;
            var p=world.ConvertAll(Local);
            var cuts=new List<float>();
            foreach(var q in p) cuts.Add(q.y);
            cuts.Sort();
            float low=cuts[0],high=cuts[cuts.Count-1];
            float width=style?.width??.32f,gap=style?.gap??0f,pitch=width+gap;
            for(int row=0;low+row*pitch<high;row++){
                float end=low+row*pitch+width;
                if(end<high)cuts.Add(end);
                if(end+gap<high)cuts.Add(end+gap);
            }
            cuts.Sort();
            var hits=new List<int>();
            float X(int i,float z){
                var a=p[i];var b=p[(i+1)%p.Count];
                return a.x+(z-a.y)*(b.x-a.x)/(b.y-a.y);
            }
            void Scan(float z){
                hits.Clear();
                for(int i=0;i<p.Count;i++)
                    if((p[i].y>z)!=(p[(i+1)%p.Count].y>z)) hits.Add(i);
                hits.Sort((a,b)=>X(a,z).CompareTo(X(b,z)));
            }
            for(int k=1;k<cuts.Count;k++){
                float a=cuts[k-1],b=cuts[k],mid=(a+b)/2;
                if(b-a<.0001f) continue;
                int row=(int)((mid-low)/pitch);
                if(mid-low-row*pitch>width)continue;
                Scan(mid);
                for(int j=1;j<hits.Count;j+=2){
                    int l=hits[j-1],r=hits[j];
                    plank(Point(X(l,a),a),Point(X(l,b),b),Point(X(r,b),b),Point(X(r,a),a),row);
                }
            }
            if(style!=null&&!style.posts)return;
            float spacing=style?.spacing??5f;
            u=along;v=across;
            var frame=world;
            if(style!=null&&style.rim>0){
                var support=style.Support(world);
                if(support!=null&&support.Count==world.Count&&Check(support)==null)frame=support;
            }
            p=frame.ConvertAll(Local);
            low=high=0;
            foreach(var q in p){low=Math.Min(low,q.y);high=Math.Max(high,q.y);}
            var posts=new Dictionary<(int,int),Vector2>();
            bool Add(Vector2 q){
                int x=(int)Math.Floor(q.x/.8),y=(int)Math.Floor(q.y/.8);
                for(int i=x-2;i<=x+2;i++)
                    for(int j=y-2;j<=y+2;j++)
                        if(posts.TryGetValue((i,j),out var t)&&(t-q).sqrMagnitude<1.44f)return false;
                posts[(x,y)]=q;pile(q);return true;
            }
            // Each boundary segment is independent, so no beam bridges a recess.
            var corners=frame.ConvertAll(Add);
            for(int i=0;i<p.Count;i++){
                int next=(i+1)%p.Count;
                var a=frame[i];var b=frame[next];
                int n=(int)Math.Ceiling((b-a).magnitude/spacing);
                Vector2? last=corners[i]?a:(Vector2?)null;
                for(int j=1;j<n;j++){
                    var q=a+(b-a)*((float)j/n);
                    if(!Add(q)){last=null;continue;}
                    if(last.HasValue)span?.Invoke(last.Value,q);
                    last=q;
                }
                if(last.HasValue&&corners[next])span?.Invoke(last.Value,b);
            }
            for(float z=low+spacing;z<high-1;z+=spacing){
                Scan(z);
                for(int j=1;j<hits.Count;j+=2){
                    Vector2? last=null;
                    for(float x=X(hits[j-1],z)+spacing;x<X(hits[j],z)-1;x+=spacing){
                        var q=Point(x,z);
                        if(!Add(q)){last=null;continue;}
                        if(last.HasValue)span?.Invoke(last.Value,q);
                        last=q;
                    }
                }
            }
        }
    }
}
