#region Copyright & License Information

/*
 * Copyright 2007-2022 The OpenKrush Developers (see AUTHORS)
 * This file is part of OpenKrush, which is free software. It is made
 * available to you under the terms of the GNU General Public License
 * as published by the Free Software Foundation, either version 3 of
 * the License, or (at your option) any later version. For more
 * information, see COPYING.
 */

#endregion

namespace OpenRA.Mods.OpenKrush.Mechanics.AI.Traits;

using Common;
using Common.Activities;
using Common.Traits;
using Construction.Orders;
using Construction.Traits;
using JetBrains.Annotations;
using Misc.Traits;
using Oil.Traits;
using OpenRA.Traits;
using Production.Traits;
using Repairbays.Traits;
using Researching;
using Researching.Orders;
using Researching.Traits;

[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class BotAiInfo : ConditionalTraitInfo
{
	// For performance we delay some ai tasks => OpenKrush runs with 25 ticks per second (at normal speed).
	public int ThinkDelay = 25;

	// Thor v0.3.2: kesulitan AI (dipilih lewat tipe bot di lobby).
	public int ArmyCap = 40;
	public int WaveSize = 8;
	public string BotType = "computer";

	public override object Create(ActorInitializer init)
	{
		return new BotAi(init.World, this);
	}
}

public class BotAi : IBotTick
{
	private class OilPatchData
	{
		public readonly Actor OilPatch;
		public Actor? Derrick;
		public Actor? Drillrig;
		public Actor? PowerStation;
		public readonly List<Actor> Tankers = new();

		public OilPatchData(Actor oilPatch)
		{
			this.OilPatch = oilPatch;
		}
	}

	private class Sector
	{
		public readonly WPos Origin;
		public readonly List<OilPatchData> OilPatches = new();
		public bool Claimed;
		public bool AllyClaimed;
		public Actor? MobileBase;

		public Sector(WPos origin)
		{
			this.Origin = origin;
		}
	}

	private readonly World world;
	private readonly BotAiInfo info;

	private Sector[] sectors = Array.Empty<Sector>();
	private bool initialized;
	private int thinkDelay;
	private int lastAttackTick;

	public BotAi(World world, BotAiInfo info)
	{
		this.world = world;
		this.info = info;
	}

	void IBotTick.BotTick(IBot bot)
	{
		// Thor v0.3.2: tiga tingkat kesulitan = tiga instance BotAi;
		// hanya yang tipenya cocok dengan bot terpilih yang bekerja.
		if (bot.Player.BotType != this.info.BotType)
			return;

		if (!this.initialized)
			this.Initialize();

		this.thinkDelay = ++this.thinkDelay % this.info.ThinkDelay;

		if (this.thinkDelay != 0)
			return;

		this.UpdateSectorsClaims(bot);
		this.HandleMobileBases(bot);
		this.HandleMobileDerricks(bot);
		this.AssignOilActors(bot);
		this.ConstructBuildings(bot);
		this.SellBuildings(bot);

		// Thor v0.3.2: AI lama hanya membangun — tidak pernah produksi
		// pasukan, riset, atau menyerang, jadi bot diam di markas.
		this.ProduceArmy(bot);
		this.Research(bot);
		this.Attack(bot);
	}

	private void Initialize()
	{
		this.sectors = this.world.Actors.Where(actor => actor.Info.Name == "mpspawn").Select(actor => new Sector(actor.CenterPosition)).ToArray();

		foreach (var oilPatch in this.world.ActorsHavingTrait<OilPatch>())
		{
			var distanceToNearestSector = this.sectors.Min(sector => (sector.Origin - oilPatch.CenterPosition).Length);

			foreach (var sector in this.sectors.Where(sector => (sector.Origin - oilPatch.CenterPosition).Length == distanceToNearestSector))
				sector.OilPatches.Add(new(oilPatch));
		}

		Console.WriteLine(this.world.Map.Title);

		foreach (var sector in this.sectors)
		{
			Console.WriteLine(
				$"- Registered Sector [{sector.Origin.X},{sector.Origin.Y}] with {sector.OilPatches.Count} Oilpatches ({sector.OilPatches.Count(oilPatch => this.sectors.Count(s => s.OilPatches.Contains(oilPatch)) > 1)} shared)"
			);
		}

		this.initialized = true;
	}

	private void UpdateSectorsClaims(IBot bot)
	{
		var buildingsInSectors = this.world.ActorsHavingTrait<ProvidesPrerequisite>()
			.Where(actor => actor.Owner == bot.Player)
			.GroupBy(actor => this.sectors.MinBy(sector => (sector.Origin - actor.CenterPosition).Length))
			.ToDictionary(e => e.Key, e => e);

		// Thor v0.3.3: sektor kawan satu tim (pemain manusia di mode
		// Saya + AI vs AI) ditandai terpisah. Sebelumnya sektor pemain
		// terbaca "kosong" bagi bot kawan, mobile base-nya dikirim ke
		// sana dan diam — tidak bangun/produksi/menyerang membantu.
		var allySectors = this.world.ActorsHavingTrait<ProvidesPrerequisite>()
			.Where(actor => bot.Player.RelationshipWith(actor.Owner) == PlayerRelationship.Ally)
			.Select(actor => this.sectors.MinBy(sector => (sector.Origin - actor.CenterPosition).Length))
			.ToHashSet();

		foreach (var sector in this.sectors)
		{
			sector.Claimed = buildingsInSectors.ContainsKey(sector);
			sector.AllyClaimed = allySectors.Contains(sector);

			foreach (var oilPatch in sector.OilPatches.ToArray())
			{
				if (oilPatch.OilPatch is { IsDead: true })
				{
					sector.OilPatches.Remove(oilPatch);

					continue;
				}

				if (!sector.Claimed || oilPatch.Drillrig is { IsDead: true })
					oilPatch.Drillrig = null;

				if (!sector.Claimed || oilPatch.PowerStation is { IsDead: true })
					oilPatch.PowerStation = null;

				oilPatch.Tankers.RemoveAll(tanker => !sector.Claimed || tanker.IsDead);
			}
		}
	}

	private void SellBuildings(IBot bot)
	{
		var sellables = this.world.ActorsWithTrait<DeconstructSellable>()
			.Where(e => e.Actor.Owner == bot.Player && !e.Trait.IsTraitDisabled)
			.Select(e => e.Actor);

		foreach (var sellable in sellables)
		{
			if (!this.sectors.MinBy(sector => (sector.Origin - sellable.CenterPosition).Length).Claimed)
				bot.QueueOrder(new(SellOrderGenerator.Id, sellable, false));

			if (sellable.TraitOrDefault<Drillrig>() != null && !this.sectors.Any(s => s.OilPatches.Any(oilPatch => sellable == oilPatch.Drillrig)))
				bot.QueueOrder(new(SellOrderGenerator.Id, sellable, false));
		}
	}

	private void HandleMobileBases(IBot bot)
	{
		var mobileBases = this.world.ActorsHavingTrait<BaseBuilding>().Where(actor => actor.TraitsImplementing<Mobile>().Any() && actor.Owner == bot.Player);

		foreach (var sector in this.sectors)
		{
			if (sector.MobileBase is { IsDead: true })
				sector.MobileBase = null;
		}

		foreach (var mobileBase in mobileBases)
		{
			if (this.sectors.Any(sector => mobileBase == sector.MobileBase))
				continue;

			var sector = this.sectors.Where(s => s is { Claimed: false, AllyClaimed: false, MobileBase: null }).MinByOrDefault(s => (s.Origin - mobileBase.CenterPosition).Length);

			// Thor v0.3.4: semua sektor terisi bukan alasan diam —
			// deploy di tempat supaya bot tetap bangun/produksi.
			if (sector == null)
			{
				if (mobileBase.IsIdle)
					mobileBase.QueueActivity(mobileBase.Trait<Transforms>().GetTransformActivity());

				continue;
			}

			sector.MobileBase = mobileBase;
		}

		foreach (var sector in this.sectors)
		{
			if (sector.MobileBase is not { IsIdle: true })
				continue;

			// Thor v0.3.4: cukup dekat (<=2 sel) langsung deploy; kesamaan
			// posisi persis jarang terjadi dan membuat mobile base bolak-balik.
			sector.MobileBase.QueueActivity(
				(sector.Origin - sector.MobileBase.CenterPosition).Length <= WDist.FromCells(2).Length
					? sector.MobileBase.Trait<Transforms>().GetTransformActivity()
					: new Move(sector.MobileBase, this.world.Map.CellContaining(sector.Origin))
			);
		}
	}

	private void HandleMobileDerricks(IBot bot)
	{
		var derricks = this.world.ActorsHavingTrait<DeploysOnActor>().Where(actor => actor.Owner == bot.Player);

		foreach (var oilPatch in this.sectors.SelectMany(sector => sector.OilPatches.Where(op => !sector.Claimed || op.Derrick is { IsDead: true })))
			oilPatch.Derrick = null;

		foreach (var derrick in derricks)
		{
			if (this.sectors.Any(sector => sector.OilPatches.Any(oilPatch => derrick == oilPatch.Derrick)))
				continue;

			var oilPatch = this.sectors.Where(sector => sector.Claimed)
				.MinByOrDefault(sector => (sector.Origin - derrick.CenterPosition).Length)
				?.OilPatches.Where(oilPatch => oilPatch.Derrick == null && oilPatch.Drillrig == null)
				.MinByOrDefault(oilPatch => (oilPatch.OilPatch.CenterPosition - derrick.CenterPosition).Length);

			if (oilPatch == null)
				continue;

			oilPatch.Derrick = derrick;
		}

		foreach (var oilPatch in this.sectors.SelectMany(sector => sector.OilPatches))
		{
			if (oilPatch.Derrick is { IsIdle: true } && oilPatch.OilPatch.CenterPosition != oilPatch.Derrick.CenterPosition)
				oilPatch.Derrick.QueueActivity(new Move(oilPatch.Derrick, this.world.Map.CellContaining(oilPatch.OilPatch.CenterPosition)));
		}
	}

	private void AssignOilActors(IBot bot)
	{
		var drillrigs = this.world.ActorsHavingTrait<Drillrig>().Where(actor => actor.Owner == bot.Player).ToArray();
		var powerStations = this.world.ActorsHavingTrait<PowerStation>().Where(actor => actor.Owner == bot.Player).ToList();

		foreach (var sector in this.sectors.Where(sector => sector.Claimed))
		{
			foreach (var oilPatch in sector.OilPatches)
			{
				oilPatch.Drillrig ??= drillrigs.FirstOrDefault(drillrig => (drillrig.CenterPosition - oilPatch.OilPatch.CenterPosition).Length < WDist.FromCells(1).Length);

				if (oilPatch.PowerStation != null)
					powerStations.Remove(oilPatch.PowerStation);
			}
		}
		
		foreach (var powerStation in powerStations)
		{
			var oilPatch = this.sectors.Where(sector => sector.Claimed)
				.MinByOrDefault(sector => (sector.Origin - powerStation.CenterPosition).Length)
				?.OilPatches.Where(oilPatch => oilPatch is { Drillrig: { }, PowerStation: null })
				.MinByOrDefault(oilPatch => (oilPatch.OilPatch.CenterPosition - powerStation.CenterPosition).Length);

			if (oilPatch != null)
				oilPatch.PowerStation = powerStation;
		}
	}

	private void ConstructBuildings(IBot bot)
	{
		var productionQueue = this.world.ActorsWithTrait<SelfConstructingProductionQueue>()
			.FirstOrDefault(e => e.Actor.Owner == bot.Player && e.Trait.Info.Type == "building")
			.Trait;

		if (productionQueue == null)
			return;

		var buildables = productionQueue.BuildableItems().ToArray();

		var sectorOrder = this.sectors.Where(sector => sector.Claimed);

		var buildingsInSectors = this.world.ActorsHavingTrait<ProvidesPrerequisite>()
			.Where(actor => actor.Owner == bot.Player)
			.GroupBy(actor => this.sectors.MinBy(sector => (sector.Origin - actor.CenterPosition).Length))
			.ToDictionary(e => e.Key, e => e);

		foreach (var sector in sectorOrder)
		{
			if (!buildingsInSectors.TryGetValue(sector, out var buildingsInSector))
				continue;

			var build = buildables.Where(buildable => buildable.HasTraitInfo<BaseBuildingInfo>())
				.FirstOrDefault(buildable => buildingsInSector.All(building => building.Info.Name != buildable.Name));

			if (this.Build(bot, sector, build, productionQueue))
				continue;

			if (productionQueue.IsConstructing())
				continue;

			var oilPatch = sector.OilPatches.Where(oilPatch => oilPatch is { Drillrig: { }, PowerStation: null })
				.MinByOrDefault(oilPatch => (oilPatch.OilPatch.CenterPosition - sector.Origin).Length);

			if (oilPatch != null)
			{
				build = buildables.Where(buildable => buildable.HasTraitInfo<PowerStationInfo>())
					.FirstOrDefault(buildable => buildingsInSector.All(building => building.Info.Name != buildable.Name));

				if (this.Build(bot, sector, build, productionQueue, oilPatch.OilPatch.CenterPosition))
					break;
			}

			build = buildables.Where(buildable => buildable.HasTraitInfo<AdvancedProductionInfo>())
				.FirstOrDefault(buildable => buildingsInSector.All(building => building.Info.Name != buildable.Name));

			if (this.Build(bot, sector, build, productionQueue))
				break;

			build = buildables.Where(buildable => buildable.HasTraitInfo<ResearchesInfo>())
				.FirstOrDefault(buildable => buildingsInSector.All(building => building.Info.Name != buildable.Name));

			if (this.Build(bot, sector, build, productionQueue))
				break;

			build = buildables.Where(buildable => buildable.HasTraitInfo<CashTricklerInfo>())
				.FirstOrDefault(buildable => buildingsInSector.All(building => building.Info.Name != buildable.Name));

			if (this.Build(bot, sector, build, productionQueue))
				break;

			build = buildables.Where(buildable => buildable.HasTraitInfo<AdvancedAirstrikePowerInfo>())
				.FirstOrDefault(buildable => buildingsInSector.All(building => building.Info.Name != buildable.Name));

			if (this.Build(bot, sector, build, productionQueue))
				break;

			build = buildables.Where(buildable => buildable.HasTraitInfo<AdvancedProductionInfo>())
				.FirstOrDefault(
					buildable =>
					{
						var existing = buildingsInSector.Where(building => building.Info.Name == buildable.Name).ToArray();

						if (existing.Length != 1)
							return false;

						var researchable = existing.First().TraitOrDefault<Researchable>();

						return researchable == null || researchable.Level == researchable.MaxLevel;
					}
				);

			if (this.Build(bot, sector, build, productionQueue))
				break;

			build = buildables.Where(buildable => buildable.HasTraitInfo<RepairsVehiclesInfo>())
				.FirstOrDefault(buildable => buildingsInSector.All(building => building.Info.Name != buildable.Name));

			if (this.Build(bot, sector, build, productionQueue))
				break;
		}
	}

	private Actor[] CombatUnits(IBot bot)
	{
		return this.world.ActorsHavingTrait<Armament>()
			.Where(a => a.Owner == bot.Player && a.IsInWorld && !a.IsDead
				&& a.TraitsImplementing<Mobile>().Any())
			.ToArray();
	}

	private void ProduceArmy(IBot bot)
	{
		if (this.CombatUnits(bot).Length >= this.info.ArmyCap)
			return;

		foreach (var queue in this.world.ActorsWithTrait<AdvancedProductionQueue>()
			.Where(e => e.Actor.Owner == bot.Player && e.Actor.IsInWorld)
			.Select(e => e.Trait))
		{
			// Thor v0.3.4: antrean yang ter-pause jangan membuat bot diam.
			foreach (var queued in queue.AllQueued().Where(q => q.Paused))
				queued.Pause(false);

			if (queue.AllQueued().Any())
				continue;

			// Unit tempur termurah yang bisa dibangun (punya senjata + bisa jalan),
			// bergiliran supaya pasukan campuran, bukan satu jenis saja.
			var buildables = queue.BuildableItems()
				.Where(b => b.HasTraitInfo<ArmamentInfo>() && b.HasTraitInfo<MobileInfo>())
				.OrderBy(b => b.TraitInfoOrDefault<ValuedInfo>()?.Cost ?? 0)
				.ToArray();
			if (buildables.Length == 0)
				continue;

			var pick = buildables[this.world.WorldTick / this.info.ThinkDelay % buildables.Length];
			bot.QueueOrder(Order.StartProduction(queue.Actor, pick.Name, 1));
		}
	}

	private void Research(IBot bot)
	{
		var lab = this.world.ActorsWithTrait<Researches>()
			.FirstOrDefault(e => e.Actor.Owner == bot.Player && e.Actor.IsInWorld && !e.Trait.IsTraitDisabled
				&& e.Trait.GetState() == ResarchState.Available).Actor;
		if (lab == null)
			return;

		var target = this.world.ActorsWithTrait<Researchable>()
			.Where(e => e.Actor.Owner == bot.Player && e.Actor.IsInWorld && !e.Actor.IsDead
				&& !e.Trait.IsTraitDisabled && e.Trait.MaxLevel > 0 && e.Trait.Level < e.Trait.MaxLevel
				&& e.Trait.ResearchedBy == null)
			.OrderBy(e => e.Trait.Level)
			.Select(e => e.Actor)
			.FirstOrDefault();
		if (target != null)
			bot.QueueOrder(new Order(ResearchOrderTargeter.Id, lab, Target.FromActor(target), false));
	}

	private void Attack(IBot bot)
	{
		var idle = this.CombatUnits(bot).Where(a => a.IsIdle).ToArray();
		if (idle.Length == 0)
			return;

		// Thor v0.3.6: pembagian tugas sesuai konteks + kesulitan.
		// Musuh datang (unit bersenjata musuh dekat pasukan/bangunan
		// sendiri): sebagian menembak musuh yang datang, sebagian tetap
		// menghancurkan bangunan musuh — tidak semua diam dan tidak
		// semua ke satu target. Mudah sederhana (semua ke musuh datang),
		// Normal sepertiga bertahan, Sulit separuh bertahan dan separuh
		// menyerang bangunan.
		var ownBuildings = this.world.ActorsHavingTrait<Building>()
			.Where(a => a.Owner == bot.Player && a.IsInWorld && !a.IsDead)
			.ToArray();
		var threat = this.world.ActorsHavingTrait<Armament>()
			.Where(a => a.IsInWorld && !a.IsDead && !a.Owner.NonCombatant
				&& a.TraitsImplementing<Mobile>().Any()
				&& bot.Player.RelationshipWith(a.Owner) == PlayerRelationship.Enemy)
			.Where(e => idle.Any(u => (u.CenterPosition - e.CenterPosition).Length < 14336)
				|| ownBuildings.Any(b => (b.CenterPosition - e.CenterPosition).Length < 14336))
			.MinByOrDefault(e => idle.Min(u => (u.CenterPosition - e.CenterPosition).Length));
		if (threat != null)
		{
			var buildingTarget = this.world.ActorsHavingTrait<Building>()
				.Where(a => a.IsInWorld && !a.IsDead && !a.Owner.NonCombatant
					&& bot.Player.RelationshipWith(a.Owner) == PlayerRelationship.Enemy)
				.MinByOrDefault(a => idle.Min(u => (u.CenterPosition - a.CenterPosition).Length));

			var tier = this.info.BotType == "computer-hard" ? 2
				: this.info.BotType == "computer-easy" ? 0 : 1;
			var defendCount = buildingTarget == null || tier == 0 || idle.Length < 3
				? idle.Length
				: Math.Clamp((idle.Length + (tier == 2 ? 1 : 2)) / (tier == 2 ? 2 : 3), 1, idle.Length - 1);

			var byThreat = idle
				.OrderBy(u => (u.CenterPosition - threat.CenterPosition).Length)
				.ToArray();
			var defenders = byThreat.Take(defendCount).ToArray();
			var attackers = byThreat.Skip(defendCount).ToArray();

			this.lastAttackTick = this.world.WorldTick;
			bot.QueueOrder(new Order("Attack", null, Target.FromActor(threat), false, groupedActors: defenders));
			if (attackers.Length > 0 && buildingTarget != null)
				bot.QueueOrder(new Order("Attack", null, Target.FromActor(buildingTarget), false, groupedActors: attackers));
			return;
		}

		// Thor v0.3.6: unit idle yang sudah dekat bangunan musuh harus
		// langsung menghancurkannya, berapa pun jumlahnya. Sebelumnya
		// AttackMove ke sel bangunan selesai di dekat target, lalu sisa
		// gelombang kecil (<3 / produksi jalan) tidak pernah diperintah
		// ulang — unit diam menunggu di samping bangunan musuh.
		var nearBuilding = this.world.ActorsHavingTrait<Building>()
			.Where(a => a.IsInWorld && !a.IsDead && !a.Owner.NonCombatant
				&& bot.Player.RelationshipWith(a.Owner) == PlayerRelationship.Enemy)
			.Where(b => idle.Any(u => (u.CenterPosition - b.CenterPosition).Length < 10240))
			.MinByOrDefault(b => idle.Min(u => (u.CenterPosition - b.CenterPosition).Length));
		if (nearBuilding != null)
		{
			var attackers = idle
				.Where(u => (u.CenterPosition - nearBuilding.CenterPosition).Length < 15360)
				.ToArray();
			this.lastAttackTick = this.world.WorldTick;
			bot.QueueOrder(new Order("Attack", null, Target.FromActor(nearBuilding), false, groupedActors: attackers));
			return;
		}

		// Thor v0.3.4: bot tidak boleh diam lama. Gelombang penuh langsung
		// serang; gelombang kecil (>=3) serang juga bila pasukan sudah
		// banyak, antrean produksi kosong, atau sudah >30 detik tidak
		// menyerang padahal ada pasukan idle.
		var producing = this.world.ActorsWithTrait<AdvancedProductionQueue>()
			.Any(e => e.Actor.Owner == bot.Player && e.Actor.IsInWorld && e.Trait.AllQueued().Any());
		var waitedLong = this.world.WorldTick - this.lastAttackTick > 750;
		if (idle.Length < this.info.WaveSize
			&& !(idle.Length >= 3 && (this.CombatUnits(bot).Length >= this.info.ArmyCap / 2 || !producing || waitedLong)))
			return;

		var center = idle[0].CenterPosition;

		// Sasaran berurutan: bangunan musuh, unit musuh apa pun (termasuk
		// mobile base yang belum deploy), lalu sektor yang bukan milik
		// sendiri/kawan. Tidak ada target bukan alasan berhenti total.
		var enemy = this.world.ActorsHavingTrait<Building>()
			.Where(a => a.IsInWorld && !a.IsDead && !a.Owner.NonCombatant
				&& bot.Player.RelationshipWith(a.Owner) == PlayerRelationship.Enemy)
			.MinByOrDefault(a => (a.CenterPosition - center).Length);
		enemy ??= this.world.Actors
			.Where(a => a.IsInWorld && !a.IsDead && !a.Owner.NonCombatant
				&& bot.Player.RelationshipWith(a.Owner) == PlayerRelationship.Enemy)
			.MinByOrDefault(a => (a.CenterPosition - center).Length);

		CPos? targetCell = enemy?.Location;
		if (targetCell == null)
		{
			var sector = this.sectors.Where(s => !s.Claimed && !s.AllyClaimed)
				.MinByOrDefault(s => (s.Origin - center).Length);
			if (sector != null)
				targetCell = this.world.Map.CellContaining(sector.Origin);
		}
		if (targetCell == null)
			return;

		this.lastAttackTick = this.world.WorldTick;

		// Thor v0.3.6: sasaran aktor (bangunan/unit musuh) diserang
		// langsung sebagai target, bukan AttackMove ke selnya — sel
		// bangunan terisi footprint sehingga gelombang berhenti di
		// dekatnya tanpa menghancurkan. AttackMove hanya untuk sektor.
		if (enemy != null)
			bot.QueueOrder(new Order("Attack", null, Target.FromActor(enemy), false, groupedActors: idle));
		else
			bot.QueueOrder(new Order("AttackMove", null, Target.FromCell(this.world, targetCell.Value), false, groupedActors: idle));
	}

	private bool Build(IBot bot, Sector sector, ActorInfo? buildable, ProductionQueue queue, WPos? target = null)
	{
		if (buildable == null)
			return false;

		var buildingInfo = buildable.TraitInfoOrDefault<BuildingInfo>();

		if (buildingInfo == null)
			return true;

		var center = this.world.Map.CellContaining(sector.Origin);
		var buildTarget = target == null ? center : this.world.Map.CellContaining(target.Value);
		var minRange = 0;
		var maxRange = this.sectors.Where(other => other != sector).Min(other => (other.Origin - sector.Origin).Length) / 1024 / 2;

		var cells = this.world.Map.FindTilesInAnnulus(center, minRange, maxRange);

		cells = center != buildTarget ? cells.OrderBy(c => (c - buildTarget).LengthSquared) : cells.Shuffle(this.world.LocalRandom);

		foreach (var cell in cells)
		{
			if (!this.world.CanPlaceBuilding(cell, buildable, buildingInfo, null))
				continue;

			if (!buildingInfo.IsCloseEnoughToBase(this.world, bot.Player, buildable, cell))
				continue;

			bot.QueueOrder(
				new("PlaceBuilding", bot.Player.PlayerActor, Target.FromCell(this.world, cell), false)
				{
					TargetString = buildable.Name, ExtraData = queue.Actor.ActorID, SuppressVisualFeedback = true
				}
			);

			return true;
		}

		// Thor v0.3.4: tidak ada sel yang bisa ditempati — laporkan gagal
		// supaya bangunan lain dicoba, bukan diam menunggu yang ini.
		return false;
	}
}
