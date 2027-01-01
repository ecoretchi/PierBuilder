using UnityEngine;

namespace PierBuilder
{
    // How a texture lies on the boards of one kind.
    internal struct Grain
    {
        internal bool turn;
        internal float scale;
        // Tiles in the map, across and down.
        internal Vector2 tiles;
    }

    // Every board is cut from its own place of the texture and may be turned end for end,
    // so the grain never runs on from one board into the next.
    internal static class BoardGrain
    {
        // number is that of the board in its row.
        internal static int Seed(int part,int row,int number=0)=>unchecked(part*92821+row*68917+number*49999+17);
        // For a beam or a rail, by its place to the centimetre.
        internal static int Seed(Vector3 at)=>unchecked(Mathf.RoundToInt(at.x*100)*73856093^Mathf.RoundToInt(at.y*100)*19349663^Mathf.RoundToInt(at.z*100)*83492791);
        // The direction of a board. A slanted end does not turn it, nor does an end cut to a point.
        internal static Vector2 Length(Vector3[] board){
            var last=board[board.Length-1]-board[0];
            var other=board.Length>3?board[2]-board[1]:last;
            var one=new Vector2(last.x,last.z);var two=new Vector2(other.x,other.z);
            if(two.sqrMagnitude>one.sqrMagnitude)one=two;
            return one.sqrMagnitude>1e-10f?one.normalized:new Vector2(0,1);
        }
        internal static Vector2 On(Vector3 point,Vector3 origin,Vector2 length,int seed,Grain grain){
            float px=point.x-origin.x,pz=point.z-origin.z;
            float along=(px*length.x+pz*length.y)*grain.scale,across=(px*length.y-pz*length.x)*grain.scale;
            return Place(grain.turn?new Vector2(along*.72f,across):new Vector2(across*.72f,along),seed,grain);
        }
        // From tiles into the map.
        internal static Vector2 Place(Vector2 at,int seed,Grain grain){
            float u=KnotGrain.Hash(seed,5)*WoodMap.Long,v=KnotGrain.Hash(seed,11)*WoodMap.Long;
            if(KnotGrain.Hash(seed,23)<.5f)at.x=-at.x;
            if(KnotGrain.Hash(seed,31)<.5f)at.y=-at.y;
            return new Vector2((at.x+u)/grain.tiles.x,(at.y+v)/grain.tiles.y);
        }
    }
}
