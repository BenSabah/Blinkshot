using Blinkshot.Core;
using Blinkshot.Entities;
using Blinkshot.Models;
using Android.Content;
using Android.Graphics;
using Android.Views;
using Java.Lang;

namespace Blinkshot.UI
{
    internal class MovementView : SurfaceView, IRunnable
    {
        private static int joystickFingerIndex = 0;

        private readonly int frameWidth;
        private readonly int frameHeight;

        public bool IsRunning { get; set; }
        private volatile bool isLoopActive = true;
        private const int TargetFrameMs = 16;
        double angle = 0;
        double distance = 0;
        double actualDistance = 0;

        private Player player;
        private Joystick joystick;
        private EnemyRammer enemyRammer;
        private EnemyPistoleer enemyPistoleer;
        private EnemyRailgunner enemyRailgunner;

        private Canvas canvas;
        private Thread thread;

        private Bitmap bg;
        private int deaths;
        private int kills;
        Enemy[] enemies;

        public MovementView(Context context, int frameWidth, int frameHeight) : base(context)
        {
            Bitmap rawBg = BitmapFactory.DecodeResource(Resources, Resource.Drawable.BG2);
            this.bg = (frameWidth > 0 && frameHeight > 0)
                ? Bitmap.CreateScaledBitmap(rawBg, frameWidth, frameHeight, true)
                : rawBg;
            if (this.bg != rawBg)
            {
                rawBg.Recycle();
            }
            this.frameWidth = frameWidth;
            this.frameHeight = frameHeight;

            IsRunning = true;

            player = new Player(frameWidth, frameHeight, Resources, Constants.LEVEL_A.initPlayerVector);
            joystick = new Joystick(frameWidth, frameHeight, Constants.joystickVector);

            enemyRammer = new EnemyRammer(frameWidth, frameHeight, Resources, player, Constants.LEVEL_A.initRammerVector);
            enemyPistoleer = new EnemyPistoleer(frameWidth, frameHeight, Resources, player, Constants.LEVEL_A.initPistoleerVector);
            enemyRailgunner = new EnemyRailgunner(frameWidth, frameHeight, Resources, player, Constants.LEVEL_A.initRailGunnerVector);
            Enemy[] enemies = { enemyRammer, enemyRailgunner, enemyPistoleer };
            this.enemies = enemies;

            thread = new Thread(this);
        }

        private void drawSurface()
        {
            if (Holder.Surface.IsValid)
            {
                canvas = Holder.LockCanvas();
                if (canvas != null)
                {
                    canvas.DrawBitmap(bg, 0, 0, null);
                    player.Draw(canvas);
                    joystick.Draw(canvas);
                    foreach (Enemy enemy in enemies)
                    {
                        if (enemy.isAlive) enemy.Draw(canvas);
                    }

                    Holder.UnlockCanvasAndPost(canvas);
                }
            }
        }

        public void Start(int kills, int deaths)
        {
            this.kills = kills;
            this.deaths = deaths;
            this.isLoopActive = true;
            this.IsRunning = true;
            if (this.thread.GetState() == Thread.State.New)
            {
                this.thread.Start();
            }
        }

        public void Stop()
        {
            this.IsRunning = false;
            this.isLoopActive = false;
        }

        public void Run()
        {
            while (isLoopActive)
            {
                if (!IsRunning)
                {
                    Thread.Sleep(50);
                    continue;
                }

                long frameStart = System.Environment.TickCount64;

                drawSurface();
                bool hasAbilityTimeLeft = player.IsDashing();

                handleEnemies(hasAbilityTimeLeft);

                if (player.isAlive)
                {
                    bool playerWasHit = false;
                    if (!hasAbilityTimeLeft)
                    {
                        foreach (Enemy enemy in enemies)
                        {
                            if (enemy.isAlive && enemy.IsColliding(player))
                            {
                                playerWasHit = true;
                                break;
                            }
                        }
                    }

                    if (playerWasHit)
                    {
                        player.Reset();
                        foreach (Enemy enemy in enemies)
                        {
                            enemy.Reset();
                        }
                        deaths++;
                    }
                    else
                    {
                        player.CalculateNextControlledMovement(this.angle, this.distance);
                        joystick.CalculateNextControlledMovement(this.angle, this.distance);
                        foreach (Enemy enemy in enemies)
                        {
                            if (enemy.isAlive) enemy.CalculateNextMovement();
                        }
                    }
                }

                int elapsed = (int)(System.Environment.TickCount64 - frameStart);
                int sleepMs = TargetFrameMs - elapsed;
                if (sleepMs > 0)
                {
                    Thread.Sleep(sleepMs);
                }
            }
        }

        private void handleEnemies(bool hasAbilityTimeLeft)
        {
            foreach (Enemy enemy in enemies)
            {
                if (enemy.isAlive)
                {
                    bool shouldDie = enemy.isAlive && hasAbilityTimeLeft && player.IsColliding(enemy);
                    if (shouldDie)
                    {
                        enemy.isAlive = false;
                        kills++;
                    }
                }
            }
        }

        public override bool OnTouchEvent(MotionEvent args)
        {
            int fingerIndex = args.ActionIndex;
            MotionEventActions action = args.ActionMasked;

            switch (action)
            {
                case MotionEventActions.Move:
                    if (fingerIndex == joystickFingerIndex)
                    {
                        Point fingerLocation = new Point((int)args.GetX(fingerIndex), (int)args.GetY(fingerIndex));
                        HandleJoystickTouch(fingerLocation);
                    }
                    break;

                case MotionEventActions.Up:
                    if (fingerIndex == joystickFingerIndex)
                    {
                        this.distance = 0;
                    }
                    break;

                case MotionEventActions.Pointer1Down:
                    HandleDashTouch();
                    break;
            }

            return true;
        }

        private void HandleJoystickTouch(Point fingerLocation)
        {
            this.angle = Utils.GetAngleBetweenPoints(joystick.GetInitLocalPoint(), fingerLocation);
            this.actualDistance = Utils.GetDistanceBetweenPoints(joystick.GetInitLocalPoint(), fingerLocation);
            this.distance = Math.Min(actualDistance, Joystick.joystickWorkingRadius);
        }

        private void HandleDashTouch()
        {
            this.player.InitDash();
        }

        public int GetDeaths()
        {
            return deaths;
        }

        public int GetKills()
        {
            return kills;
        }
    }
}