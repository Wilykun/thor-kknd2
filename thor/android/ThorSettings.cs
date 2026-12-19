using Android.Content;

namespace ThorKKND2;

/// Pengaturan khusus APK (di luar pengaturan bawaan OpenRA), disimpan di SharedPreferences.
/// Dibaca dari thread game (ThorInput/GameMain) dan ditulis dari overlay Android,
/// jadi semua field volatile. Nilai default aman untuk HP satu layar.
public static class ThorSettings
{
	/// Mode tampilan: "auto" (deteksi layar kedua), "hp" (satu layar, sidebar bawaan),
	/// "console" (dual-screen, deck di layar bawah). Berlaku saat game dimulai.
	public static volatile string DisplayMode = "auto";

	/// Mode seret 1 jari di dalam game: "pan" (geser kamera, default) atau
	/// "select" (kotak seleksi seperti versi lama). Berlaku realtime.
	public static volatile string DragMode = "pan";

	/// Sensitivitas geser kamera sentuh (0,5–2,5). Berlaku realtime.
	public static volatile float PanSensitivity = 1f;

	/// Tampilkan FPS kecil di pojok layar (mode debug). Default mati, berlaku realtime.
	public static volatile bool ShowFps;

	/// Ukuran UI semua halaman: "auto" (deteksi layar+density), "small", "medium", "large".
	/// Berlaku saat game dimulai (UIScale engine).
	public static volatile string UiSize = "auto";

	static ISharedPreferences? prefs;

	public static void Load(Context ctx)
	{
		prefs = ctx.GetSharedPreferences("thor-settings", FileCreationMode.Private);
		DisplayMode = prefs!.GetString("displayMode", "auto") ?? "auto";
		DragMode = prefs.GetString("dragMode", "pan") ?? "pan";
		PanSensitivity = Math.Clamp(prefs.GetFloat("panSensitivity", 1f), 0.5f, 2.5f);
		ShowFps = prefs.GetBoolean("showFps", false);
		UiSize = prefs.GetString("uiSize", "auto") ?? "auto";
	}

	public static void Save()
	{
		prefs?.Edit()!
			.PutString("displayMode", DisplayMode)!
			.PutString("dragMode", DragMode)!
			.PutFloat("panSensitivity", PanSensitivity)!
			.PutBoolean("showFps", ShowFps)!
			.PutString("uiSize", UiSize)!
			.Apply();
	}
}
