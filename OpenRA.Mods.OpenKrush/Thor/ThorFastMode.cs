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
			"Mode Cepat: Normal, Cepat (2x), atau Sangat Cepat (4x) untuk bangun, latih pasukan, dan upgrade. Berlaku untuk semua pemain termasuk AI.",
			true,
			0,
			new ReadOnlyDictionary<string, string>(new Dictionary<string, string>
			{
				{ "100", "Normal" },
				{ "50", "Cepat (2x)" },
				{ "25", "Sangat Cepat (4x)" }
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
			.OptionOrDefault(ThorFastModeOptionInfo.Id, "100");
		return int.TryParse(value, out var percent) ? Math.Clamp(percent, 10, 100) : 100;
	}
}

public class ThorFastProduction { }
