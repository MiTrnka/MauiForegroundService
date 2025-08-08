using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using System;
using System.Threading;

namespace MauiForegroundService.Platforms.Android;

// Toto je 'Service' atribut, který registruje třídu jako službu v systému Android.
// Parametr 'Name' musí přesně odpovídat názvu služby definovanému v souboru AndroidManifest.xml.
// 'Enabled = true' znamená, že služba je aktivní.
// 'Exported = false' zajišťuje, že službu nemohou spouštět jiné aplikace.
[Service(Name = "com.companyname.mauiforegroundservice.Platforms.Android.SimpleForegroundService",
         Enabled = true,
         Exported = false)]
public class SimpleForegroundService : Service
{
    // Unikátní ID pro notifikaci. Je potřeba pro její pozdější aktualizaci nebo zrušení.
    const int NOTIF_ID = 1001;
    // Unikátní ID pro notifikační kanál (vyžadováno pro Android 8 a novější).
    const string CHANNEL_ID = "maui_fg_channel";
    // Deklarace časovače, který bude provádět opakovanou práci na pozadí.
    Timer? _timer;
    // Jednoduché počítadlo pro demonstraci aktualizace notifikace.
    int _count = 0;

    /// <summary>
    /// Tato metoda se volá pouze jednou, když je služba poprvé vytvořena.
    /// Je to ideální místo pro inicializační kód, který se má provést jen jednou.
    /// </summary>
    public override void OnCreate()
    {
        // Zavolání základní implementace metody.
        base.OnCreate();
        // Vytvoření notifikačního kanálu, který je nutný pro zobrazení notifikací na Androidu 8+.
        CreateNotificationChannel();
    }

    /// <summary>
    /// Tato metoda se volá pokaždé, když je služba spuštěna pomocí StartService() nebo StartForegroundService().
    /// Zde se odehrává hlavní logika služby.
    /// </summary>
    public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
    {
        // Tento příkaz je nejdůležitější. Přepne službu do režimu "Foreground" (na popředí).
        // Musí být zavolán do několika sekund po spuštění služby, jinak systém aplikaci ukončí.
        // Zobrazí uživateli trvalou notifikaci.
        StartForeground(NOTIF_ID, BuildNotification("Service started"));

        // Vytvoření a spuštění časovače, který vykoná zadanou akci každých 5 sekund.
        // První '5000' znamená, že poprvé se akce spustí po 5 sekundách.
        // Druhé '5000' znamená, že se bude opakovat každých 5 sekund.
        _timer = new Timer(state =>
        {
            // Zvýšení počítadla.
            _count++;
            // Získání správce notifikací, abychom mohli notifikaci aktualizovat.
            var nm = NotificationManagerCompat.From(this);
            // Aktualizace stávající notifikace (díky stejnému NOTIF_ID) s novým textem.
            nm.Notify(NOTIF_ID, BuildNotification($"Ticks: {_count}"));
        }, null, 5000, 5000);

        // Návratová hodnota 'Sticky' říká systému, aby se pokusil službu znovu spustit,
        // pokud by ji systém v budoucnu ukončil kvůli nedostatku paměti.
        return StartCommandResult.Sticky;
    }

    /// <summary>
    /// Tato metoda se volá, když je služba ukončována (např. voláním StopService()).
    /// Je to místo pro "úklid" – uvolnění zdrojů, zastavení běžících úloh atd.
    /// </summary>
    public override void OnDestroy()
    {
        // Zavolání základní implementace.
        base.OnDestroy();
        // Zastavení a uvolnění časovače, aby již neběžel na pozadí.
        _timer?.Dispose();
        // Nastavení časovače na null pro jistotu.
        _timer = null;
    }

    /// <summary>
    /// Tato metoda je pro "vázané" služby (Bound Services). Pro naši jednoduchou službu
    /// na popředí ji nepotřebujeme, proto vracíme null.
    /// </summary>
    public override IBinder? OnBind(Intent? intent) => null;

    /// <summary>
    /// Pomocná metoda pro vytvoření notifikačního kanálu.
    /// Pro Android 8 (API 26) a novější je povinné definovat kanál pro každou notifikaci.
    /// </summary>
    void CreateNotificationChannel()
    {
        // Podmínka zjišťuje, zda aplikace běží na dostatečně nové verzi Androidu.
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            // Vytvoření nového kanálu s ID, názvem a nízkou důležitostí (aby nevyskakovala a nerušila).
            var chan = new NotificationChannel(CHANNEL_ID, "MAUI Foreground Service", NotificationImportance.Low)
            {
                Description = "Foreground service for demo"
            };
            // Získání systémové služby pro správu notifikací.
            var nm = (NotificationManager)GetSystemService(NotificationService);
            // Registrace (vytvoření) našeho kanálu v systému.
            nm.CreateNotificationChannel(chan);
        }
    }

    /// <summary>
    /// Pomocná metoda, která sestaví a vrátí objekt notifikace.
    /// </summary>
    /// <param name="text">Text, který se zobrazí v těle notifikace.</param>
    /// <returns>Objekt notifikace.</returns>
    Notification BuildNotification(string text)
    {
        // Použití NotificationCompat.Builder pro snadné a zpětně kompatibilní sestavení notifikace.
        // Jako druhý parametr se předává ID notifikačního kanálu.
        var builder = new NotificationCompat.Builder(this, CHANNEL_ID)
            // Nastavení titulku notifikace.
            .SetContentTitle("MAUI Foreground Service")
            // Nastavení hlavního textu notifikace (zde se zobrazuje počítadlo).
            .SetContentText(text)
            // Nastavení malé ikonky, která se zobrazí ve stavové liště.
            .SetSmallIcon(Resource.Mipmap.appicon)
            // Klíčové nastavení: notifikace je "probíhající" a uživatel ji nemůže jednoduše odsunout.
            .SetOngoing(true);

        // Sestavení a vrácení finálního objektu notifikace.
        return builder.Build();
    }
}