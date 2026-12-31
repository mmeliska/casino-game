namespace Starflare.Darts
{
    /// <summary>A point on the board's face, in millimetres from the middle of the bull: x to the right, y up.</summary>
    public readonly struct Spot
    {
        public readonly double X, Y;

        public Spot(double x, double y)
        {
            X = x;
            Y = y;
        }

        public static Spot operator +(Spot a, Spot b) => new Spot(a.X + b.X, a.Y + b.Y);

        public override string ToString() => $"({X:0.0}, {Y:0.0})";
    }
}
