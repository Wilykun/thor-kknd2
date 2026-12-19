using Android.App;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Views;
using Android.Widget;
using OpenRA.Mods.OpenKrush.Thor;
using ThorKKND2.Deck;

namespace ThorKKND2;

/// Overlay Android di atas layar game: tombol pengaturan + bantuan di pojok kiri atas
/// dan teks FPS kecil (mode debug, bisa on/off). Panel pengaturan/bantuan berbahasa
/// Indonesia; FPS, mode seret, dan sensitivitas berlaku realtime.
public static class ThorOverlay
{
	/// Dihitung dari thread game (ThorInput.Frame), dibaca overlay untuk FPS.
	public static volatile int FrameCount;

	static Activity? attachedTo;

	public static void Attach(Activity activity)
	{
		if (attachedTo == activity)
			return;

		attachedTo = activity;
		Ui.Init(activity);
		ThorSettings.Load(activity);

		var density = activity.Resources!.DisplayMetrics!.Density;
		int Dp(float v) => (int)(v * density);

		var root = new FrameLayout(activity) { Clickable = false, Focusable = false }; // sentuh di luar tombol harus tembus ke game

		TextView CornerButton(string text)
		{
			var b = new TextView(activity)
			{
				Text = text,
				Gravity = GravityFlags.Center,
				TextSize = 20,
			};
			b.SetTextColor(new Color(Ui.Text));
			b.Background = Round(Ui.Alpha(Ui.Panel, 0.72f), Ui.Alpha(Ui.Line2, 0.9f), Dp(12));
			b.Clickable = true;
			return b;
		}

		var settingsBtn = CornerButton("⚙");
		var helpBtn = CornerButton("?");
		var exitBtn = CornerButton("Keluar");
		exitBtn.TextSize = 15;
		exitBtn.SetTypeface(Ui.InterBold, TypefaceStyle.Normal);
		exitBtn.SetTextColor(new Color(Ui.Red));
		exitBtn.Visibility = ViewStates.Gone; // hanya tampil saat pertandingan berjalan
		var fps = new TextView(activity) { TextSize = 13, Visibility = ThorSettings.ShowFps ? ViewStates.Visible : ViewStates.Gone };
		fps.SetTextColor(new Color(Ui.Green));
		fps.SetTypeface(Ui.MonoBold, TypefaceStyle.Normal);
		fps.SetPadding(Dp(8), Dp(3), Dp(8), Dp(3));
		fps.Background = Round(Ui.Alpha(Ui.Panel, 0.72f), Ui.Alpha(Ui.Line2, 0.9f), Dp(8));

		var bar = new LinearLayout(activity) { Orientation = Orientation.Horizontal };
		bar.SetPadding(Dp(10), Dp(10), 0, 0);
		bar.AddView(settingsBtn, new LinearLayout.LayoutParams(Dp(46), Dp(46)));
		bar.AddView(helpBtn, new LinearLayout.LayoutParams(Dp(46), Dp(46)) { LeftMargin = Dp(8) });
		bar.AddView(exitBtn, new LinearLayout.LayoutParams(Dp(84), Dp(46)) { LeftMargin = Dp(8) });
		bar.AddView(fps, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent)
		{
			LeftMargin = Dp(8),
			Gravity = GravityFlags.CenterVertical,
		});
		root.AddView(bar, new FrameLayout.LayoutParams(
			ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent, GravityFlags.Top | GravityFlags.Left));

		// panel tengah (pengaturan / bantuan), disembunyikan sampai tombolnya ditekan
		var panelHost = new FrameLayout(activity) { Visibility = ViewStates.Gone, Clickable = true };
		panelHost.SetBackgroundColor(new Color(Ui.Alpha(Ui.Bg, 0.55f)));
		root.AddView(panelHost, new FrameLayout.LayoutParams(
			ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));

		void ShowPanel(View panel)
		{
			panelHost.RemoveAllViews();
			var width = Math.Min(Dp(560), (int)(activity.Resources.DisplayMetrics.WidthPixels * 0.92f));
			panelHost.AddView(panel, new FrameLayout.LayoutParams(width, ViewGroup.LayoutParams.WrapContent, GravityFlags.Center));
			panelHost.Visibility = ViewStates.Visible;
		}

		void HidePanel() => panelHost.Visibility = ViewStates.Gone;
		panelHost.Click += (_, _) => HidePanel();

		settingsBtn.Click += (_, _) => ShowPanel(SettingsPanel(activity, Dp, HidePanel, () =>
			fps.Visibility = ThorSettings.ShowFps ? ViewStates.Visible : ViewStates.Gone));
		helpBtn.Click += (_, _) => ShowPanel(HelpPanel(activity, Dp, HidePanel));
		exitBtn.Click += (_, _) => ShowPanel(ExitPanel(activity, Dp, HidePanel));

		activity.AddContentView(root, new ViewGroup.LayoutParams(
			ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));

		// FPS: hitung frame game per detik, perbarui teks 2x per detik
		var handler = new Handler(Looper.MainLooper!);
		var lastCount = FrameCount;
		var lastTime = SystemClock.ElapsedRealtime();
		void TickFps()
		{
			var now = SystemClock.ElapsedRealtime();
			var frames = FrameCount;
			exitBtn.Visibility = ThorDeckBridge.Renderer != null ? ViewStates.Visible : ViewStates.Gone;
			if (ThorSettings.ShowFps && now > lastTime)
				fps.Text = $"{(frames - lastCount) * 1000 / Math.Max(1, now - lastTime)} FPS";
			lastCount = frames;
			lastTime = now;
			if (attachedTo == activity && !activity.IsDestroyed)
				handler.PostDelayed(TickFps, 500);
		}

		handler.PostDelayed(TickFps, 500);
	}

	static GradientDrawable Round(int fill, int line, int radius)
	{
		var d = new GradientDrawable();
		d.SetColor(fill);
		d.SetCornerRadius(radius);
		d.SetStroke(1, new Color(line));
		return d;
	}

	static LinearLayout Panel(Activity a, Func<float, int> dp, string title)
	{
		var panel = new LinearLayout(a) { Orientation = Orientation.Vertical, Clickable = true };
		panel.SetBackgroundColor(new Color(Ui.Panel));
		panel.Background = Round(Ui.Alpha(Ui.Panel, 0.97f), Ui.Line2, dp(16));
		panel.SetPadding(dp(22), dp(18), dp(22), dp(18));

		var t = new TextView(a) { Text = title, TextSize = 19 };
		t.SetTextColor(new Color(Ui.Text));
		t.SetTypeface(Ui.InterBold, TypefaceStyle.Normal);
		panel.AddView(t);
		return panel;
	}

	static TextView Label(Activity a, string text, float size = 15, int color = Ui.Text2)
	{
		var v = new TextView(a) { Text = text, TextSize = size };
		v.SetTextColor(new Color(color));
		v.SetTypeface(Ui.Inter, TypefaceStyle.Normal);
		v.SetLineSpacing(0, 1.3f);
		return v;
	}

	static void AddRow(LinearLayout panel, View view, Func<float, int> dp, int topMargin = 14) =>
		panel.AddView(view, new LinearLayout.LayoutParams(
			ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent) { TopMargin = dp(topMargin) });

	/// Baris pilihan eksklusif (tombol-tombol kecil); yang aktif berwarna aksen.
	static LinearLayout Choices(Activity a, Func<float, int> dp, (string Value, string Text)[] options,
		Func<string> get, Action<string> set)
	{
		var row = new LinearLayout(a) { Orientation = Orientation.Horizontal };
		var buttons = new List<(string Value, TextView View)>();

		void Refresh()
		{
			foreach (var (value, view) in buttons)
			{
				var active = value == get();
				view.SetTextColor(new Color(active ? Ui.Bg : Ui.Text));
				view.Background = Round(active ? Ui.Accent : Ui.Panel2, Ui.Line2, dp(10));
			}
		}

		foreach (var (value, text) in options)
		{
			var b = new TextView(a) { Text = text, TextSize = 14, Gravity = GravityFlags.Center, Clickable = true };
			b.SetTypeface(Ui.InterSemi, TypefaceStyle.Normal);
			b.SetPadding(dp(6), dp(10), dp(6), dp(10));
			b.Click += (_, _) => { set(value); ThorSettings.Save(); Refresh(); };
			buttons.Add((value, b));
			row.AddView(b, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f)
			{
				LeftMargin = buttons.Count > 1 ? dp(8) : 0,
			});
		}

		Refresh();
		return row;
	}

	static View SettingsPanel(Activity a, Func<float, int> dp, Action close, Action fpsChanged)
	{
		var panel = Panel(a, dp, "Pengaturan");

		AddRow(panel, Label(a, "Mode tampilan"), dp, 16);
		AddRow(panel, Choices(a, dp,
			new[] { ("auto", "Otomatis"), ("hp", "HP"), ("console", "Console") },
			() => ThorSettings.DisplayMode,
			v => ThorSettings.DisplayMode = v), dp, 6);
		AddRow(panel, Label(a, "HP = satu layar, menu bangun di sidebar kanan. Console = dual-screen, menu di layar bawah. " +
			"Perubahan mode tampilan berlaku setelah game dibuka ulang.", 13, Ui.Text3), dp, 6);

		AddRow(panel, Label(a, "Seret 1 jari"), dp, 18);
		AddRow(panel, Choices(a, dp,
			new[] { ("pan", "Geser kamera"), ("select", "Kotak seleksi") },
			() => ThorSettings.DragMode,
			v => ThorSettings.DragMode = v), dp, 6);
		AddRow(panel, Label(a, "Tahan lama lalu seret selalu membuat kotak seleksi.", 13, Ui.Text3), dp, 6);

		var sensLabel = Label(a, $"Sensitivitas geser kamera: {ThorSettings.PanSensitivity:0.0}x");
		AddRow(panel, sensLabel, dp, 18);
		var sens = new SeekBar(a) { Max = 200, Progress = (int)((ThorSettings.PanSensitivity - 0.5f) * 100) };
		sens.ProgressChanged += (_, e) =>
		{
			if (!e.FromUser)
				return;
			ThorSettings.PanSensitivity = 0.5f + e.Progress / 100f;
			sensLabel.Text = $"Sensitivitas geser kamera: {ThorSettings.PanSensitivity:0.0}x";
			ThorSettings.Save();
		};
		AddRow(panel, sens, dp, 4);

		AddRow(panel, Label(a, "Ukuran UI (semua halaman)"), dp, 18);
		AddRow(panel, Choices(a, dp,
			new[] { ("auto", "Otomatis"), ("small", "Kecil"), ("medium", "Sedang"), ("large", "Besar") },
			() => ThorSettings.UiSize,
			v => ThorSettings.UiSize = v), dp, 6);
		AddRow(panel, Label(a, "Otomatis menyesuaikan ukuran layar dan kerapatan HP. Dari sini berlaku setelah game dibuka ulang; dari Settings di dalam game langsung terasa.", 13, Ui.Text3), dp, 6);

		AddRow(panel, Label(a, "Performa"), dp, 18);
		AddRow(panel, Choices(a, dp,
			new[] { ("auto", "Otomatis"), ("60", "60 FPS"), ("hemat", "Hemat") },
			() => ThorSettings.PerfMode,
			v => ThorSettings.PerfMode = v), dp, 6);
		AddRow(panel, Label(a, "60 FPS = target 60, render lebih ringan. Hemat = maks 30 FPS. Resolusi render berlaku setelah game dibuka ulang. Pengaturan yang sama juga ada di Settings di dalam game (tab HP/Android).", 13, Ui.Text3), dp, 6);

		AddRow(panel, Label(a, "Debug"), dp, 18);
		AddRow(panel, Choices(a, dp,
			new[] { ("off", "FPS mati"), ("on", "FPS nyala") },
			() => ThorSettings.ShowFps ? "on" : "off",
			v => { ThorSettings.ShowFps = v == "on"; fpsChanged(); }), dp, 6);

		var done = new TextView(a) { Text = "Selesai", TextSize = 15, Gravity = GravityFlags.Center, Clickable = true };
		done.SetTextColor(new Color(Ui.Bg));
		done.SetTypeface(Ui.InterBold, TypefaceStyle.Normal);
		done.Background = Round(Ui.Accent, Ui.Accent, dp(10));
		done.SetPadding(0, dp(12), 0, dp(12));
		done.Click += (_, _) => close();
		AddRow(panel, done, dp, 20);

		var scroll = new ScrollView(a);
		scroll.AddView(panel);
		return scroll;
	}

	static View ExitPanel(Activity a, Func<float, int> dp, Action close)
	{
		var panel = Panel(a, dp, "Keluar ke lobby?");
		AddRow(panel, Label(a, "Pertandingan yang sedang berjalan akan ditinggalkan dan kamu kembali ke menu utama."), dp, 12);

		var row = new LinearLayout(a) { Orientation = Orientation.Horizontal };

		var cancel = new TextView(a) { Text = "Batal", TextSize = 15, Gravity = GravityFlags.Center, Clickable = true };
		cancel.SetTextColor(new Color(Ui.Text));
		cancel.SetTypeface(Ui.InterSemi, TypefaceStyle.Normal);
		cancel.Background = Round(Ui.Panel2, Ui.Line2, dp(10));
		cancel.SetPadding(0, dp(12), 0, dp(12));
		cancel.Click += (_, _) => close();
		row.AddView(cancel, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));

		var exit = new TextView(a) { Text = "Ya, keluar", TextSize = 15, Gravity = GravityFlags.Center, Clickable = true };
		exit.SetTextColor(new Color(Ui.Text));
		exit.SetTypeface(Ui.InterBold, TypefaceStyle.Normal);
		exit.Background = Round(Ui.Red, Ui.Red, dp(10));
		exit.SetPadding(0, dp(12), 0, dp(12));
		exit.Click += (_, _) =>
		{
			close();
			ThorDeckBridge.LeaveGame();
		};
		row.AddView(exit, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f) { LeftMargin = dp(10) });

		AddRow(panel, row, dp, 20);
		return panel;
	}

	static View HelpPanel(Activity a, Func<float, int> dp, Action close)
	{
		var panel = Panel(a, dp, "Bantuan kontrol sentuh");
		var lines = new[]
		{
			"• Seret 1 jari — geser kamera ke kanan, kiri, atas, bawah.",
			"• Ketuk 1 jari — pilih unit/bangunan atau beri perintah (jalan/serang).",
			"• Tahan lama lalu seret — kotak seleksi banyak unit.",
			"• Cubit 2 jari — zoom masuk/keluar sambil geser kamera.",
			"• Ketuk 2 jari — klik kanan (batalkan pilihan/perintah).",
			"• Mode AI vs AI: kamu penonton, seluruh map terlihat; seret untuk mengikuti pertempuran.",
			"• Tombol ⚙ di pojok kiri atas membuka pengaturan: mode tampilan HP/Console, mode seret, sensitivitas, dan FPS debug on/off.",
			"• Tombol Keluar di pojok kiri atas (muncul saat pertandingan berjalan) kembali ke lobby/menu utama, dengan konfirmasi dulu.",
		};
		foreach (var line in lines)
			AddRow(panel, Label(a, line), dp, 10);

		var done = new TextView(a) { Text = "Tutup", TextSize = 15, Gravity = GravityFlags.Center, Clickable = true };
		done.SetTextColor(new Color(Ui.Bg));
		done.SetTypeface(Ui.InterBold, TypefaceStyle.Normal);
		done.Background = Round(Ui.Accent, Ui.Accent, dp(10));
		done.SetPadding(0, dp(12), 0, dp(12));
		done.Click += (_, _) => close();
		AddRow(panel, done, dp, 20);

		var scroll = new ScrollView(a);
		scroll.AddView(panel);
		return scroll;
	}
}
