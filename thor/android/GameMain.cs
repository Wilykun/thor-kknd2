using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using Android.Util;

namespace ThorKKND2;

/// Managed entry point, runs on the SDL thread: unpacks engine/mod data, then starts OpenRA.
public static class GameMain
{
	public const string Tag = "ThorKKND2";
	public static string DataDir = "", SupportDir = "";

	public static int Run()
	{
		try
		{
			var app = MainApplication.Instance;
			// Thor v0.3.5: pencatat crash + breadcrumb sejak tahap boot
			// paling awal, supaya crash startup berikutnya ada buktinya.
			ThorCrashLog.Init(app);
			ThorCrashLog.Breadcrumb("boot: mulai");
			DataDir = Path.Combine(app.FilesDir!.AbsolutePath, "game");
			SupportDir = Paths.Support(app);
			Directory.CreateDirectory(SupportDir);
			ThorCrashLog.Breadcrumb("boot: unpack data");
			UnpackData(app);
			var maps = Paths.ImportedMaps(app);
			if (!OpenRA.Mods.OpenKrush.Thor.Gen2MapImporter.IsCurrent(maps))
			{
				// importer changed with an app update: rebuild the maps from the already imported levels
				if (Directory.Exists(maps))
					Directory.Delete(maps, true);
				OpenRA.Mods.OpenKrush.Thor.Gen2MapImporter.ImportAll(Paths.Content(app), maps, m => Log.Warn(Tag, m));
			}
			ThorCrashLog.Breadcrumb("boot: impor map selesai");
			MapNativeLibraries();
			Environment.SetEnvironmentVariable("OPENRA_BUNDLED_ASSEMBLIES", "1");
			OpenRA.Game.ThorBreadcrumb = ThorCrashLog.Breadcrumb;
			ThorCrashLog.Breadcrumb("boot: muat pengaturan");
			ThorSettings.Load(app);

			// Mode tampilan: "console" (dual-screen) memakai deck layar bawah dan menyembunyikan
			// sidebar bawaan; "hp" (satu layar) menampilkan sidebar bawaan karena deck tidak ada.
			// "auto" memilih console hanya bila memang ada layar kedua (AYN Thor).
			var dm = (Android.Hardware.Display.DisplayManager)app.GetSystemService(Android.Content.Context.DisplayService)!;
			var displays = dm.GetDisplays() ?? Array.Empty<Android.Views.Display>();
			// Layar kedua sungguhan = kategori Presentation (seperti DeckHost).
			// DisplayId != 0 saja salah: HP melaporkan display virtual, sehingga
			// mode Otomatis masuk Console dan kursor panah PC muncul tiba-tiba.
			var hasSecondDisplay = (dm.GetDisplays(Android.Hardware.Display.DisplayManager.DisplayCategoryPresentation)?.Length ?? 0) > 0;
			var consoleMode = ThorSettings.DisplayMode == "console"
				|| (ThorSettings.DisplayMode != "hp" && hasSecondDisplay);
			OpenRA.Mods.OpenKrush.Thor.ThorDeckBridge.HideSidebar = consoleMode;
			// HP satu layar: kursor panah PC disembunyikan (sentuh, bukan mouse).
			OpenRA.Mods.OpenKrush.Thor.ThorGameSettings.HideTouchCursor = !hasSecondDisplay; // HP satu layar: panah tidak boleh muncul, mode apa pun
			OpenRA.Mods.OpenKrush.Thor.ThorGameSettings.DeckActive = consoleMode;
			Log.Info(Tag, $"display mode={ThorSettings.DisplayMode} console={consoleMode} displays={displays.Length}");

			// Ukuran layar asli (landscape) supaya fullscreen pas, tanpa strip hitam SDL.
			var main = displays.FirstOrDefault(d => d.DisplayId == 0) ?? displays.FirstOrDefault();
			var size = new Android.Graphics.Point();
			main?.GetRealSize(size);
			var screenW = Math.Max(size.X, size.Y);
			var screenH = Math.Min(size.X, size.Y);
			if (screenW <= 0 || screenH <= 0)
			{
				screenW = 1920;
				screenH = 1080;
			}

			// Ukuran UI: UIScale dihitung dari tinggi layar asli supaya tombol/teks pas disentuh
			// di HP (target tinggi logis lebih kecil = UI lebih besar), tanpa memotong panel
			// 600px (lobby/pengaturan/pilihan map). Console dual-screen tetap skala lama.
			var density = app.Resources!.DisplayMetrics!.Density;

			// Mode performa: Otomatis/60 FPS render resolusi asli supaya
			// koordinat sentuh = piksel fisik dan klik menu pasti kena;
			// hanya Hemat render 0,67x (lihat ThorGameSettings.RenderScale).
			var renderScale = consoleMode ? 1f : OpenRA.Mods.OpenKrush.Thor.ThorGameSettings.RenderScale;
			var renderW = Math.Max(960, (int)(screenW * renderScale));
			var renderH = Math.Max(540, (int)(screenH * renderScale));
			var uiScale = OpenRA.Mods.OpenKrush.Thor.ThorGameSettings.UiScaleFor(renderW, renderH, consoleMode, density);
			Log.Info(Tag, $"ui size={ThorSettings.UiSize} density={density} scale={uiScale:0.00} effective={renderW / uiScale:0}x{renderH / uiScale:0} perf={ThorSettings.PerfMode} render={renderW}x{renderH}");

			ThorCrashLog.Breadcrumb("boot: pasang input sentuh");
			ThorInput.Install();
			SDL2.SDL.SDL_SetHint(SDL2.SDL.SDL_HINT_TOUCH_MOUSE_EVENTS, "0"); // sentuh diterjemahkan engine asli (Sdl2Input.HandleFinger)

			var args = new List<string>
			{
				"Game.Mod=openkrush_gen2",
				"Engine.EngineDir=" + Path.Combine(DataDir, "engine"),
				"Engine.ModSearchPaths=" + Path.Combine(DataDir, "mods") + "," + Path.Combine(DataDir, "engine", "mods"),
				"Engine.SupportDir=" + SupportDir,
				"Graphics.GLProfile=Embedded",
				"Graphics.Mode=PseudoFullscreen",
				$"Graphics.FullscreenSize={renderW},{renderH}",
				$"Graphics.WindowedSize={renderW},{renderH}",
				// Tanpa cap ini render terikat tick logika 40ms (maks ~25 FPS).
				"Graphics.CapFramerate=True",
				"Graphics.MaxFramerate=" + (ThorSettings.PerfMode == "hemat" ? "30" : "60"),
				"Graphics.CapFramerateToGameFps=False",
				"Graphics.VSync=" + (ThorSettings.PerfMode == "60" ? "False" : "True"),
				"Graphics.UIScale=" + uiScale.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
				"Graphics.ViewportDistance=Close", // world at an integer 2x zoom (960x540 view); "Medium" gave 1.5x = uneven pixels
				"Graphics.DisableHardwareCursors=True", // Android shows no SDL cursor without a mouse; the stick needs a visible one // 6" 1080p screen: OpenRA's UI at 1280x720 logical
				// offline handheld: no telemetry, news or version checks; touch/stick instead of edge scrolling
				"Debug.SendSystemInformation=False",
				"Debug.SystemInformationVersionPrompt=4",
				"Debug.CheckVersion=False",
				"Game.FetchNews=False",
				"Game.ViewportEdgeScroll=False",
				"Game.IntroductionPromptVersion=1",
				"Sound.Mute=False", // Thor v0.3.4: suara tidak boleh hilang karena mute tersimpan
				"Game.UseClassicMouseStyle=True", // touch: tap selects AND commands (move/attack); B / two-finger tap = deselect
			};
			var extra = Path.Combine(SupportDir, "launch-args.txt"); // optional debug args, one per line
			if (File.Exists(extra))
				foreach (var line in File.ReadAllLines(extra).Where(l => l.Contains('=')))
				{
					args.RemoveAll(a => a.StartsWith(line.Substring(0, line.IndexOf('=') + 1)));
					args.Add(line.Trim());
				}

			// debug: "Thor.Sidebar=1" in launch-args.txt shows OpenKrush's own sidebar again
			if (args.Remove("Thor.Sidebar=1"))
				OpenRA.Mods.OpenKrush.Thor.ThorDeckBridge.HideSidebar = false;

			ThorCrashLog.Breadcrumb("boot: mulai OpenRA (menu utama)");
			Log.Info(Tag, "starting OpenRA: " + string.Join(" ", args));
			return (int)OpenRA.Game.InitializeAndRun(args.ToArray());
		}
		catch (Exception e)
		{
			Log.Error(Tag, e.ToString());
			ThorCrashLog.Breadcrumb("CRASH startup: " + e);
			try { File.WriteAllText(Path.Combine(SupportDir, "thor-crash.txt"), e.ToString()); } catch { }

			// Proses harus benar-benar mati: kalau tidak, membuka aplikasi lagi
			// hanya menampilkan layar hitam dari activity lama yang sudah selesai.
			Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
			return 1;
		}
	}

	static void UnpackData(Android.Content.Context ctx)
	{
		var stamp = ctx.PackageManager!.GetPackageInfo(ctx.PackageName!, 0)!.LastUpdateTime.ToString();
		var stampFile = Path.Combine(DataDir, ".stamp");
		if (File.Exists(stampFile) && File.ReadAllText(stampFile) == stamp)
			return;

		if (Directory.Exists(DataDir))
			Directory.Delete(DataDir, true);
		Directory.CreateDirectory(DataDir);
		using (var asset = ctx.Assets!.Open("data.zip"))
		using (var zip = new ZipArchive(asset))
			zip.ExtractToDirectory(DataDir);
		File.WriteAllText(stampFile, stamp);
	}

	// OpenRA's bindings use desktop library names; map them to the .so files shipped in the APK.
	static void MapNativeLibraries()
	{
		static string? Map(string name) =>
			name.Contains("SDL2", StringComparison.OrdinalIgnoreCase) ? "libSDL2.so" :
			name.Contains("oal", StringComparison.OrdinalIgnoreCase) || name.Contains("openal", StringComparison.OrdinalIgnoreCase) ? "libsoft_oal.so" :
			name.Contains("freetype", StringComparison.OrdinalIgnoreCase) ? "libfreetype6.so" :
			name.Contains("lua", StringComparison.OrdinalIgnoreCase) ? "liblua51.so" : null;

		foreach (var asm in new[] { "SDL2-CS", "OpenAL-CS.Core", "OpenRA.Platforms.Default", "Eluant", "OpenRA.Game" }
			.Select(TryLoad).OfType<Assembly>())
		{
			try
			{
				NativeLibrary.SetDllImportResolver(asm, (name, _, _) =>
					Map(name) is { } so && NativeLibrary.TryLoad(so, out var h) ? h : IntPtr.Zero);
			}
			catch (InvalidOperationException) { } // resolver already set
		}
	}

	static Assembly? TryLoad(string name)
	{
		try { return Assembly.Load(new AssemblyName(name)); } catch { return null; }
	}
}
