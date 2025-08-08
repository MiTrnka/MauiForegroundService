using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using System;
using System.Threading;

namespace MauiForegroundService.Platforms.Android
{
    // Pevné Java jméno (musí odpovídat ApplicationId v .csproj)
    [Service(Name = "com.companyname.mauiforegroundservice.Platforms.Android.SimpleForegroundService",
             Enabled = true,
             Exported = false)]
    public class SimpleForegroundService : Service
    {
        const int NOTIF_ID = 1001;
        const string CHANNEL_ID = "maui_fg_channel";
        Timer? _timer;
        int _count = 0;

        public override void OnCreate()
        {
            base.OnCreate();
            CreateNotificationChannel();
        }

        public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
        {
            // Musíme volat StartForeground co nejdříve
            StartForeground(NOTIF_ID, BuildNotification("Service started"));

            // Jednoduchá opakovaná práce, kterou budeš vidět v notifikaci
            _timer = new Timer(state =>
            {
                _count++;
                var nm = NotificationManagerCompat.From(this);
                nm.Notify(NOTIF_ID, BuildNotification($"Ticks: {_count}"));
            }, null, 5000, 5000);

            return StartCommandResult.Sticky;
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            _timer?.Dispose();
            _timer = null;
        }

        // Používáme IBinder importované přes 'using Android.OS;'
        public override IBinder? OnBind(Intent? intent) => null;

        void CreateNotificationChannel()
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                var chan = new NotificationChannel(CHANNEL_ID, "MAUI Foreground Service", NotificationImportance.Low)
                {
                    Description = "Foreground service for demo"
                };
                var nm = (NotificationManager)GetSystemService(NotificationService);
                nm.CreateNotificationChannel(chan);
            }
        }

        Notification BuildNotification(string text)
        {
            var builder = new NotificationCompat.Builder(this, CHANNEL_ID)
                .SetContentTitle("MAUI Foreground Service")
                .SetContentText(text)
                .SetSmallIcon(Resource.Mipmap.appicon)
                .SetOngoing(true);

            return builder.Build();
        }
    }
}