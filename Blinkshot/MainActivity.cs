using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using AndroidX.Core.App;
using SQLite;
using System.IO;
using System.Timers;
using Blinkshot.Models;
using Blinkshot.UI;

namespace Blinkshot
{
    [Activity(Label = "@string/app_name", Theme = "@style/AppTheme", MainLauncher = true)]
    public class MainActivity : AppCompatActivity
    {
        private ViewGroup frame;
        MovementView movementView;
        Button btStart;
        Button btQuit;
        Button btPauseResume;
        Button btPauseQuit;
        public TextView tvDeaths;
        public TextView tvKills;
        public TextView tvTimer;
        private bool isThreadRunning;

        private int kills;
        private int deaths;

        private const int NotificationId = 1;
        private const string ChannelId = "blinkshot_breaks";
        private const string ChannelName = "Break Reminders";
        private const string ChannelDescription = "Reminds you to take a break while playing Blinkshot";
        private const int BreakTimerSeconds = 1800; // 30 minutes
        private const int StatsPollIntervalMs = 200;

        private Timer timer;
        private int secondsRemaining;
        private Handler timerHandler;
        private Handler statsHandler;
        private int lastDisplayedKills = -1;
        private int lastDisplayedDeaths = -1;

        private SQLiteConnection dbCon;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_movement);
            frame = FindViewById<ViewGroup>(Resource.Id.flMainFrame);
            btStart = FindViewById<Button>(Resource.Id.btStart);
            btQuit = FindViewById<Button>(Resource.Id.btQuit);
            btPauseResume = FindViewById<Button>(Resource.Id.btPauseResume);
            btPauseQuit = FindViewById<Button>(Resource.Id.btPauseQuit);
            tvKills = FindViewById<TextView>(Resource.Id.tvKills);
            tvDeaths = FindViewById<TextView>(Resource.Id.tvDeaths);
            tvTimer = FindViewById<TextView>(Resource.Id.tvTimer);

            SupportActionBar?.Hide();
            isThreadRunning = true;
            CreateNotificationChannel();

            SetupButtons();
            SetupDBConnection();
            LoadUserDataFromDb();
        }

        private void SetupButtons()
        {
            btStart.Click += BtStart_Click;
            btQuit.Click += BtQuit_Click;
            btPauseResume.Click += BtPauseResume_Click;
            btPauseQuit.Click += BtPauseQuit_Click;
        }

        private void SetupDBConnection()
        {
            this.dbCon = new SQLiteConnection(GetDbPath());
            this.dbCon.CreateTable<UserData>();
        }

        private string GetDbPath()
        {
            string dir = FilesDir.AbsolutePath;
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "Blinkshot.DB");
        }

        private void LoadUserDataFromDb()
        {
            UserData userData = getUserData();
            this.kills = userData.Kills;
            this.deaths = userData.Deaths;
        }

        private UserData getUserData()
        {
            string deviceId = GetDeviceId();

            UserData userData = this.dbCon.Find<UserData>(deviceId);
            return userData ?? new UserData();
        }

        private string GetDeviceId()
        {
            return Android.Provider.Settings.Secure.GetString(Application.Context.ContentResolver, Android.Provider.Settings.Secure.AndroidId);
        }


        private void BtStart_Click(object sender, System.EventArgs e)
        {
            StopBreakTimer();

            if (movementView == null)
            {
                movementView = new MovementView(this, frame.Width, frame.Height);
            }

            StartTimer();
            UpdateTimerText();
            StartStatsPolling();

            btPauseResume.Visibility = ViewStates.Visible;
            tvKills.Visibility = ViewStates.Visible;
            tvDeaths.Visibility = ViewStates.Visible;
            tvTimer.Visibility = ViewStates.Visible;
            FindViewById<ViewGroup>(Resource.Id.menuLayout).Visibility = ViewStates.Gone;
            if (movementView.Parent == null)
            {
                frame.AddView(movementView, 0);
            }
            movementView.Start(this.kills, this.deaths);
        }

        private void StartTimer()
        {
            secondsRemaining = BreakTimerSeconds;
            timerHandler = new Handler(Looper.MainLooper);

            timer = new Timer();
            timer.Interval = 1000;
            timer.Elapsed += Timer_Elapsed;

            timer.Start();
        }
        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            secondsRemaining--;

            if (secondsRemaining <= 0)
            {
                StopBreakTimer();

                RunOnUiThread(() =>
                {
                    ShowNotification("You've been playing for a while — consider taking a short break!");
                });
            }
            else
            {
                timerHandler?.Post(UpdateTimerText);
            }
        }

        private void StopBreakTimer()
        {
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
                timer = null;
            }
        }

        private void StartStatsPolling()
        {
            isThreadRunning = true;
            statsHandler = new Handler(Looper.MainLooper);
            statsHandler.Post(UpdateStatsText);
        }

        private void StopStatsPolling()
        {
            isThreadRunning = false;
            statsHandler?.RemoveCallbacks(UpdateStatsText);
        }

        private void UpdateStatsText()
        {
            if (!isThreadRunning)
                return;

            if (movementView != null)
            {
                int currentKills = movementView.GetKills();
                int currentDeaths = movementView.GetDeaths();
                if (currentKills != lastDisplayedKills || currentDeaths != lastDisplayedDeaths)
                {
                    this.kills = currentKills;
                    this.deaths = currentDeaths;
                    lastDisplayedKills = currentKills;
                    lastDisplayedDeaths = currentDeaths;
                    tvKills.Text = $"Kills: {kills}";
                    tvDeaths.Text = $"Deaths: {deaths}";
                }
            }

            statsHandler?.PostDelayed(UpdateStatsText, StatsPollIntervalMs);
        }


        private void UpdateTimerText()
        {
            int hours = secondsRemaining / 3600;
            int minutes = (secondsRemaining % 3600) / 60;
            int seconds = secondsRemaining % 60;

            RunOnUiThread(() =>
            {
                tvTimer.Text = string.Format("{0:D2}:{1:D2}:{2:D2}", hours, minutes, seconds);
            });
        }

        private void BtQuit_Click(object sender, System.EventArgs e)
        {
            Finish();
        }
        private void BtPauseResume_Click(object sender, System.EventArgs e)
        {
            if (movementView == null)
                return;

            movementView.IsRunning = !movementView.IsRunning;
            btPauseResume.Text = movementView.IsRunning
                ? GetString(Resource.String.Pause)
                : GetString(Resource.String.Resume);
            btPauseQuit.Visibility = (btPauseQuit.Visibility == ViewStates.Visible)
                ? ViewStates.Invisible
                : ViewStates.Visible;
        }

        private void BtPauseQuit_Click(object sender, System.EventArgs e)
        {
            if (movementView != null)
            {
                this.deaths = movementView.GetDeaths();
                this.kills = movementView.GetKills();
            }
            SaveUserDataToDb();
            movementView?.Stop();
            Finish();
        }

        private void SaveUserDataToDb()
        {
            if (dbCon == null)
                return;

            UserData ud = new UserData()
            {
                DeviceId = GetDeviceId(),
                Kills = this.kills,
                Deaths = this.deaths
            };
            dbCon.InsertOrReplace(ud);
        }

        public override void OnWindowFocusChanged(bool hasFocus)
        {
            base.OnWindowFocusChanged(hasFocus);
            if (hasFocus && movementView == null && frame.Width > 0 && frame.Height > 0)
            {
                movementView = new MovementView(this, frame.Width, frame.Height);
            }
        }

        protected override void OnPause()
        {
            base.OnPause();
            if (movementView != null)
            {
                this.kills = movementView.GetKills();
                this.deaths = movementView.GetDeaths();
                SaveUserDataToDb();
            }
        }

        protected override void OnDestroy()
        {
            StopStatsPolling();
            StopBreakTimer();
            movementView?.Stop();
            dbCon?.Close();
            base.OnDestroy();
        }

        private void CreateNotificationChannel()
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                var channel = new NotificationChannel(ChannelId, ChannelName, NotificationImportance.Default)
                {
                    Description = ChannelDescription
                };

                var notificationManager = (NotificationManager)GetSystemService(NotificationService);
                notificationManager.CreateNotificationChannel(channel);
            }
        }

        private void ShowNotification(string message)
        {
            Intent intent = new Intent(this, typeof(MainActivity));
            intent.AddFlags(ActivityFlags.SingleTop);
            PendingIntent pendingIntent = PendingIntent.GetActivity(this, 0, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

            NotificationCompat.Builder builder = new NotificationCompat.Builder(this, ChannelId)
                .SetContentTitle("Blinkshot")
                .SetContentText(message)
                .SetSmallIcon(Resource.Drawable.notification_icon)
                .SetAutoCancel(true)
                .SetContentIntent(pendingIntent);

            NotificationManagerCompat notificationManager = NotificationManagerCompat.From(this);
            notificationManager.Notify(NotificationId, builder.Build());
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
    }
}