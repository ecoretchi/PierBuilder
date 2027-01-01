namespace PierBuilder
{
    // What the right button takes back. Always one thing, the last one first. Decided here and nowhere else.
    internal enum RightClick
    {
        Nothing,
        // The card of a built pier.
        Card,
        // A point or an entrance on its way goes back to where it was taken.
        Held,
        // The last point of the walkway being drawn, or the walkway mode when there is none.
        Path,
        // The last point of the contour being drawn, or the drawing itself when there is none.
        Drawing,
        // The point and the entrance under the cursor are removed.
        Corner,Door,
        // The choice of entrances, the mode of placing them, the choice of the contour.
        Doors,Placing,Contour
    }
    internal static class RightClicks
    {
        // door: an entrance under the cursor that may go. While entrances are placed that is any one, otherwise only a chosen one.
        internal static RightClick Of(bool card,bool held,bool path,bool placing,bool drawing,bool corner,bool door,bool doors,bool contour)=>
            card?RightClick.Card:held?RightClick.Held:path?RightClick.Path:
            drawing&&!placing?RightClick.Drawing:corner&&!placing?RightClick.Corner:
            door?RightClick.Door:doors?RightClick.Doors:placing?RightClick.Placing:contour?RightClick.Contour:RightClick.Nothing;
    }
}
