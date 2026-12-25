using Android.Graphics;

namespace Blinkshot.Models
{
    public class Vector
    {
        public float X { set; get; }
        public float Y { set; get; }
        public double Angle { set; get; }

        public Vector(float x, float y, double angle)
        {
            this.X = x;
            this.Y = y;
            this.Angle = angle;
        }
    }
}
