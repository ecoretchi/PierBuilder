using System;
using PierBuilder;
using UnityEngine;

// Parts of a stall on a pier, docs/prd/furniture.md, 4.3, and the round ends of the piles.
static class PartSeatCheck
{
    static void Is(bool ok,string what){if(!ok)throw new Exception("Parts of a stall: "+what);}
    static bool Near(Vector3 a,Vector3 b)=>(a-b).magnitude<.001f;
    static Quaternion About(Vector3 axis,double degrees){double h=degrees*Math.PI/360;float s=(float)Math.Sin(h);return new Quaternion(axis.x*s,axis.y*s,axis.z*s,(float)Math.Cos(h));}
    static bool Same(Quaternion a,Quaternion b)=>Math.Abs(a.x*b.x+a.y*b.y+a.z*b.z+a.w*b.w)>.99999f;
    internal static void Run(){
        // A bed that falls by 1 m in 4, the deck is at 10.
        Func<Vector3,float> bed=q=>3-q.x*.25f;
        foreach(float yaw in new[]{0f,37,180,265}){
            var stall=new PartSeat{at=new Vector3(8,10,5),turn=About(Vector3.up,yaw),up=9};
            // A chair beside the stall: the game leaned it to the bed.
            var flat=About(Vector3.up,yaw+50);var place=new Vector3(9.5f,bed(new Vector3(9.5f,0,6)),6);
            var chair=new PartSeat{at=place,turn=About(new Vector3(0,0,1),-14)*flat};
            var seat=PartSeat.Stand(chair,stall,stall,0,true,bed);
            Is(Near(seat.at,new Vector3(9.5f,10,6)),"a chair stands on the deck "+seat.at);
            Is(Near(seat.turn*Vector3.up,Vector3.up)&&(seat.turn*Vector3.forward-flat*Vector3.forward).magnitude<.06f,"and upright, turned as before");
            Is(Math.Abs(seat.up-(10-bed(place)))<.001f,"its height over the bed "+seat.up);
            var rack=new PartSeat{at=place,turn=flat};
            var stood=PartSeat.Stand(rack,stall,stall,.3f,false,bed);Is(Math.Abs(stood.at.y-10.3f)<.001f&&Same(stood.turn,flat),"a part the prefab wants higher");
            // Goods on the rack go with it, and nothing moves the second time.
            var goods=new PartSeat{at=place+new Vector3(.2f,1.1f,-.1f),turn=flat,up=1.1f};
            var moved=PartSeat.Follow(goods,rack,stood);Is(Near(moved.at-stood.at,goods.at-rack.at)&&Same(moved.turn,flat),"goods stay on their rack");
            Is(Math.Abs(moved.up-goods.up-(stood.at.y-rack.at.y))<.001f,"height of the goods");
            var again=PartSeat.Follow(moved,stood,stood);Is(Near(again.at,moved.at)&&Same(again.turn,moved.turn),"a stall in order is left alone");
            // What lay on a leaned part stays in its place on it.
            var on=new PartSeat{at=chair.at+chair.turn*new Vector3(.1f,.5f,0),turn=chair.turn};var with=PartSeat.Follow(on,chair,seat);
            Is(Near(with.at,seat.at+seat.turn*new Vector3(.1f,.5f,0))&&Same(with.turn,seat.turn),"a cushion on a chair");
        }
        // The bulldozer over a pier: an object on the deck comes before it, a stone under it does not.
        var eye=new Vector3(0,20,0);
        Is(Picking.Before(eye,new Vector3(0,11,0),10)&&Picking.Before(eye,new Vector3(0,10,0),10)&&!Picking.Before(eye,new Vector3(0,7,0),10),"what the bulldozer takes");
        // The round end of a pile: closed towards its rim, looking outwards, as wide as the pile and half as high.
        var pen=new MeshPen(2);pen.Dome(new Vector3(4,2,7),.25f,14,5,1);int count=pen.vertices.Count;
        Is(pen.normals.Count==count&&pen.tangents.Count==count&&pen.uv.Count==count,"a normal and a tangent for every corner");
        var faces=pen.faces[1];Is(faces.Count==(14*2*5-14)*3,"faces of a dome "+faces.Count);float top=0,area=0;
        for(int i=0;i<faces.Count;i+=3){
            Vector3 a=pen.vertices[faces[i]],b=pen.vertices[faces[i+1]],c=pen.vertices[faces[i+2]];var face=Vector3.Cross(b-a,c-a);area+=face.magnitude*.5f;
            Is(face.magnitude>1e-6f&&Vector3.Dot(face.normalized,((a+b+c)/3-new Vector3(4,2,7)).normalized)>.9f,"a face looks out");
            foreach(int at in new[]{faces[i],faces[i+1],faces[i+2]}){
                var q=pen.vertices[at]-new Vector3(4,2,7);top=Math.Max(top,q.y);var t=pen.tangents[at];
                Is(Math.Abs(q.magnitude-.25f)<1e-4f&&q.y>-1e-5f&&Near(pen.normals[at],q/.25f)&&Math.Abs(Vector3.Dot(new Vector3(t.x,t.y,t.z),pen.normals[at]))<1e-4f,"on the ball");
            }
        }
        Is(Math.Abs(top-.25f)<1e-4f&&Math.Abs(area/(2*Math.PI*.0625)-1)<.05,"half a ball "+area);
        Console.WriteLine("PASS parts of a stall, round ends of piles");
    }
}
