#region Copyright & License Information

/*
 * Copyright 2007-2026 The OpenKrush Developers (see AUTHORS)
 * This file is part of OpenKrush, which is free software. It is made
 * available to you under the terms of the GNU General Public License
 * as published by the Free Software Foundation, either version 3 of
 * the License, or (at your option) any later version. For more
 * information, see COPYING.
 */

#endregion

namespace OpenRA.Mods.OpenKrush.Thor;

using System.Collections.ObjectModel;
using Common.Traits;
using JetBrains.Annotations;
using OpenRA.Traits;

/// <summary>
/// Thor v0.3.2: mode Cepat — pilihan lobby "Kecepatan bangun/latih/upgrade"
/// Normal (100%) / Cepat (50% waktu) / Sangat Cepat (25% waktu).
/// Thor v0.3.7: tambah Super Cepat (10% waktu, 10x) supaya bangun,
/// latih, dan upgrade/riset selesai hitungan detik.
/// Berlaku adil untuk semua pemain termasuk AI karena dibaca dari
/// GlobalSettings lobby yang sama di semua klien.
/// </summary>
[UsedImplicitly]
[Desc("Thor: kecepatan produksi global (mode Cepat).")]
public class ThorFastModeOptionInfo : TraitInfo, ILobbyOptions
{
	public const string Id = "ThorFastMode";

	IEnumerable<LobbyOption> ILobbyOptions.LobbyOptions(MapPreview mapPreview)
	{
		yield return new(
			Id,
			"Kecepatan bangun/latih",
			"Mode Cepat: Normal, Cepat (2x), Sangat Cepat (4x), atau Super Cepat (10x) untuk bangun, latih pasukan, dan upgrade. Berlaku untuk semua pemain termasuk AI.",
			true,
			0,
			new ReadOnlyDictionary<string, string>(new Dictionary<string, string>
			{
				{ "100", "Normal" },
				{ "50", "Cepat (2x)" },
				{ "25", "Sangat Cepat (4x)" },
				{ "10", "Super Cepat (10x)" }
			}),
			"100",
			false,
			"Thor");
	}

	public override object Create(ActorInitializer init) => new ThorFastModeOption();
}

public class ThorFastModeOption { }

/// <summary>Modifier waktu produksi dari mode Cepat; dipasang di template unit/bangunan.</summary>
[UsedImplicitly]
[Desc("Thor: waktu produksi mengikuti mode Cepat lobby.")]
public class ThorFastProductionInfo : TraitInfo<ThorFastProduction>, IProductionTimeModifierInfo
{
	int IProductionTimeModifierInfo.GetProductionTimeModifier(TechTree techTree, string queue)
	{
		var value = techTree.Owner.PlayerActor.World.LobbyInfo.GlobalSettings
			.OptionOrDefault(ThorFastModeOptionInfo.Id, ThorGameSettings.FastMode);
		return int.TryParse(value, out var percent) ? Math.Clamp(percent, 10, 100) : 100;
	}
}

public class ThorFastProduction { }

/// <summary>
/// Thor v0.3.4: Uang Tak Terbatas — pilihan lobby on/off, berlaku adil
/// semua pemain termasuk AI. Trait pemain menjaga kas tetap penuh.
/// </summary>
[UsedImplicitly]
[Desc("Thor: uang tak terbatas (semua pemain termasuk AI).")]
public class ThorUnlimitedMoneyOptionInfo : TraitInfo, ILobbyOptions
{
	public const string Id = "ThorUnlimitedMoney";

	IEnumerable<LobbyOption> ILobbyOptions.LobbyOptions(MapPreview mapPreview)
	{
		yield return new(
			Id,
			"Uang Tak Terbatas",
			"Uang tidak pernah habis untuk semua pemain termasuk AI.",
			true,
			1,
			new ReadOnlyDictionary<string, string>(new Dictionary<string, string>
			{
				{ "off", "Mati" },
				{ "on", "Hidup" }
			}),
			"off",
			false,
			"Thor");
	}

	public override object Create(ActorInitializer init) => new ThorUnlimitedMoneyOption();
}

public class ThorUnlimitedMoneyOption { }

[UsedImplicitly]
[Desc("Thor: kas pemain dijaga penuh bila Uang Tak Terbatas hidup.")]
public class ThorUnlimitedMoneyInfo : TraitInfo
{
	public override object Create(ActorInitializer init) => new ThorUnlimitedMoney(init);
}

public class ThorUnlimitedMoney : ITick
{
	readonly bool enabled;
	PlayerResources resources;

	public ThorUnlimitedMoney(ActorInitializer init)
	{
		enabled = init.Self.World.LobbyInfo.GlobalSettings
			.OptionOrDefault(ThorUnlimitedMoneyOptionInfo.Id, ThorGameSettings.UnlimitedMoney) == "on";

		// PlayerResources belum tentu sudah dibuat saat trait ini
		// dikonstruksi (urutan trait di yaml) — ambil malas di Tick.
	}

	void ITick.Tick(Actor self)
	{
		if (!enabled)
			return;

		resources ??= self.TraitOrDefault<PlayerResources>();
		if (resources != null && resources.Cash < 1000000)
			resources.Cash = 1000000;
	}
}
