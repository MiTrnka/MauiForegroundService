using System;
using Microsoft.Maui.Controls;

// Blok 'using' specifický pro Android. Zpřístupní třídy pro práci s Intent, oprávněními atd.
// Tento blok bude použit pouze při kompilaci pro platformu Android.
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
    // Konstanta pro identifikaci naší žádosti o oprávnění. Může to být jakékoliv celé číslo.
    const int POST_NOTIF_REQ = 1001;

    public MainPage()
    {
        InitializeComponent();
    }

    // Metoda, která se zavolá po kliknutí na tlačítko "Start foreground service".
    private async void StartService_Clicked(object sender, EventArgs e)
    {
        // Podmínka kompilátoru, která zajistí, že následující kód bude součástí aplikace pouze pro Android.
#if ANDROID
        // KROK 1: Zjištění verze Androidu a vyžádání oprávnění pro notifikace.
        // Pro Android 13 (API 33, kódové jméno Tiramisu) a novější je nutné explicitně požádat o oprávnění k zobrazování notifikací.
        if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu)
        {
            // Název oprávnění, které chceme zkontrolovat/vyžádat.
            var permission = Manifest.Permission.PostNotifications;
            // Získání globálního kontextu aplikace, který je nutný pro práci se systémovými službami.
            var ctx = Android.App.Application.Context;

            // Zkontrolujeme, zda aplikace JEŠTĚ NEMÁ udělené oprávnění.
            if (ContextCompat.CheckSelfPermission(ctx, permission) != Android.Content.PM.Permission.Granted)
            {
                // Získání aktuální "Activity" (obrazovky), aby se dialog pro oprávnění měl kde zobrazit.
                var activity = Platform.CurrentActivity;
                // Zobrazení systémového dialogu, který požádá uživatele o udělení oprávnění.
                ActivityCompat.RequestPermissions(activity, new[] { permission }, POST_NOTIF_REQ);
                // Požadavek je asynchronní, kód pokračuje dál, i když uživatel ještě neodpověděl.
            }
        }

        // KROK 2: Spuštění samotné služby na popředí.
        // Vytvoření "Intentu", který jednoznačně identifikuje naši službu, kterou chceme spustit.
        var intent = new Intent(Android.App.Application.Context, typeof(Platforms.Android.SimpleForegroundService));

        // Pro Android 8 (API 26, Oreo) a novější je nutné použít speciální metodu StartForegroundService.
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            Android.App.Application.Context.StartForegroundService(intent);
        // Pro starší verze Androidu stačí použít standardní metodu StartService.
        else
            Android.App.Application.Context.StartService(intent);

        // Aktualizace textu na obrazovce, aby uživatel věděl, co se stalo.
        StatusLabel.Text = "Service requested to start (check notification).";
#else
        // Pokud aplikace neběží na Androidu, zobrazíme informativní zprávu.
        StatusLabel.Text = "Start not supported on this platform.";
#endif
    }

    // Metoda, která se zavolá po kliknutí na tlačítko "Stop foreground service".
    private void StopService_Clicked(object sender, EventArgs e)
    {
        // Podmínka kompilátoru, která zajistí, že kód bude součástí aplikace pouze pro Android.
#if ANDROID
        // Vytvoření "Intentu", který opět identifikuje naši službu, tentokrát abychom ji mohli zastavit.
        var intent = new Intent(Android.App.Application.Context, typeof(Platforms.Android.SimpleForegroundService));
        // Příkaz systému Android k zastavení služby identifikované daným intentem.
        Android.App.Application.Context.StopService(intent);
        // Informování uživatele, že byla odeslána žádost o zastavení.
        StatusLabel.Text = "Service stop requested.";
#else
        // Pokud aplikace neběží na Androidu, zobrazíme informativní zprávu.
        StatusLabel.Text = "Stop not supported on this platform.";
#endif
    }
}