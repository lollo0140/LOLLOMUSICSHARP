using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Text.Json.Nodes;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using ElectronNET.API;
using ElectronNET.API.Entities;
using YoutubeMusic;
using System.Drawing;
using LOLLOMUSICX;
using System.Net.Http;

class Program
{
    public static YTMusicSharp yTMusicClient;
    public static string userSessionJSON = Path.Combine(AppContext.BaseDirectory, "session.json");
    public static string cachedVideosPath = Path.Combine(AppContext.BaseDirectory, "cached");
    public static string cachedImmagesPath = Path.Combine(AppContext.BaseDirectory, "imgs");
    public static string settingsJSONPath = Path.Combine(AppContext.BaseDirectory, "settings.json");
    public static string downloadPAth = Path.Combine(AppContext.BaseDirectory, "download");
    public static string JSONDownloadsPath = Path.Combine(AppContext.BaseDirectory, "downloaded.json");
    public static string CanvasPath = Path.Combine(AppContext.BaseDirectory, "canvas");

    //CHAHCED INFO

    public static string AppdataCachePath = Path.Join(AppContext.BaseDirectory, "cacheddata");



    private static void PreAppOperations()
    {

        //setting up paths

        string AppDataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "lollomusicx"
        );

        if (!Directory.Exists(AppDataDirectory)) Directory.CreateDirectory(AppDataDirectory);

        userSessionJSON = Path.Combine(AppDataDirectory, "session.json");
        settingsJSONPath = Path.Combine(AppDataDirectory, "settings.json");
        JSONDownloadsPath = Path.Combine(AppDataDirectory, "downloaded.json");

        AppdataCachePath = Path.Combine(AppDataDirectory, "cacheddata");




        if (!Directory.Exists(cachedVideosPath)) Directory.CreateDirectory(cachedVideosPath);
        if (!Directory.Exists(cachedImmagesPath)) Directory.CreateDirectory(cachedImmagesPath);
        if (!Directory.Exists(downloadPAth)) Directory.CreateDirectory(downloadPAth);
        if (!Directory.Exists(CanvasPath)) Directory.CreateDirectory(CanvasPath);
        if (!Directory.Exists(AppdataCachePath)) Directory.CreateDirectory(AppdataCachePath);

        if (File.Exists(userSessionJSON))
            yTMusicClient = new((JsonObject)JsonNode.Parse(File.ReadAllText(userSessionJSON)));
        else
            yTMusicClient = new();


        if (!File.Exists(settingsJSONPath))
        {
            CreateSettingsFile();
        }

        JsonObject settings = (JsonObject)JsonNode.Parse(File.ReadAllText(settingsJSONPath));
        if (settings["localData"]?["downloadPath"]?.GetValue<string>() != "none")
            downloadPAth = settings["localData"]["downloadPath"].GetValue<string>();

        Utility.ValidateDownloaded();

        DiscordRPCHandler.InitializeClient();

    }

    public static void Main(string[] args)
    {

        PreAppOperations();

        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.WebHost.UseElectron(args);

        var app = builder.Build();

        ApiMaps.MapApiPorts(app);

        app.UseDefaultFiles();
        app.UseStaticFiles();

        app.MapFallbackToFile("index.html");

        app.UseRouting();
        app.UseAuthorization();
        app.MapControllers();

        if (HybridSupport.IsElectronActive)
        {
            // GPU attiva per rendering più fluido. Se su una macchina dà problemi,
            // sostituisci queste righe con: Electron.App.CommandLine.AppendSwitch("disable-gpu");
            Electron.App.CommandLine.AppendSwitch("enable-gpu-rasterization");
            Electron.App.CommandLine.AppendSwitch("enable-zero-copy");
            Electron.App.CommandLine.AppendSwitch("js-flags", "--max-old-space-size=512");

            Electron.App.SetAppUserModelId("com.LOLLOMUSICX.app");

            app.Lifetime.ApplicationStarted.Register(() =>
            {
                Task.Run(async () => await CreateElectronWindowAsync(app));
            });
        }

        app.Run();
    }

    static void CreateTray(WebApplication app, BrowserWindow window)
    {
#if WINDOWS
        var menuItems = new MenuItem[]
        {
            new MenuItem { Label = "Mostra App", Click = () => window.Show() },
            new MenuItem { Label = "Nascondi", Click = () => window.Hide() },
            new MenuItem { Type = MenuType.separator },
            new MenuItem { Label = "Esci", Click = () => Electron.App.Quit() }
        };

        string iconPath = GetAppIconPath();
        if (File.Exists(iconPath))
        {
            Task.Run(async () =>
            {
                await Electron.Tray.Show(iconPath, menuItems);
                await Electron.Tray.SetToolTip("LOLLOMUSICX");
            });
        }
#endif
    }

    // Su Windows Electron usa i file .ico per l'icona di finestra, taskbar e tray.
    // Sulle altre piattaforme resta valido il PNG.
    static string GetAppIconPath()
    {
        string icoPath = Path.Combine(AppContext.BaseDirectory, "Icon.ico");
        if (OperatingSystem.IsWindows() && File.Exists(icoPath))
            return icoPath;

        return Path.Combine(AppContext.BaseDirectory, "Icon.png");
    }

    static void CreateSettingsFile()
    {

        JsonObject settings = new()
        {
            ["appearence"] = new JsonObject
            {
                ["winStyle"] = "float",
                ["backgroundstyle"] = "def",
                ["usecustomcss"] = false,
                ["customcsspath"] = ""

            },
            ["player"] = new JsonObject
            {
                ["showcanvas"] = false,
                ["showtrackinfo"] = true
            },
            ["localData"] = new JsonObject
            {
                ["downloadPath"] = "none"
            }
        };

        Utility.WriteJsonFile(settingsJSONPath, settings);

    }

    static async Task CreateElectronWindowAsync(WebApplication app)
    {
        string preloadPath = Path.Combine(AppContext.BaseDirectory, "preload.js");
        if (!File.Exists(preloadPath))
        {
            preloadPath = Path.Combine(Directory.GetCurrentDirectory(), "preload.js");
        }

        var settings = Utility.ReadJsonObject(settingsJSONPath);

        bool isPill = settings["appearence"]["winStyle"].GetValue<string>().Equals("pill");

        var options = new BrowserWindowOptions
        {
            Title = "LOLLOMUSICX",
            Icon = GetAppIconPath(),
            Frame = false,
            AutoHideMenuBar = true,
            Show = true,
            Transparent = isPill,
            BackgroundColor = isPill ? "#00000000" : "black",
            Resizable = !isPill,
            Movable = true,
            MinHeight = isPill ? 0 : 750,
            MinWidth = isPill ? 0 : 1400,
            Height = isPill ? 0 : 750,
            Width = isPill ? 0 : 1400,
            SkipTaskbar = isPill,
            AlwaysOnTop = isPill,
            WebPreferences = new WebPreferences
            {
                ContextIsolation = true,
#if DEBUG
                DevTools = true,
#else
                DevTools = false,
#endif
                NodeIntegration = false,
                BackgroundThrottling = false,
                Offscreen = false,
                Preload = preloadPath
            }
        };

        var window = await Electron.WindowManager.CreateWindowAsync(options);

        _ = IpcMain.RegisterEvents(window);
        IpcMain.RegisterHandlers(window);


#if DEBUG
        window.LoadURL("http://localhost:5173/");
#else
        window.LoadURL($"http://127.0.0.1:{BridgeSettings.WebPort}/");
#endif

        //window.LoadURL($"http://127.0.0.1:{BridgeSettings.WebPort}/");

        string shortcut = "CommandOrControl+Shift+M";

        Electron.GlobalShortcut.Register(shortcut, async () =>
        {
            if (!isPill) return;

            System.Console.WriteLine("Shortcut attivato!");

            await IpcMain.SetWinHide(window, false);

            Electron.IpcMain.Send(window, "showWin");
        });

        CreateTray(app, window);

        if (isPill) FlyoutWindow.setWinOpenedPosition(window);
    }
}
