using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // The way from an exit over a gap to another contour of the same pier. Closer than Join.Touch the contours meet, and Beside takes over.
    internal static partial class Stairs
    {
        // The other side may lean up to 45 degrees.
        const float Facing45=.7f;
        static readonly float[] Slims={1,.85f,.7f,.55f,.4f,.3f};
        // The side of a contour the axis of an exit meets first.
        struct Bank
        {
            internal int part,edge;
            internal float axis;
            // How squarely it faces the exit: 1 head on, below zero when seen from inside.
            internal float square;
        }
        static float Turned(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
        // Depth at which a line beside the axis meets the line of an edge, and the place on that edge.
        static bool Hits(Aim aim,float side,Vector2 a,Vector2 b,out float depth,out float share){
            depth=share=0;var span=b-a;var from=aim.At(side,0);float cross=Turned(aim.outward,span);
            if(Math.Abs(cross)<1e-5f)return false;
            depth=Turned(a-from,span)/cross;share=Turned(a-from,aim.outward)/cross;
            return true;
        }
        static bool Across(Plan plan,Aim aim,out Bank bank){
            bank=new Bank{part=-1,axis=float.MaxValue};
            for(int j=0;j<plan.parts.Count;j++){
                var part=plan.parts[j];
                if(j==aim.part||part.points.Count<3)continue;
                var ring=part.style.Border(part.points);float turn=Math.Sign(Flight.Turn(ring));
                for(int k=0;k<ring.Count;k++){
                    var a=ring[k];var b=ring[(k+1)%ring.Count];
                    if(!Hits(aim,0,a,b,out float depth,out float share)||share<0||share>1||depth<0||depth>Reach||depth>=bank.axis)continue;
                    var along=(b-a).normalized;
                    bank=new Bank{part=j,edge=k,axis=depth,square=-Vector2.Dot(new Vector2(along.y,-along.x)*turn,aim.outward)};
                }
            }
            return bank.part>=0;
        }
        static bool Bridge(Plan plan,Aim aim,int edge,Site site,Bank bank,List<Link> links,List<Flight> others){
            // The entrance of the other contour may already have made the bridge that ends here.
            Flight made=null;
            foreach(var link in links){
                var f=link.flight;if(f.shore==null)continue;
                Vector2 end;
                if(link.partA==aim.part&&link.partB==bank.part&&Join.SameSide(plan.parts[aim.part].points,f.contact.edgeA,edge))end=(f.contact.from+f.contact.to)*.5f;
                else if(link.partB==aim.part&&link.partA==bank.part&&Join.SameSide(plan.parts[aim.part].points,f.contact.edgeB,edge))end=(f.shore[0]+f.shore[1])*.5f;
                else continue;
                if((end-aim.center).magnitude<(f.width+aim.width)*.5f){made=f;break;}
            }
            float whole=aim.width;
            string why=made!=null?null:Throw(plan,aim,edge,site,bank,others,out made);
            if(why!=null){aim.width=whole;aim.reason=aim.reason??why;return false;}
            aim.kind=AimKind.Deck;aim.neighbour=bank.part;aim.flight=made;aim.reason=null;
            aim.free=bank.axis;aim.target=aim.At(0,bank.axis);aim.delta=plan.Level(bank.part)-plan.Level(aim.part);
            return true;
        }
        static string Throw(Plan plan,Aim aim,int edge,Site site,Bank bank,List<Flight> others,out Flight flight){
            flight=null;
            float deck=plan.Level(aim.part),level=plan.Level(bank.part),rise=Math.Abs(level-deck);
            if(rise>Most+.001f)return High;
            if(bank.square<=0)return Blocked;
            if(bank.square<Facing45)return "Соседний контур повёрнут слишком косо";
            if(!Room(plan,aim))return NoFloor;
            var own=plan.parts[aim.part];var next=plan.parts[bank.part];
            var home=own.style.Border(own.points);var ring=next.style.Border(next.points);
            var side=Join.Whole(ring,bank.edge,out int whole0);var a=side[whole0];var b=side[(whole0+1)%side.Count];
            var wish=Wish(plan,aim);int angle=Angle(plan,aim);if(wish==Way.Auto)wish=Facing(next,bank.edge,aim.At(0,bank.axis),out angle);
            // The choice of the player comes first, and steps where a ramp has no room.
            var groups=rise<=Flight.FlatRise+.0001f?new List<float[]>{new[]{0f}}:Groups(rise,wish,angle);
            string why=null;float whole=aim.width,last=0;
            foreach(float share in Slims){
                aim.width=Math.Max(Math.Min(whole,Flight.MinWidth),whole*share);
                if(aim.width==last)break;
                last=aim.width;float half=aim.width*.5f;
                if(!Hits(aim,-half,a,b,out float left,out float s0)||!Hits(aim,half,a,b,out float right,out float s1)||
                    Math.Min(s0,s1)<-.0001f||Math.Max(s0,s1)>1.0001f||Math.Min(left,right)<-.001f){why=why??"Сторона соседнего контура напротив слишком короткая";continue;}
                left=Math.Max(0,left);right=Math.Max(0,right);
                var shore=new List<Vector2>{aim.At(-half,left),aim.At(half,right)};
                var pad=new List<Vector2>{aim.At(-half,left+Join.Touch),aim.At(half,right+Join.Touch),aim.At(half,right+Flight.Clear),aim.At(-half,left+Flight.Clear)};
                if(!Join.Covers(ring,pad)){why=why??"На соседнем контуре нет места для площадки";continue;}
                float free=Math.Min(left,right),most=Math.Max(left,right);
                var area=new List<Vector2>{aim.At(-half,0),aim.At(half,0),shore[1],shore[0]};
                string shut=most<.01f?null:Clear(plan,area,site)??(Lies(site,area,Math.Min(deck,level),Math.Max(deck,level),null)==null?null:"Мостик лёг бы на тропу");
                if(shut!=null){why=why??shut;continue;}
                var far=new Aim{center=aim.At(0,free),outward=-aim.outward,width=aim.width};
                // A gangway to a pontoon spans the gap in one slope. Where the gap is too short for it, its foot goes onto the lower contour.
                if((own.floats||next.floats)&&rise>Flight.FlatRise+.0001f&&wish!=Way.Steps){
                    float? onto=Lap(deck,level,free);bool back=onto==null;
                    if(back)onto=Lap(level,deck,free);
                    var stand=back?far:aim;
                    if(onto is float on&&(!back||most-free<=.03f)&&(on<=0||Join.Covers(back?ring:home,stand.Box(-on-Flight.Clear,-Join.Touch)))){
                        var trial=Flight.Gangway(back?bank.edge:edge,stand.center,stand.Along,stand.outward,aim.width,back?level:deck,back?deck:level,on,free);
                        trial.Land(back?edge:bank.edge,back?new List<Vector2>{aim.At(-half,0),aim.At(half,0)}:shore,back?0:most-free,back);
                        if(!back&&most-free>=.03f)trial.wedge=new List<Vector2>{aim.At(-half,free),aim.At(half,free),left>right?shore[0]:shore[1]};
                        if(Meets(trial,others)==null){flight=trial;return null;}
                        why=why??"Проход пересекается с соседним";
                    }else why=why??"Трап не помещается на понтоне";
                    continue;
                }
                // Over the gap, else inside the own contour, else inside the other one when the two sides are parallel.
                foreach(var shapes in groups)for(int place=0;place<3;place++)foreach(float steepness in shapes){
                    Flight trial;bool back=place==2;
                    if(rise<=Flight.FlatRise+.0001f){
                        if(place>0)continue;
                        trial=Flight.Level(edge,aim.center,aim.Along,aim.outward,aim.width,deck,level,Math.Max(free,Sliver));
                    }else if(place==0){
                        trial=Flight.Out(edge,aim.center,aim.Along,aim.outward,aim.width,deck,level,steepness,free);
                        if(trial.Steps>free+.001f){why=why??"До контура "+Flight.Metres(free)+", для перехода нужно "+Flight.Metres(trial.Steps);continue;}
                    }else{
                        if(back&&most-free>.03f)continue;
                        var stand=back?far:aim;
                        trial=Flight.Into(back?bank.edge:edge,stand.center,stand.Along,stand.outward,aim.width,back?level:deck,back?deck:level,steepness,free);
                        if(!Join.Covers(back?ring:home,stand.Box(-trial.Steps-Flight.Clear,-Join.Touch))){why=why??"Для перехода внутри пирса нужно "+Flight.Metres(trial.Steps+Flight.Clear);continue;}
                    }
                    trial.Land(back?edge:bank.edge,back?new List<Vector2>{aim.At(-half,0),aim.At(half,0)}:shore,back?0:most-free,back);
                    if(!back&&most-free>=.03f)trial.wedge=new List<Vector2>{aim.At(-half,free),aim.At(half,free),left>right?shore[0]:shore[1]};
                    string meets=Meets(trial,others);
                    if(meets!=null){why=why??meets;continue;}
                    flight=trial;return null;
                }
            }
            return why??Blocked;
        }
    }
}
