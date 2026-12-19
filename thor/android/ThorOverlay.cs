using Android.App;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Views;
using Android.Widget;
using OpenRA.Mods.OpenKrush.Thor;
using ThorKKND2.Deck;

namespace ThorKKND2;

/// Overlay Android TIPIS di pojok kiri atas: hanya tombol Keluar (saat
/// pertandingan) dan teks FPS/debug sentuh. Pengaturan utama ada di
/// Settings di dalam game (tab HP/Android) dan input sentuh ditangani
/// engine asli (Sdl2Input), jadi overlay ini tidak boleh menutupi layar
/// atau memakan sentuhan: root-nya hanya sebesar bar pojok itu sendiri.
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

		GradientDrawable Round(int fill, int line, int radius)
		{
			var d = new GradientDrawable();
			d.SetColor(fill);
			d.SetCornerRadius(radius);
			d.SetStroke(1, new Color(line));
			return d;
		}

		var exitBtn = new TextView(activity)
		{
			Text = "Keluar",
			Gravity = GravityFlags.Center,
			TextSize = 15,
			Clickable = true,
			Visibility = ViewStates.Gone, // hanya tampil saat pertandingan berjalan
		};
		exitBtn.SetTypeface(Ui.InterBold, TypefaceStyle.Normal);
		exitBtn.SetTextColor(new Color(Ui.Red));
		exitBtn.Background = Round(Ui.Alpha(Ui.Panel, 0.72f), Ui.Alpha(Ui.Line2, 0.9f), Dp(12));

		var fps = new TextView(activity) { TextSize = 13, Visibility = ViewStates.Gone };
		fps.SetTextColor(new Color(Ui.Green));
		fps.SetTypeface(Ui.MonoBold, TypefaceStyle.Normal);
		fps.SetPadding(Dp(8), Dp(3), Dp(8), Dp(3));
		fps.Background = Round(Ui.Alpha(Ui.Panel, 0.72f), Ui.Alpha(Ui.Line2, 0.9f), Dp(8));

		// Bar pojok saja (wrap content), BUKAN lapisan full-screen.
		var bar = new LinearLayout(activity) { Orientation = Orientation.Horizontal, Clickable = false, Focusable = false };
		bar.SetPadding(Dp(10), Dp(10), 0, 0);
		bar.AddView(exitBtn, new LinearLayout.LayoutParams(Dp(84), Dp(46)));
		bar.AddView(fps, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent)
		{
			LeftMargin = Dp(8),
			Gravity = GravityFlags.CenterVertical,
		});
		activity.AddContentView(bar, new ViewGroup.LayoutParams(
			ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent));

		// Ringkasan crash/aksi terakhir sesi sebelumnya (bukti buat video).
		if (ThorCrashLog.LastSummary != null)
		{
			var crash = new TextView(activity) { Text = "Terakhir: " + ThorCrashLog.LastSummary, TextSize = 11 };
			crash.SetTextColor(new Color(Ui.Red));
			crash.SetPadding(Dp(8), Dp(3), Dp(8), Dp(3));
			crash.Background = Round(Ui.Alpha(Ui.Panel, 0.72f), Ui.Alpha(Ui.Line2, 0.9f), Dp(8));
			var crashParams = new FrameLayout.LayoutParams(
				ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent)
			{ LeftMargin = Dp(10), TopMargin = Dp(64) };
			activity.AddContentView(crash, crashParams);
		}

		// Konfirmasi keluar: panel kecil di tengah, hanya ada saat ditampilkan
		// (ditambah/dihapus dari hierarchy, tidak pernah menutupi layar diam-diam).
		FrameLayout? confirmHost = null;
		void HideConfirm()
		{
			if (confirmHost == null)
				return;
			((ViewGroup)confirmHost.Parent!).RemoveView(confirmHost);
			confirmHost = null;
		}

		exitBtn.Click += (_, _) =>
		{
			if (confirmHost != null)
				return;

			confirmHost = new FrameLayout(activity) { Clickable = true };
			confirmHost.SetBackgroundColor(new Color(Ui.Alpha(Ui.Bg, 0.55f)));
			confirmHost.Click += (_, _) => HideConfirm();

			var panel = new LinearLayout(activity) { Orientation = Orientation.Vertical, Clickable = true };
			panel.Background = Round(Ui.Alpha(Ui.Panel, 0.97f), Ui.Line2, Dp(16));
			panel.SetPadding(Dp(22), Dp(18), Dp(22), Dp(18));

			var title = new TextView(activity) { Text = "Keluar ke lobby?", TextSize = 19 };
			title.SetTextColor(new Color(Ui.Text));
			title.SetTypeface(Ui.InterBold, TypefaceStyle.Normal);
			panel.AddView(title);

			var desc = new TextView(activity)
			{
				Text = "Pertandingan yang sedang berjalan akan ditinggalkan dan kamu kembali ke menu utama.",
				TextSize = 15,
			};
			desc.SetTextColor(new Color(Ui.Text2));
			desc.SetTypeface(Ui.Inter, TypefaceStyle.Normal);
			panel.AddView(desc, new LinearLayout.LayoutParams(
				ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent) { TopMargin = Dp(12) });

			var row = new LinearLayout(activity) { Orientation = Orientation.Horizontal };
			TextView Choice(string text, int bg, int fg)
			{
				var b = new TextView(activity) { Text = text, TextSize = 15, Gravity = GravityFlags.Center, Clickable = true };
				b.SetTextColor(new Color(fg));
				b.SetTypeface(Ui.InterBold, TypefaceStyle.Normal);
				b.Background = Round(bg, bg, Dp(10));
				b.SetPadding(0, Dp(12), 0, Dp(12));
				return b;
			}

			var cancel = Choice("Batal", Ui.Panel2, Ui.Text);
			cancel.Click += (_, _) => HideConfirm();
			row.AddView(cancel, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));

			var exit = Choice("Ya, keluar", Ui.Red, Ui.Text);
			exit.Click += (_, _) =>
			{
				HideConfirm();
				ThorDeckBridge.LeaveGame();
			};
			row.AddView(exit, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f) { LeftMargin = Dp(10) });
			panel.AddView(row, new LinearLayout.LayoutParams(
				ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent) { TopMargin = Dp(20) });

			var width = Math.Min(Dp(560), (int)(activity.Resources.DisplayMetrics.WidthPixels * 0.92f));
			confirmHost.AddView(panel, new FrameLayout.LayoutParams(width, ViewGroup.LayoutParams.WrapContent, GravityFlags.Center));
			activity.AddContentView(confirmHost, new ViewGroup.LayoutParams(
				ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
		};

		// FPS + debug sentuh: perbarui teks 2x per detik
		var handler = new Handler(Looper.MainLooper!);
		var lastCount = FrameCount;
		var lastTime = SystemClock.ElapsedRealtime();
		void TickFps()
		{
			var now = SystemClock.ElapsedRealtime();
			var frames = FrameCount;
			exitBtn.Visibility = ThorDeckBridge.Renderer != null ? ViewStates.Visible : ViewStates.Gone;
			var show = ThorSettings.ShowFps || ThorSettings.ShowTouchDebug;
			fps.Visibility = show ? ViewStates.Visible : ViewStates.Gone;
			if (show && now > lastTime)
			{
				var text = ThorSettings.ShowFps
					? $"{(frames - lastCount) * 1000 / Math.Max(1, now - lastTime)} FPS"
					: "";
				if (ThorSettings.ShowTouchDebug && OpenRA.Game.ThorTouchDebugText.Length > 0)
					text = text.Length > 0 ? text + "  " + OpenRA.Game.ThorTouchDebugText : OpenRA.Game.ThorTouchDebugText;
				fps.Text = text;
			}

			lastCount = frames;
			lastTime = now;
			if (attachedTo == activity && !activity.IsDestroyed)
				handler.PostDelayed(TickFps, 500);
		}

		handler.PostDelayed(TickFps, 500);
	}
}
