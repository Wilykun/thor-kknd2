#region Copyright & License Information

/*
 * Copyright 2007-2026 The OpenKrush Developers (see AUTHORS)
 * This file is part of OpenRA, which is free software. It is made
 * available to you under the terms of the GNU General Public License
 * as published by the Free Software Foundation, either version 3 of
 * the License, or (at your option) any later version. For more
 * information, see COPYING.
 */

#endregion

namespace OpenRA.Mods.OpenKrush.Thor;

/// <summary>
/// Satu-satunya sumber pengaturan khusus APK (mode tampilan, seret sentuh,
/// ukuran UI, FPS debug, performa). Halaman Settings di dalam game dan
/// overlay Android membaca/menulis nilai yang sama di sini; host Android
/// menyimpan perubahan ke SharedPreferences lewat <see cref="Changed"/>.
/// Field volatile karena diakses dari thread game dan thread UI Android.
/// </summary>
public static class ThorGameSettings
{
	/// Mode tampilan: "auto" (deteksi layar kedua), "hp" (satu layar),
	/// "console" (dual-screen). Berlaku saat game dimulai.
	public static volatile string DisplayMode = "auto";

	/// Mode seret 1 jari: "pan" (geser kamera, default) atau "select"
	/// (kotak seleksi). Berlaku realtime.
	public static string DragMode
	{
		get => Game.ThorDragMode;
		set => Game.ThorDragMode = value;
	}

	/// Sensitivitas geser kamera sentuh (0,5-2,5). Berlaku realtime.
	public static float PanSensitivity
	{
		get => Game.ThorPanSensitivity;
		set => Game.ThorPanSensitivity = value;
	}

	/// Indikator debug sentuh (koordinat ketukan terakhir). Default mati.
	public static bool ShowTouchDebug
	{
		get => Game.ThorShowTouchDebug;
		set => Game.ThorShowTouchDebug = value;
	}

	/// FPS kecil di pojok layar (debug). Default mati, berlaku realtime.
	public static volatile bool ShowFps;

	/// Ukuran UI: "auto", "small", "medium", "large". Berlaku realtime
	/// dari Settings game; dari overlay berlaku saat game dibuka ulang.
	public static volatile string UiSize = "auto";

	/// Mode performa: "auto", "60" (target 60 FPS), "hemat".
	/// Batas FPS berlaku realtime, resolusi render saat game dimulai.
	public static volatile string PerfMode = "auto";

	/// Mode Cepat pertandingan: "100" Normal, "50" Cepat (2x), "25"
	/// Sangat Cepat (4x), "10" Super Cepat (10x) bangun/latih/upgrade,
	/// semua pemain termasuk AI.
	/// Diterapkan ke lobby sebagai opsi ThorFastMode saat lobby dibuka.
	public static string FastMode { get => Game.ThorFastMode; set => Game.ThorFastMode = value; }

	/// Kesulitan AI untuk bot yang diisi otomatis: "computer-easy",
	/// "computer", "computer-hard". Juga bisa diganti per slot di lobby.
	public static string AiDifficulty { get => Game.ThorAiDifficulty; set => Game.ThorAiDifficulty = value; }

	/// Uang Tak Terbatas: "off"/"on", semua pemain termasuk AI.
	public static string UnlimitedMoney { get => Game.ThorUnlimitedMoney; set => Game.ThorUnlimitedMoney = value; }

	/// Sembunyikan kursor panah PC (HP satu layar, tanpa mouse/gamepad).
	public static volatile bool HideTouchCursor;

	/// Deck layar bawah sedang tampil (mode Console): snapshot deck hanya
	/// dihitung bila ini true, supaya HP satu layar tidak terbebani.
	public static volatile bool DeckActive;

	/// Dipanggil setiap ada perubahan dari Settings game/overlay.
	/// Host Android memasang handler untuk menyimpan ke SharedPreferences.
	public static Action? Changed;

	public static void NotifyChanged() => Changed?.Invoke();

	/// Tinggi logis target per ukuran UI. Panel bawaan game 900x600, jadi
	/// tinggi efektif tidak boleh di bawah 600 (Besar = 600 persis).
	/// Di layar 2340x1080: Kecil 1,50x, Otomatis ~1,64x, Sedang 1,69x,
	/// Besar 1,80x — bedanya terasa, bukan cuma beberapa persen.
	public static float UiScaleFor(int screenW, int screenH, bool consoleMode, float density)
	{
		// Thor v0.3.4: UI default/otomatis lebih besar pas landscape HP
		// (2340x1080: skala 1,8). 600 adalah batas aman: panel lobby/
		// Settings tingginya 600 logis, lebih kecil dari itu kepotong.
		var targetHeight = UiSize switch
		{
			"small" => 680f,
			"medium" => 620f,
			"large" => 600f,
			_ => consoleMode ? 720f : 600f,
		};
		// Batas bawah < 1 wajib: di mode Performa resolusi render di bawah
		// layar asli (mis. 1170x540), UIScale 0,9 membuat tinggi efektif
		// tetap 600. Clamp lama minimum 1,0 memotong panel 600px.
		var scale = Math.Clamp(screenH / targetHeight, 0.5f, 1.8f);
		return Math.Min(scale, screenW / 900f);
	}

	/// Skala resolusi render per mode performa (dikalikan ukuran layar asli).
	/// Render di bawah resolusi asli lalu di-upscale SDL: beban GPU turun
	/// banyak di HP, gambar sedikit lebih lembut.
	// Render resolusi asli untuk Otomatis/60 FPS: koordinat sentuh = piksel
	// fisik, klik pasti kena. Render di bawah resolusi asli (v0.2.4/0.2.5)
	// membuat pemetaan sentuh rapuh dan menu tidak bisa diklik di HP Wily.
	// Hanya Hemat yang render lebih ringan (0,67x).
	public static float RenderScale => PerfMode == "hemat" ? 0.67f : 1f;

	/// Terapkan batas FPS + vsync mode performa ke pengaturan engine.
	/// Tanpa ini render terikat tick logika 40ms (maks ~25 FPS).
	public static void ApplyPerfToEngine()
	{
		var g = Game.Settings.Graphics;
		g.CapFramerate = true;
		g.MaxFramerate = PerfMode == "hemat" ? 30 : 60;
		g.CapFramerateToGameFps = false;
		// VSync mati di mode 60: swap interval 1 mengunci frame ke kelipatan
		// vsync (21-22 FPS di menu). Diterapkan ke SDL oleh ThorInput.Frame.
		g.VSync = PerfMode != "60";
	}
}
