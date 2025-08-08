using System;
using Microsoft.Maui.Controls;

#if ANDROID
using Android.Content;
using Android.OS;
using Android;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using Android.App;
using Microsoft.Maui.ApplicationModel;
#endif

namespace MauiForegroundService;

public partial class MainPage : ContentPage
{
    const int POST_NOTIF_REQ = 1001;

    public MainPage()
    {
        InitializeComponent();
    }

    private async void StartService_Clicked(object sender, EventArgs e)
    {
#if ANDROID
        // 1) pro Android 13+ požádej o POST_NOTIFICATIONS (aby notifikace byly viditelné)
        if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu)
        {
            var permission = Manifest.Permission.PostNotifications;
            var ctx = Android.App.Application.Context;
            if (ContextCompat.CheckSelfPermission(ctx, permission) != Android.Content.PM.Permission.Granted)
            {
                var activity = Platform.CurrentActivity;
                ActivityCompat.RequestPermissions(activity, new[] { permission }, POST_NOTIF_REQ);
                // Požadavek je asynchronní — notifikace se může ukázat i bez uděleného práva, ale lepší vyžádat.
            }
        }

        // 2) spustit foreground service
        var intent = new Intent(Android.App.Application.Context, typeof(Platforms.Android.SimpleForegroundService));
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            Android.App.Application.Context.StartForegroundService(intent);
        else
            Android.App.Application.Context.StartService(intent);

        StatusLabel.Text = "Service requested to start (check notification).";
#else
        StatusLabel.Text = "Start not supported on this platform.";
#endif
    }

    private void StopService_Clicked(object sender, EventArgs e)
    {
#if ANDROID
        var intent = new Intent(Android.App.Application.Context, typeof(Platforms.Android.SimpleForegroundService));
        Android.App.Application.Context.StopService(intent);
        StatusLabel.Text = "Service stop requested.";
#else
        StatusLabel.Text = "Stop not supported on this platform.";
#endif
    }
}
