using Blinkshot.Core;
using Blinkshot.Models;
using Blinkshot.UI;
using Android.Content.Res;
using Android.Graphics;
using Java.Lang;

namespace Blinkshot.Entities
{
    public class EnemyRailgunner : Enemy
    {
        protected override int Width => 90;
        protected override int Height => 90;
        protected override int TopSpeed => 4;

        private AbilityHandler laserAbility = new AbilityHandler(100, 200);
        private Laser laser;

        public EnemyRailgunner(int frameWidth, int frameHeight, Resources resources, Sprite target, Vector initVector) : base(frameWidth, frameHeight, resources, target, initVector)
        {
            SetBitmap(BitmapFactory.DecodeResource(resources, Resource.Drawable.RailGunner));
            this.Angle = Utils.getRandomAngle();
            laser = new Laser(frameWidth, frameHeight, resources, target, initVector);
        }

        public override void CalculateNextMovement()
        {
            CalculateNextSpriteAngle();
            CalculateNextPosition();
            laser.CalculateNextMovement();
        }

        public override void CalculateNextSpriteAngle()
        {
            if (laserAbility.IsCoolingdown())
            {
                double angle = Utils.GetAngleBetweenPoints(this.GetCenterPoint(), target.GetCenterPoint());
                this.spriteDegrees = (Utils.RadiansToDegrees(angle) + 90f) % 360f;
            }
        }

        public override void CalculateNextPosition()
        {
            if (laserAbility.IsCoolingdown())
            {
                int jumpX = CalculateXJump();
                if (IsTouchingLeftBorder(jumpX) || IsTouchingRightBorder(jumpX))
                {
                    Angle = Utils.MirrorAngleHorizontally(Angle);
                }

                int jumpY = CalculateYJump();
                if (IsTouchingTopBorder(jumpY) || IsTouchingBottomBorder(jumpY))
                {
                    Angle = Utils.MirrorAngleVertically(Angle);
                }

                CalculateNextLocation();
            }

            HandleShooting();
        }

        private void HandleShooting()
        {
            if (laserAbility.IsCoolingdown())
            {
                laserAbility.ReduceAbilityTimer();
            }
            else if (laserAbility.IsActive())
            {
                Point centerPoint = this.GetCenterPoint();
                laser.UpdateLocation(centerPoint.X, centerPoint.Y);
                laser.fire();
                laserAbility.ReduceAbilityTimer();
            }
            else
            {
                laserAbility.Reset();
            }
        }

        public override bool IsColliding(Sprite other)
        {
            return this.isAlive && (base.IsColliding(other) || this.laser.IsColliding(other));
        }

        public override void Draw(Canvas canvas)
        {
            if (!this.isAlive)
                return;

            laser.Draw(canvas);
            base.Draw(canvas);
        }

        public override void Reset()
        {
            base.Reset();
            laser.Reset();
            laserAbility.Reset();
        }
    }
}