using System;
using UnityEngine;

namespace PierBuilder
{
    // Where a part of an object belongs when the object stands on a deck. The game puts the parts that stand on the ground
    // under the pier, docs/prd/furniture.md, 4.3. Plain arithmetic without the game, PropParts.cs does the rest.
    internal struct PartSeat
    {
        internal Vector3 at;
        internal Quaternion turn;
        // Height over the terrain as the game keeps it.
        internal float up;

        // A part that is fixed to its owner goes wherever the owner went.
        internal static PartSeat Follow(PartSeat part,PartSeat was,PartSeat now){
            var by=now.turn*Back(was.turn);
            var at=now.at+by*(part.at-was.at);
            return new PartSeat{at=at,turn=by*part.turn,up=part.up+at.y-part.at.y};
        }
        // A part on the ground stands at the foot of its owner. above: how high over it the prefab wants it, tilted: the game
        // has leaned it to the slope under the pier, ground: the terrain at a place.
        internal static PartSeat Stand(PartSeat part,PartSeat was,PartSeat now,float above,bool tilted,Func<Vector3,float> ground){
            var made=Follow(part,was,now);
            made.at.y=now.at.y+above;
            if(tilted)made.turn=Upright(made.turn);
            made.up=made.at.y-ground(made.at);
            return made;
        }
        static Quaternion Back(Quaternion q)=>new Quaternion(-q.x,-q.y,-q.z,q.w);
        static Quaternion Upright(Quaternion q){
            var ahead=q*Vector3.forward;
            double half=Math.Atan2(ahead.x,ahead.z)*.5;
            return new Quaternion(0,(float)Math.Sin(half),0,(float)Math.Cos(half));
        }
    }
}
