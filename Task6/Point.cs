using System;

struct Point
{    public double X { get; set;}
    public double Y { get; set; }
    public Point(double x, double y)
    {
        X = x;
        Y = y;
    }
    public double DistanceTo(Point a)
    {
        double dx = a.X - this.X;
        double dy = a.Y - this.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}