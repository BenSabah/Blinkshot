using Blinkshot.Core;
using Blinkshot.Models;
using Blinkshot.UI;
using Android.Content.Res;
using Android.Graphics;

namespace Blinkshot.Entities
{
    public abstract class Enemy : Sprite
    {
        protected readonly Sprite target;

        public Enemy(int frameWidth, int frameHeight, Resources resources, Sprite target, Vector initVector) : base(frameWidth, frameHeight, resources, initVector)
        {
            this.target = target;
        }

        public override bool IsColliding(Sprite other)
        {
            return this.isAlive && base.IsColliding(other);
        }

        public override void Draw(Canvas canvas)
        {
            DrawRotatedBitmap(canvas);
        }
    }
}