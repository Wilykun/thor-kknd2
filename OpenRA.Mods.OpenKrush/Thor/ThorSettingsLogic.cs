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

using OpenRA.Graphics;
using OpenRA.Mods.Common.Widgets;
using OpenRA.Mods.Common.Widgets.Logic;
using OpenRA.Primitives;
using OpenRA.Support;
using OpenRA.Widgets;

namespace OpenRA.Mods.OpenKrush.Thor;

/// <summary>
/// Panel "HP/Android" di halaman Settings bawaan game: mode tampilan,
/// seret 1 jari, sensitivitas, ukuran UI, FPS debug, dan mode performa.
/// Semua nilai satu sumber dengan overlay Android (ThorGameSettings).
/// Ketuk tombol pilihan untuk mengganti nilai (berputar).
/// </summary>
public class ThorSettingsLogic : ChromeLogic
{
	[ObjectCreator.UseCtor]
	public ThorSettingsLogic(Widget widget,
		Action<string, string, Func<Widget, Func<bool>>, Func<Widget, Action>> registerPanel,
		string panelID, string label)
	{
		registerPanel(panelID, label, _ => () => false, _ => () => { });

		// ScrollPanel menata anaknya saat AddChild, sebelum Bounds dari yaml
		// terhitung, jadi semua baris menumpuk di atas kalau layout tidak
		// dihitung ulang sesudah panel dimuat (panel bawaan memanggil ini
		// lewat SettingsUtils di logic masing-masing).
		var scrollPanel = widget.Get<ScrollPanelWidget>("THOR_SCROLLPANEL");
		SettingsUtils.AdjustSettingsScrollPanelLayout(scrollPanel);

		Cycle(widget, "THOR_DISPLAY_MODE",
			new[] { ("auto", "Otomatis"), ("hp", "HP (satu layar)"), ("console", "Console (dual-screen)") },
			() => ThorGameSettings.DisplayMode,
			v => ThorGameSettings.DisplayMode = v);

		// Thor v0.3.2: seret 1 jari selalu Geser kamera (kotak seleksi
		// lewat tahan lama), tidak ada pilihan yang bisa membuatnya
		// wajib 2 jari lagi.
		var dragButton = widget.Get<ButtonWidget>("THOR_DRAG_MODE");
		dragButton.GetText = () => "Geser kamera (tahan lama = kotak seleksi)";
		dragButton.OnClick = () => { ThorGameSettings.DragMode = "pan"; };

		var sens = widget.Get<SliderWidget>("THOR_PAN_SENSITIVITY");
		sens.MinimumValue = 0.5f;
		sens.MaximumValue = 2.5f;
		sens.Ticks = 21;
		sens.Value = ThorGameSettings.PanSensitivity;
		sens.OnChange += v =>
		{
			ThorGameSettings.PanSensitivity = v;
			ThorGameSettings.NotifyChanged();
		};
		var sensLabel = widget.Get<LabelWidget>("THOR_PAN_SENSITIVITY_LABEL");
		sensLabel.GetText = () => $"Sensitivitas geser kamera: {ThorGameSettings.PanSensitivity:0.0}x";

		Cycle(widget, "THOR_UI_SIZE",
			new[] { ("auto", "Otomatis"), ("small", "Kecil"), ("medium", "Sedang"), ("large", "Besar") },
			() => ThorGameSettings.UiSize,
			v =>
			{
				ThorGameSettings.UiSize = v;
				ApplyUiScaleRealtime();
			});

		Cycle(widget, "THOR_PERF_MODE",
			new[] { ("auto", "Otomatis"), ("60", "60 FPS"), ("hemat", "Hemat") },
			() => ThorGameSettings.PerfMode,
			v =>
			{
				ThorGameSettings.PerfMode = v;
				ThorGameSettings.ApplyPerfToEngine();
			});

		Cycle(widget, "THOR_FAST_MODE",
			new[] { ("100", "Normal"), ("50", "Cepat (2x)"), ("25", "Sangat Cepat (4x)"), ("10", "Super Cepat (10x)") },
			() => ThorGameSettings.FastMode,
			v => ThorGameSettings.FastMode = v);

		Cycle(widget, "THOR_AI_DIFFICULTY",
			new[] { ("computer-easy", "Computer Mudah"), ("computer", "Computer"), ("computer-hard", "Computer Sulit") },
			() => ThorGameSettings.AiDifficulty,
			v => ThorGameSettings.AiDifficulty = v);

		Cycle(widget, "THOR_UNLIMITED_MONEY",
			new[] { ("off", "Mati"), ("on", "Hidup") },
			() => ThorGameSettings.UnlimitedMoney,
			v => ThorGameSettings.UnlimitedMoney = v);

		var touchDebug = widget.Get<CheckboxWidget>("THOR_TOUCH_DEBUG");
		touchDebug.IsChecked = () => ThorGameSettings.ShowTouchDebug;
		touchDebug.OnClick = () =>
		{
			ThorGameSettings.ShowTouchDebug = !ThorGameSettings.ShowTouchDebug;
			ThorGameSettings.NotifyChanged();
		};

		var fps = widget.Get<CheckboxWidget>("THOR_SHOW_FPS");
		fps.IsChecked = () => ThorGameSettings.ShowFps;
		fps.OnClick = () =>
		{
			ThorGameSettings.ShowFps = !ThorGameSettings.ShowFps;
			ThorGameSettings.NotifyChanged();
		};
	}

	static void Cycle(Widget widget, string id, (string Value, string Text)[] options,
		Func<string> get, Action<string> set)
	{
		var button = widget.Get<DropDownButtonWidget>(id);
		button.GetText = () => options.FirstOrDefault(o => o.Value == get()).Text ?? get();
		// Thor v0.3.2: ketuk = panel pilihan muncul di tengah layar.
		button.OnClick = () => button.ShowThorChoicePanel(
			options.FirstOrDefault(o => o.Value == get()).Text ?? "Pilih",
			options.Select(o => (
				Label: o.Text,
				Selected: o.Value == get(),
				Disabled: false,
				OnClick: (Action)(() =>
				{
					set(o.Value);
					ThorGameSettings.NotifyChanged();
				}))).ToList());
	}

	/// Ukuran UI langsung terasa tanpa restart: skala renderer diganti dan
	/// layout semua widget dihitung ulang (cara yang sama dengan dropdown
	/// UI Scale bawaan di DisplaySettingsLogic).
	static void ApplyUiScaleRealtime()
	{
		Game.RunAfterTick(() =>
		{
			var native = Game.Renderer.NativeResolution;
			var consoleMode = ThorGameSettings.DisplayMode == "console";
			var scale = ThorGameSettings.UiScaleFor(native.Width, native.Height, consoleMode, 2.75f);
			var oldScale = Game.Settings.Graphics.UIScale;
			if (Math.Abs(scale - oldScale) < 0.01f)
				return;

			Game.Settings.Graphics.UIScale = scale;
			Game.Renderer.SetUIScale(scale);
			RecalculateWidgetLayout(Ui.Root);
			Viewport.LastMousePos = (Viewport.LastMousePos.ToFloat2() * oldScale / scale).ToInt2();
		});
	}

	static void RecalculateWidgetLayout(Widget w, bool insideScrollPanel = false)
	{
		if (w.Id == "BADGES_CONTAINER" || w.Id == "SETTINGS_TAB_CONTAINER")
			return;

		var parentBounds = w.Parent == null
			? new Rectangle(0, 0, Game.Renderer.Resolution.Width, Game.Renderer.Resolution.Height)
			: w.Parent.Bounds;

		var substitutions = new Dictionary<string, int>
		{
			{ "WINDOW_RIGHT", Game.Renderer.Resolution.Width },
			{ "WINDOW_BOTTOM", Game.Renderer.Resolution.Height },
			{ "PARENT_RIGHT", parentBounds.Width },
			{ "PARENT_LEFT", parentBounds.Left },
			{ "PARENT_TOP", parentBounds.Top },
			{ "PARENT_BOTTOM", parentBounds.Height }
		};

		var width = Evaluator.Evaluate(w.Width, substitutions);
		var height = Evaluator.Evaluate(w.Height, substitutions);

		substitutions.Add("WIDTH", width);
		substitutions.Add("HEIGHT", height);

		if (insideScrollPanel)
			w.Bounds = new Rectangle(w.Bounds.X, w.Bounds.Y, width, w.Bounds.Height);
		else
			w.Bounds = new Rectangle(
				Evaluator.Evaluate(w.X, substitutions),
				Evaluator.Evaluate(w.Y, substitutions),
				width,
				height);

		foreach (var c in w.Children)
			RecalculateWidgetLayout(c, insideScrollPanel || w is ScrollPanelWidget);
	}
}
