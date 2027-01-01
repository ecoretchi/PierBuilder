using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // Changes a ready walkway by its line, so it stays a walkway: a point of the outline moves the whole joint. Geometry only.
    // Every point of the line has two points of the outline: i on the left and 2n-1-i on the right.
    internal static class PathBend
    {
        // Points of the line closer than this leave no room for a joint.
        internal const float Shortest=.3f;
        internal static int Joint(int index,int n)=>index<n?index:2*n-1-index;
        // The line of a walkway whose outline still belongs to it. Null for a contour.
        internal static List<Vector2> Line(Part part){
            if(part?.axis==null||part.pathWidth<.5f)return null;
            var line=Clean(part.axis);
            return line.Count>=2&&part.points.Count==line.Count*2?line:null;
        }
        // As WalkPath.Sides does it, or the numbers of the points would not match.
        static List<Vector2> Clean(List<Vector2> axis){
            var line=new List<Vector2>();
            foreach(var q in axis)if(line.Count==0||(q-line[line.Count-1]).sqrMagnitude>.01f)line.Add(q);
            return line;
        }
        // Where the joint has to be for this point of the outline to come to the cursor. The line itself is left as it was.
        internal static Vector2 Under(List<Vector2> line,List<Vector2> ring,float width,int index,Vector2 cursor){
            int n=line.Count,k=Joint(index,n);var start=line[k];
            if(!Edge(line,width,index,out var bare))return start;
            // An end cut along a contour stands a little aside of its square place.
            var goal=cursor-(ring[index]-bare);var trial=new List<Vector2>(line);
            var best=start+(goal-bare);float miss=float.MaxValue;var at=best;
            for(int i=0;i<16;i++){
                trial[k]=at;
                if(!Edge(trial,width,index,out var got))break;
                var off=goal-got;
                if(off.sqrMagnitude<miss){miss=off.sqrMagnitude;best=at;}
                if(miss<1e-6f)break;
                at+=off*.7f;
            }
            return best;
        }
        static bool Edge(List<Vector2> line,float width,int index,out Vector2 point){
            point=default;int n=line.Count;
            if(!WalkPath.Sides(line,width,out var left,out var right)||left.Count!=n)return false;
            point=index<n?left[index]:right[2*n-1-index];return true;
        }
        // The whole walkway in another width, its ends cut along the contours they stand on.
        internal static List<Vector2> Widen(List<Vector2> line,List<Vector2> ring,float before,float width,List<List<Vector2>> rings){
            if(width==before)return new List<Vector2>(ring);
            var full=WalkPath.Outline(line,width,rings);
            return full!=null&&full.Count==2*line.Count?full:null;
        }
        // A walkway becomes a plain contour: the outline stays, the line goes. And back again, while the outline is the same.
        internal static bool Forget(Part part){
            if(Line(part)==null)return false;
            part.former=new FormerLine{axis=new List<Vector2>(part.axis),points=new List<Vector2>(part.points)};
            part.axis=new List<Vector2>();return true;
        }
        internal static bool CanReturn(Part part){
            var old=part.former;
            if(old==null||part.axis.Count>0||old.points.Count!=part.points.Count)return false;
            for(int i=0;i<old.points.Count;i++)if((old.points[i]-part.points[i]).sqrMagnitude>1e-8f)return false;
            return true;
        }
        internal static bool Return(Part part){
            if(!CanReturn(part))return false;
            part.axis=new List<Vector2>(part.former.axis);part.former=null;return true;
        }
        // The joint at a new place. False when it would stand on its neighbour.
        internal static bool Move(List<Vector2> line,List<Vector2> ring,float width,int k,Vector2 to,List<List<Vector2>> rings,out List<Vector2> moved,out List<Vector2> outline){
            moved=new List<Vector2>(line){[k]=to};outline=null;
            if(k>0&&(to-line[k-1]).magnitude<Shortest||k<line.Count-1&&(to-line[k+1]).magnitude<Shortest)return false;
            outline=Fit(moved,ring,width,k-1,k+1,rings);
            return outline!=null;
        }
        // Only the joints from..to are laid anew: the others may have been seated on a contour.
        static List<Vector2> Fit(List<Vector2> line,List<Vector2> ring,float width,int from,int to,List<List<Vector2>> rings){
            var full=WalkPath.Outline(line,width,rings);int n=line.Count;
            if(full==null||full.Count!=2*n||ring.Count!=2*n)return null;
            var made=new List<Vector2>(ring);
            for(int k=Math.Max(0,from);k<=Math.Min(n-1,to);k++){made[k]=full[k];made[2*n-1-k]=full[2*n-1-k];}
            return made;
        }
        // The side of the outline between two points of the line: the number of its stretch, -1 for an end of the walkway.
        internal static int Stretch(int edge,int n)=>edge<n-1?edge:edge>=n&&edge<2*n-1?2*n-2-edge:-1;
        // A joint added at a place of the outline. It lies straight, so nothing else moves. slot and the answer are as in List.Insert.
        // Null when there is no room for it: both its points have to be on their sides.
        internal static List<Vector2> Add(List<Vector2> line,List<Vector2> ring,Style style,int slot,Vector2 point,out List<Vector2> outline,out int index){
            outline=null;index=-1;int n=line.Count,j=Stretch(slot-1,n);
            if(j<0)return null;
            var a=line[j];var span=line[j+1]-a;float length=span.magnitude;var u=span/length;
            float On(Vector2 q)=>Vector2.Dot(q-a,u);
            int l=j,r=2*n-2-j;
            float low=Math.Max(0,Math.Max(On(ring[l]),On(ring[r+1])))+Shortest,high=Math.Min(length,Math.Min(On(ring[l+1]),On(ring[r])))-Shortest;
            if(low>high)return null;
            float t=Mathf.Clamp(On(point),low,high);
            float FracOn(int edge)=>(t-On(ring[edge]))/(On(ring[edge+1])-On(ring[edge]));
            float left=FracOn(l),right=FracOn(r);
            var p=ring[l]+(ring[l+1]-ring[l])*left;var q=ring[r]+(ring[r+1]-ring[r])*right;
            // The right side first: it goes later in the outline, so the numbers of the left one stay.
            style?.SplitEdge(r+1,right);style?.SplitEdge(l+1,left);
            outline=new List<Vector2>(ring);outline.Insert(r+1,q);outline.Insert(l+1,p);
            var made=new List<Vector2>(line);made.Insert(j+1,a+u*t);
            index=slot<=n?l+1:r+2;
            return made;
        }
        // Both points of a joint go. Null for a walkway of one stretch.
        internal static List<Vector2> Drop(List<Vector2> line,List<Vector2> ring,float width,Style style,int index,List<List<Vector2>> rings,out List<Vector2> outline){
            outline=null;int n=line.Count,k=Joint(index,n);
            if(n<3)return null;
            var made=new List<Vector2>(line);made.RemoveAt(k);
            if(Clean(made).Count!=n-1)return null;
            var rest=new List<Vector2>(ring);rest.RemoveAt(2*n-1-k);rest.RemoveAt(k);
            outline=Fit(made,rest,width,k-1,k,rings);
            if(outline==null)return null;
            if(style!=null){
                var old=new List<Vector2>(ring);
                style.DropPoint(old,2*n-1-k);old.RemoveAt(2*n-1-k);style.DropPoint(old,k);style.Ensure(outline.Count);
            }
            return made;
        }
        // The joint and two neighbours on each side, for the snaps that look at a closed contour. A missing one repeats the one beside it,
        // which gives no direction, so nothing is taken from the other end of the walkway. at: their numbers on the line, the joint is the third.
        internal static List<Vector2> Around(List<Vector2> line,int k,out int[] at){
            int last=line.Count-1,before=k>0?k-1:1,after=k<last?k+1:last-1;
            at=new[]{k>0?Math.Max(0,k-2):before,before,k,after,k<last?Math.Min(last,k+2):after};
            return new List<Vector2>(Array.ConvertAll(at,i=>line[i]));
        }
    }
}
