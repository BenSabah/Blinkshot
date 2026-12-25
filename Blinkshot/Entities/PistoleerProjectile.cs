using Blinkshot.Core;
using Blinkshot.Models;
using Blinkshot.UI;
using Android.Content.Res;
using Android.Graphics;

namespace Blinkshot.Entities
{
    public class PistoleerProjectile : Enemy
    {
        protected override int TopSpeed => 6;

        protected override int Width => 40;

        protected override int Height => 40;

        public PistoleerProjectile(int frameWidth, int frameHeight, Resources resources, Sprite target, Vector initVector) : base(frameWidth, frameHeight, resources, target, initVector)
        {
            SetBitmap(BitmapFactory.DecodeResource(resources, Resource.Drawable.Projectile));
            SetInitLocation(-1000, -1000, 0);
        }

        public void SetInitLocation(int x, int y, double angle)
        {
            this.x = x;
            this.y = y;
            this.Angle = angle;
        }

        public override void CalculateNextPosition()
        {
            CalculateNextLocation(1, false);
        }
    }
}

