using OpenRA.Mods.OpenKrush.Thor;
using SDL2;
using ThorKKND2.Deck;

namespace ThorKKND2;

/// Controller support (OpenRA itself has none): runs every rendered frame on the game thread (Game.FrameHook)
/// and feeds normal SDL mouse/keyboard events, so everything goes through the engine's regular input path.
/// Left stick = cursor, right stick = scroll, A = left click (or build the focused deck card), B = right click,
/// X = stop, Y = attack-move, L3 = deploy, L1/R1 = deck focus, L2/R2 = deck tab, D-pad = groups 1-4, Select = Esc, Start = Enter.
public static class ThorInput
{
	public const SDL.SDL_Keycode KeyEscape = SDL.SDL_Keycode.SDLK_ESCAPE;

	/// Deck toggles, applied as held modifiers: Shift = queue (waypoints), Alt = force move.
	public static volatile bool ForceMove;

	static IntPtr pad, window;
	static bool init;
	static float cx = 960, cy = 540;
	static long lastTicks, lastScan;
	static readonly Dictionary<SDL.SDL_GameControllerButton, bool> held = new();
	static bool l2, r2;
	static readonly System.Collections.Concurrent.ConcurrentQueue<SDL.SDL_Keycode> keyQueue = new();
	static readonly bool[] arrows = new bool[4];

	public static void PressKey(SDL.SDL_Keycode key) => keyQueue.Enqueue(key);

	public static void Install() => OpenRA.Game.FrameHook = Frame;

	static string? appliedPerf;

	static void Frame()
	{
		ThorOverlay.FrameCount++;
		ThorDeckBridge.Pump();

		// VSync: setting engine tidak pernah diterapkan ke SDL oleh engine,
		// jadi swap interval bawaan Android (1) mengunci frame ke kelipatan
		// vsync dan FPS mentok ~21-22 di menu. Mode 60 FPS mematikan VSync
		// (cap 60 dari engine tetap menjaga batasnya), mode lain menyalakannya.
		if (appliedPerf != ThorGameSettings.PerfMode && OpenRA.Game.Renderer != null)
		{
			appliedPerf = ThorGameSettings.PerfMode;
			OpenRA.Game.Renderer.SetVSyncEnabled(appliedPerf != "60");
			Android.Util.Log.Info(GameMain.Tag, $"perf={appliedPerf} vsync={appliedPerf != "60"}");
		}

		// HP satu layar: jangan gambar kursor panah PC. Gamepad tetap dapat kursor.
		OpenRA.Game.HideCursor = ThorGameSettings.HideTouchCursor && pad == IntPtr.Zero;

		// OpenRA renders on its own thread, so the GL context is not current here: find the (only) SDL window instead
		if (window == IntPtr.Zero)
			for (uint id = 1; id < 8 && window == IntPtr.Zero; id++)
				window = SDL.SDL_GetWindowFromID(id);
		if (window == IntPtr.Zero)
			return;

		var mods = SDL.SDL_Keymod.KMOD_NONE;
		if (ThorDeckBridge.WaypointMode) mods |= SDL.SDL_Keymod.KMOD_LSHIFT;
		if (ForceMove) mods |= SDL.SDL_Keymod.KMOD_LALT;
		SDL.SDL_SetModState(mods);

		while (keyQueue.TryDequeue(out var k))
		{
			Key(window, k, true);
			Key(window, k, false);
		}

		Touch(window);

		if (!init)
		{
			init = true;
			SDL.SDL_InitSubSystem(SDL.SDL_INIT_GAMECONTROLLER);
		}

		if (pad == IntPtr.Zero || SDL.SDL_GameControllerGetAttached(pad) == SDL.SDL_bool.SDL_FALSE)
		{
			pad = IntPtr.Zero;
			for (var i = 0; i < SDL.SDL_NumJoysticks(); i++)
				if (SDL.SDL_IsGameController(i) == SDL.SDL_bool.SDL_TRUE)
				{
					pad = SDL.SDL_GameControllerOpen(i);
					Android.Util.Log.Info(GameMain.Tag, $"input: controller {SDL.SDL_GameControllerName(pad)}");
					break;
				}

			if (pad == IntPtr.Zero)
			{
				if (Environment.TickCount64 - lastScan > 5000)
				{
					lastScan = Environment.TickCount64;
					var n = SDL.SDL_NumJoysticks();
					var names = string.Join(", ", Enumerable.Range(0, n).Select(i => $"{SDL.SDL_JoystickNameForIndex(i)} gc={SDL.SDL_IsGameController(i)}"));
					Android.Util.Log.Info(GameMain.Tag, $"input: {n} joysticks: {names}");
				}

				return;
			}
		}

		var now = Environment.TickCount64;
		var dt = Math.Clamp((now - lastTicks) / 1000f, 0, 0.05f);
		lastTicks = now;

		var (ww, wh) = SurfaceSize(window);
		float Axis(SDL.SDL_GameControllerAxis a)
		{
			var v = SDL.SDL_GameControllerGetAxis(pad, a) / 32767f;
			return Math.Abs(v) < 0.18f ? 0 : (v - Math.Sign(v) * 0.18f) / 0.82f;
		}

		// cursor (quadratic response for precision)
		float lx = Axis(SDL.SDL_GameControllerAxis.SDL_CONTROLLER_AXIS_LEFTX), ly = Axis(SDL.SDL_GameControllerAxis.SDL_CONTROLLER_AXIS_LEFTY);
		if (lx != 0 || ly != 0)
		{
			var speed = 1500f * dt;
			cx = Math.Clamp(cx + lx * Math.Abs(lx) * speed, 0, ww - 1);
			cy = Math.Clamp(cy + ly * Math.Abs(ly) * speed, 0, wh - 1);
			Motion(window, (int)cx, (int)cy);
		}

		// right stick -> arrow keys (engine keyboard scrolling)
		float rx = Axis(SDL.SDL_GameControllerAxis.SDL_CONTROLLER_AXIS_RIGHTX), ry = Axis(SDL.SDL_GameControllerAxis.SDL_CONTROLLER_AXIS_RIGHTY);
		if (ThorDeckBridge.Renderer is { } wr)
		{
			if (rx != 0 || ry != 0)
				wr.Viewport.Scroll(new OpenRA.float2(rx * Math.Abs(rx), ry * Math.Abs(ry)) * (1800f * dt), false);
		}
		else
		{
			Arrow(window, 0, SDL.SDL_Keycode.SDLK_LEFT, rx < -0.3f);
			Arrow(window, 1, SDL.SDL_Keycode.SDLK_RIGHT, rx > 0.3f);
			Arrow(window, 2, SDL.SDL_Keycode.SDLK_UP, ry < -0.3f);
			Arrow(window, 3, SDL.SDL_Keycode.SDLK_DOWN, ry > 0.3f);
		}

		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_A, down =>
		{
			if (down && DeckView.ActivateFocus())
				return;
			Click(window, SDL.SDL_BUTTON_LEFT, down);
		}, true);
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_B, down => Click(window, SDL.SDL_BUTTON_RIGHT, down), true);
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_X, down => { if (down) ThorDeckBridge.Stop(); });
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_Y, down => { if (down) ThorDeckBridge.SetMode("attack"); });
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_LEFTSTICK, down => { if (down) ThorDeckBridge.Deploy(); });
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_LEFTSHOULDER, down => { if (down) DeckView.MoveFocus(-1); });
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_RIGHTSHOULDER, down => { if (down) DeckView.MoveFocus(1); });
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_BACK, down => Key(window, SDL.SDL_Keycode.SDLK_ESCAPE, down), true);
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_START, down => Key(window, SDL.SDL_Keycode.SDLK_RETURN, down), true);
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_DPAD_UP, down => { if (down) ThorDeckBridge.Group(0, false); });
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_DPAD_RIGHT, down => { if (down) ThorDeckBridge.Group(1, false); });
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_DPAD_DOWN, down => { if (down) ThorDeckBridge.Group(2, false); });
		Button(SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_DPAD_LEFT, down => { if (down) ThorDeckBridge.Group(3, false); });

		// The Thor reports L2/R2 as digital buttons (raw joystick buttons 15/16), not as the mapped trigger axes
		var joy = SDL.SDL_GameControllerGetJoystick(pad);
		var lt = SDL.SDL_GameControllerGetAxis(pad, SDL.SDL_GameControllerAxis.SDL_CONTROLLER_AXIS_TRIGGERLEFT) > 16000 || SDL.SDL_JoystickGetButton(joy, 15) != 0;
		var rt = SDL.SDL_GameControllerGetAxis(pad, SDL.SDL_GameControllerAxis.SDL_CONTROLLER_AXIS_TRIGGERRIGHT) > 16000 || SDL.SDL_JoystickGetButton(joy, 16) != 0;
		if (lt && !l2) { DeckView.Tab = (DeckView.Tab + DeckView.TabCount - 1) % DeckView.TabCount; DeckView.Producer = 0; DeckView.ScrollRow = 0; }
		if (rt && !r2) { DeckView.Tab = (DeckView.Tab + 1) % DeckView.TabCount; DeckView.Producer = 0; DeckView.ScrollRow = 0; }
		l2 = lt;
		r2 = rt;
	}

	// ---- touch (SDL's own touch->mouse emulation is off, see GameMain) ----
	// Di dalam game: seret 1 jari = geser kamera ke semua arah (mode "pan", default),
	// ketuk = klik kiri (pilih/perintah), tahan lama lalu seret = kotak seleksi,
	// cubit 2 jari = zoom + geser kamera, ketuk 2 jari = klik kanan di titik tengah.
	// Di menu/lobi (belum ada world) seret 1 jari tetap klik kiri tahan seperti mouse,
	// supaya daftar/menu bisa digeser. Mode seret "select" mengembalikan perilaku lama.
	static int touchState; // 0 idle, 1 pending tap, 2 pan 1 jari, 3 gesture 2 jari, 4 kotak seleksi, 5 tunggu semua jari lepas
	static long touchStart;
	static float tx, ty; // posisi awal jari pertama
	static float lx, ly; // posisi terakhir jari pertama / titik tengah 2 jari
	static float gStartX, gStartY, gDist, gStartDist;
	static float panRemX, panRemY; // sisa subpiksel pan agar seret pelan tidak hilang karena truncasi int

	static void PanCamera(OpenRA.Graphics.WorldRenderer wr, float dx, float dy)
	{
		// Scroll() membagi delta dengan Zoom dan tampilan diskala UIScale,
		// jadi kalikan UIScale agar map mengikuti jari 1:1 di layar.
		var scale = ThorSettings.PanSensitivity * OpenRA.Game.Settings.Graphics.UIScale;
		panRemX += dx * scale;
		panRemY += dy * scale;
		var ix = (int)panRemX;
		var iy = (int)panRemY;
		if (ix == 0 && iy == 0)
			return;
		panRemX -= ix;
		panRemY -= iy;
		wr.Viewport.Scroll(new OpenRA.float2(ix, iy), false);
	}

	// Ukuran permukaan render engine (mis. 1568x724 di mode Performa 60 FPS),
	// BUKAN ukuran jendela SDL fisik (2340x1080). Engine menafsirkan event mouse
	// dalam koordinat permukaan lalu membaginya dengan UIScale; memakai ukuran
	// fisik membuat semua klik UI meleset sejauh rasio render (menu mati di v0.2.4).
	static (int W, int H) SurfaceSize(IntPtr window)
	{
		// Renderer.Resolution = EffectiveWindowSize = permukaan / UIScale.
		if (OpenRA.Game.Renderer is { } r && r.Resolution.Width > 0)
		{
			var ui = OpenRA.Game.Settings.Graphics.UIScale;
			return ((int)Math.Round(r.Resolution.Width * ui), (int)Math.Round(r.Resolution.Height * ui));
		}
		SDL.SDL_GetWindowSize(window, out var ww, out var wh);
		return (ww, wh);
	}

	static void Touch(IntPtr window)
	{
		if (SDL.SDL_GetNumTouchDevices() == 0)
			return;

		var dev = SDL.SDL_GetTouchDevice(0);
		var n = SDL.SDL_GetNumTouchFingers(dev);
		var (ww, wh) = SurfaceSize(window);
		var now = Environment.TickCount64;

		(float X, float Y) Finger(int i)
		{
			var f = System.Runtime.InteropServices.Marshal.PtrToStructure<SDL.SDL_Finger>(SDL.SDL_GetTouchFinger(dev, i));
			return (f.x * ww, f.y * wh);
		}

		if (n >= 2)
		{
			var (ax, ay) = Finger(0);
			var (bx, by) = Finger(1);
			float mx = (ax + bx) / 2, my = (ay + by) / 2;
			var dist = MathF.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
			if (touchState == 4)
				Click(window, SDL.SDL_BUTTON_LEFT, false, lx, ly); // akhiri kotak seleksi yang sedang jalan
			if (touchState != 3)
			{
				touchState = 3;
				gStartX = lx = mx;
				gStartY = ly = my;
				gStartDist = gDist = dist;
				touchStart = now;
			}
			else if (ThorDeckBridge.Renderer is { } wr)
			{
				PanCamera(wr, lx - mx, ly - my);
				if (gDist > 1 && dist > 1)
					wr.Viewport.AdjustZoom(MathF.Log(dist / gDist), new OpenRA.int2((int)mx, (int)my));
				lx = mx;
				ly = my;
				gDist = dist;
			}

			return;
		}

		if (n == 1)
		{
			var (fx, fy) = Finger(0);
			switch (touchState)
			{
				case 0:
					touchState = 1;
					touchStart = now;
					tx = lx = cx = fx;
					ty = ly = cy = fy;
					Motion(window, (int)fx, (int)fy);
					break;
				case 1:
				{
					var moved = MathF.Sqrt((fx - tx) * (fx - tx) + (fy - ty) * (fy - ty));
					if (moved > 16)
					{
						if (ThorSettings.DragMode == "pan" && ThorDeckBridge.Renderer is { } wr)
						{
							touchState = 2;
							PanCamera(wr, lx - fx, ly - fy);
						}
						else
						{
							touchState = 4;
							Click(window, SDL.SDL_BUTTON_LEFT, true, tx, ty);
							Motion(window, (int)fx, (int)fy);
						}

						lx = cx = fx;
						ly = cy = fy;
					}
					else if (now - touchStart > 800 && moved < 12 && ThorDeckBridge.Renderer != null)
					{
						// tahan lama nyaris tanpa bergerak: mulai kotak seleksi dari titik awal.
						// 800ms (bukan 450) agar seret pelan tidak keburu jadi kotak seleksi.
						touchState = 4;
						Click(window, SDL.SDL_BUTTON_LEFT, true, tx, ty);
					}

					break;
				}

				case 2:
					if (ThorDeckBridge.Renderer is { } wr2)
						PanCamera(wr2, lx - fx, ly - fy);
					lx = cx = fx;
					ly = cy = fy;
					break;
				case 4:
					if (Math.Abs(fx - lx) + Math.Abs(fy - ly) > 0.5f)
					{
						lx = cx = fx;
						ly = cy = fy;
						Motion(window, (int)fx, (int)fy);
					}

					break;
				case 3:
					// satu jari lepas dari gesture 2 jari: jangan jadikan ketukan/geseran baru
					touchState = 5;
					break;
			}

			return;
		}

		// tidak ada jari
		switch (touchState)
		{
			case 1:
				Click(window, SDL.SDL_BUTTON_LEFT, true, tx, ty);
				Click(window, SDL.SDL_BUTTON_LEFT, false, tx, ty);
				break;
			case 4:
				Click(window, SDL.SDL_BUTTON_LEFT, false, lx, ly);
				break;
			case 3 when now - touchStart < 350
				&& Math.Abs(lx - gStartX) + Math.Abs(ly - gStartY) < 30
				&& (gStartDist <= 1 || Math.Abs(gDist / gStartDist - 1) < 0.15f):
				Motion(window, (int)lx, (int)ly);
				Click(window, SDL.SDL_BUTTON_RIGHT, true, lx, ly);
				Click(window, SDL.SDL_BUTTON_RIGHT, false, lx, ly);
				break;
		}

		touchState = 0;
	}

	static void Button(SDL.SDL_GameControllerButton b, Action<bool> onChange, bool sendUp = false)
	{
		var down = SDL.SDL_GameControllerGetButton(pad, b) != 0;
		held.TryGetValue(b, out var was);
		if (down != was)
		{
			held[b] = down;
			if (down || sendUp)
				onChange(down);
		}
	}

	static void Arrow(IntPtr window, int i, SDL.SDL_Keycode key, bool down)
	{
		if (arrows[i] == down)
			return;
		arrows[i] = down;
		Key(window, key, down);
	}

	static void Motion(IntPtr window, int x, int y)
	{
		var e = new SDL.SDL_Event();
		e.type = SDL.SDL_EventType.SDL_MOUSEMOTION;
		e.motion.windowID = SDL.SDL_GetWindowID(window);
		e.motion.x = x;
		e.motion.y = y;
		SDL.SDL_PushEvent(ref e);
		// Warp memakai koordinat jendela fisik, event memakai koordinat permukaan render.
		var (sw, sh) = SurfaceSize(window);
		SDL.SDL_GetWindowSize(window, out var ww, out var wh);
		if (sw > 0 && sh > 0)
			SDL.SDL_WarpMouseInWindow(window, x * ww / sw, y * wh / sh);
	}

	static void Click(IntPtr window, uint button, bool down) => Click(window, button, down, cx, cy);

	static void Click(IntPtr window, uint button, bool down, float x, float y)
	{
		var e = new SDL.SDL_Event();
		e.type = down ? SDL.SDL_EventType.SDL_MOUSEBUTTONDOWN : SDL.SDL_EventType.SDL_MOUSEBUTTONUP;
		e.button.windowID = SDL.SDL_GetWindowID(window);
		e.button.button = (byte)button;
		e.button.state = (byte)(down ? 1 : 0);
		e.button.clicks = 1;
		e.button.x = (int)x;
		e.button.y = (int)y;
		SDL.SDL_PushEvent(ref e);
	}

	static void Key(IntPtr window, SDL.SDL_Keycode key, bool down)
	{
		var e = new SDL.SDL_Event();
		e.type = down ? SDL.SDL_EventType.SDL_KEYDOWN : SDL.SDL_EventType.SDL_KEYUP;
		e.key.windowID = SDL.SDL_GetWindowID(window);
		e.key.state = (byte)(down ? 1 : 0);
		e.key.keysym.sym = key;
		e.key.keysym.scancode = SDL.SDL_GetScancodeFromKey(key);
		SDL.SDL_PushEvent(ref e);
	}
}
