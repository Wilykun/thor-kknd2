using Android.Content;
using OpenRA.Mods.OpenKrush.Thor;

namespace ThorKKND2;

/// Pengaturan khusus APK, disimpan di SharedPreferences. Nilai hidupnya ada
/// di ThorGameSettings (satu sumber untuk Settings game + overlay Android);
/// kelas ini hanya memuat/menyimpan dan meneruskan perubahan.
public static class ThorSettings
{
	public static string DisplayMode
	{
		get => ThorGameSettings.DisplayMode;
		set => ThorGameSettings.DisplayMode = value;
	}

	public static string DragMode
	{
		get => ThorGameSettings.DragMode;
		set => ThorGameSettings.DragMode = value;
	}

	public static float PanSensitivity
	{
		get => ThorGameSettings.PanSensitivity;
		set => ThorGameSettings.PanSensitivity = value;
	}

	public static bool ShowFps
	{
		get => ThorGameSettings.ShowFps;
		set => ThorGameSettings.ShowFps = value;
	}

	public static bool ShowTouchDebug
	{
		get => ThorGameSettings.ShowTouchDebug;
		set => ThorGameSettings.ShowTouchDebug = value;
	}

	public static string UiSize
	{
		get => ThorGameSettings.UiSize;
		set => ThorGameSettings.UiSize = value;
	}

	public static string PerfMode
	{
		get => ThorGameSettings.PerfMode;
		set => ThorGameSettings.PerfMode = value;
	}

	static ISharedPreferences? prefs;

	public static void Load(Context ctx)
	{
		prefs = ctx.GetSharedPreferences("thor-settings", FileCreationMode.Private);
		ThorGameSettings.DisplayMode = prefs!.GetString("displayMode", "auto") ?? "auto";
		ThorGameSettings.DragMode = prefs.GetString("dragMode", "pan") ?? "pan";
		ThorGameSettings.PanSensitivity = Math.Clamp(prefs.GetFloat("panSensitivity", 1f), 0.5f, 2.5f);
		ThorGameSettings.ShowFps = prefs.GetBoolean("showFps", false);
		ThorGameSettings.UiSize = prefs.GetString("uiSize", "auto") ?? "auto";
		ThorGameSettings.PerfMode = prefs.GetString("perfMode", "auto") ?? "auto";
		ThorGameSettings.FastMode = prefs.GetString("fastMode", "100") ?? "100";
		// Thor v0.3.4: default kesulitan bot Computer Sulit (ekstra aktif).
		ThorGameSettings.AiDifficulty = prefs.GetString("aiDifficulty", "computer-hard") ?? "computer-hard";
		if (!prefs.GetBoolean("aiDifficultyV34", false))
		{
			if (ThorGameSettings.AiDifficulty == "computer")
				ThorGameSettings.AiDifficulty = "computer-hard";
			prefs.Edit()!.PutBoolean("aiDifficultyV34", true)!.Apply();
		}

		ThorGameSettings.UnlimitedMoney = prefs.GetString("unlimitedMoney", "off") ?? "off";
		ThorGameSettings.ShowTouchDebug = prefs.GetBoolean("showTouchDebug", false);

		// Thor v0.3.2: seret 1 jari selalu Geser kamera. Migrasi paksa
		// tiap load (migrasi sekali v0.2.6 tidak cukup: mode Kotak seleksi
		// bisa tersimpan lagi dan pan jadi wajib 2 jari di HP Wily).
		// Kotak seleksi tetap bisa lewat tahan lama.
		ThorGameSettings.DragMode = "pan";

		// Perubahan dari Settings di dalam game ikut tersimpan.
		ThorGameSettings.Changed = Save;
	}

	public static void Save()
	{
		prefs?.Edit()!
			.PutString("displayMode", ThorGameSettings.DisplayMode)!
			.PutString("dragMode", ThorGameSettings.DragMode)!
			.PutFloat("panSensitivity", ThorGameSettings.PanSensitivity)!
			.PutBoolean("showFps", ThorGameSettings.ShowFps)!
			.PutString("uiSize", ThorGameSettings.UiSize)!
			.PutString("perfMode", ThorGameSettings.PerfMode)!
			.PutString("fastMode", ThorGameSettings.FastMode)!
			.PutString("aiDifficulty", ThorGameSettings.AiDifficulty)!
			.PutString("unlimitedMoney", ThorGameSettings.UnlimitedMoney)!
			.PutBoolean("showTouchDebug", ThorGameSettings.ShowTouchDebug)!
			.Apply();
	}
}
