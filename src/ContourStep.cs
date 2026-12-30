namespace PierBuilder
{
    // What a click means while the contours are being drawn. Decided here and nowhere else.
    internal enum ContourStep
    {
        Off,
        // The next contour: points follow the cursor, the ready ones only hold it.
        Draw,
        // The points of the ready contours: nothing new is started.
        Points
    }
    internal static class ContourSteps
    {
        // adding: the player has asked for one more contour. The first one needs no asking.
        internal static ContourStep Of(bool pointsOn,bool path,int ready,int open,bool adding)=>
            !pointsOn||path?ContourStep.Off:ready==0||open>0||adding?ContourStep.Draw:ContourStep.Points;
    }
}
