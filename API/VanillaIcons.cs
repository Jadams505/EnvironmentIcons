using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.RGB;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Invasions;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;
using Events = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events;

namespace EnvironmentIcons.API;

#region Biomes
public class CrimsonEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheCrimson;

	public override Condition Applies()
	{
		return Condition.InCrimson;
	}

	public override IEnumerable<Position>? GetConstraints() => 
		[new After(ModContent.GetInstance<CorruptUndergroundDesert_EnvironmentIcon>())];
}

public class CorruptionEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheCorruption;

	public override Condition Applies() => Condition.InCorrupt;

	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Sky_EnvironmentIcon>())];
}

public class SurfaceEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Surface;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.InForest", () => Main.LocalPlayer.ZoneForest);

	public override IEnumerable<Position>? GetConstraints() =>
		[new Before(ModContent.GetInstance<DayTime_EnvironmentIcon>())];
}

public class GraveyardEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Graveyard;
	public override Condition Applies() => Condition.InGraveyard;

	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<BloodMoon_EnvironmentIcon>())];
}

public class UndergroundJungleEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundJungle;

	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.InUndergroundJungle",
		CommonConditions.UndergroundBiome.Jungle.IsActive);

	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Jungle_EnvironmentIcon>())];
}

public class UnderworldEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheUnderworld;
	public override Condition Applies() => Condition.InUnderworld; 
	public override IEnumerable<Position>? GetConstraints() => 
		[new After(ModContent.GetInstance<Dungeon_EnvironmentIcon>())];
}

public class Dungeon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheDungeon;
	public override Condition Applies() => Condition.InDungeon;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Meteor_EnvironmentIcon>())];
}

public class Underground_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Underground;
	public override Condition Applies() => Condition.InDirtLayerHeight;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<GraveyardEnvironmentIcon>())];
}

public class Hallow_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheHallow;
	public override Condition Applies() => Condition.InHallow;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<CrimsonUndergroundDesert_EnvironmentIcon>())];
}

public class UndergroundMushroom_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundMushroom;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.InUndergroundMushroom",
		CommonConditions.UndergroundBiome.Mushroom.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Marble_EnvironmentIcon>())];
}

public class Jungle_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Jungle;
	public override Condition Applies() => Condition.InJungle;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Ocean_EnvironmentIcon>())];
}

public class Caverns_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Caverns;
	public override Condition Applies() => Condition.InRockLayerHeight;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Underground_EnvironmentIcon>())];
}

public class UndergroundSnow_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundSnow;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.InUndergroundSnow",
		CommonConditions.UndergroundBiome.Ice.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Snow_EnvironmentIcon>())];
}

public class Ocean_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Ocean;
	public override Condition Applies() => Condition.InBeach;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Sandstorm_EnvironmentIcon>())];
}

public class SurfaceMushroom_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => SurfaceMushroom;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Glowshroom",
		CommonConditions.SurfaceBiome.Mushroom.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<HallowUndergroundDesert_EnvironmentIcon>())];
}

public class UndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundDesert;
	public override Condition Applies() => Condition.InUndergroundDesert;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Desert_EnvironmentIcon>())];
}

public class Snow_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Snow;
	public override Condition Applies() => Condition.InSnow;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<SpiderNest_EnvironmentIcon>())];
}

public class Desert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Desert;
	public override Condition Applies() => Condition.InDesert;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<UndergroundSnow_EnvironmentIcon>())];
}

public class Meteor_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Meteor;
	public override Condition Applies() => Condition.InMeteor;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<UndergroundJungleEnvironmentIcon>())];
}

public class Oasis_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Oasis;
	public override Condition Applies() => new(LocalizedText.Empty, () => false); // Unused in vanilla
	public override IEnumerable<Position>? GetConstraints() => 
		[new After(ModContent.GetInstance<Sky_EnvironmentIcon>())]; // based on ordering in spritesheet
}

public class SpiderNest_EnvironmentIcon : BestiaryEnvironmentIcon
{
	/// <summary>
	/// Returns true if the player is touching spider nest walls
	/// </summary>
	/// <param name="player"></param>
	/// <returns></returns>
	public static bool ZoneSpiderNest(Player player)
	{
		var position = player.position.ToTileCoordinates();
		var tile = Framing.GetTileSafely(position.X, position.Y);
		return tile.WallType == WallID.SpiderUnsafe;
	}

	protected override IFilterInfoProvider InfoProvider => SpiderNest;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.SpiderNest", 
		() => ZoneSpiderNest(Main.LocalPlayer));
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<UndergroundMushroom_EnvironmentIcon>())];
}

public class Temple_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheTemple;
	public override Condition Applies() => Condition.InLihzhardTemple;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<SurfaceMushroom_EnvironmentIcon>())];
}

public class CorruptUndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CorruptUndergroundDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CorruptUndergroundDesert",
		CommonConditions.UndergroundBiome.CorruptDesert.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<CorruptDesert_EnvironmentIcon>())];
}

public class CrimsonUndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CrimsonUndergroundDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CrimsonUndergroundDesert",
		CommonConditions.UndergroundBiome.CrimsonDesert.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<CrimsonDesert_EnvironmentIcon>())];
}

public class HallowUndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => HallowUndergroundDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.HallowUndergroundDesert",
		CommonConditions.UndergroundBiome.HallowDesert.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<HallowDesert_EnvironmentIcon>())];
}

public class CorruptDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CorruptDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CorruptDesert", () =>
		Condition.InDesert.IsMet() && Condition.InCorrupt.IsMet());
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<CorruptIce_EnvironmentIcon>())];
}

public class CrimsonDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CrimsonDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CrimsonDesert", () =>
		Condition.InDesert.IsMet() && Condition.InCrimson.IsMet());
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<CrimsonIce_EnvironmentIcon>())];
}

public class HallowDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => HallowDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.HallowDesert", () =>
		Condition.InDesert.IsMet() && Condition.InHallow.IsMet());
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<HallowIce_EnvironmentIcon>())];
}

public class Granite_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Granite;
	public override Condition Applies() => Condition.InGranite;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Caverns_EnvironmentIcon>())];
}

public class UndergroundCorruption_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundCorruption;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.UndergroundCorruption",
		CommonConditions.UndergroundBiome.Corrupt.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<CorruptionEnvironmentIcon>())];
}

public class UndergroundCrimson_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundCrimson;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.UndergroundCrimson",
		CommonConditions.UndergroundBiome.Crimson.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<CrimsonEnvironmentIcon>())];
}

public class UndergroundHallow_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundHallow;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.UndergroundHallow",
		CommonConditions.UndergroundBiome.Hallow.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Hallow_EnvironmentIcon>())];
}

public class Marble_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Marble;
	public override Condition Applies() => Condition.InMarble;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Granite_EnvironmentIcon>())];
}

public class CorruptIce_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CorruptIce;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CorruptIce", () =>
		Condition.InCorrupt.IsMet() && Condition.InSnow.IsMet());
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<UndergroundCorruption_EnvironmentIcon>())];
}

public class HallowIce_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => HallowIce;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.HallowIce", () =>
		Condition.InHallow.IsMet() && Condition.InSnow.IsMet());
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<UndergroundHallow_EnvironmentIcon>())];
}

public class CrimsonIce_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CrimsonIce;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CrimsonIce", () =>
		Condition.InCrimson.IsMet() && Condition.InSnow.IsMet());
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<UndergroundCrimson_EnvironmentIcon>())];
}

public class Sky_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Sky;
	public override Condition Applies() => Condition.InSkyHeight;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<UnderworldEnvironmentIcon>())];
}

public class NebulaPillar_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => NebulaPillar;
	public override Condition Applies() => Condition.InTowerNebula;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<FrostLegion_EnvironmentIcon>())];
}

public class SolarPillar_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => SolarPillar;
	public override Condition Applies() => Condition.InTowerSolar;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<NebulaPillar_EnvironmentIcon>())];
}

public class Vortex_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => VortexPillar;
	public override Condition Applies() => Condition.InTowerVortex;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<SolarPillar_EnvironmentIcon>())];
}

public class Stardust_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => StardustPillar;
	public override Condition Applies() => Condition.InTowerStardust;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Vortex_EnvironmentIcon>())];
}
#endregion Biomes

#region Times
public class DayTime_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => DayTime;
	public override Condition Applies() => Condition.TimeDay;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<SurfaceEnvironmentIcon>())];
}

public class NightTime_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => NightTime;
	public override Condition Applies() => Condition.TimeNight;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Rain_EnvironmentIcon>())];
}
#endregion Times

#region Invasions
public class Goblins_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Goblins;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Goblins", 
		CommonConditions.Events.GoblinArmy.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Temple_EnvironmentIcon>())];
}

public class Pirates_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Pirates;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Pirates",
		CommonConditions.Events.PirateInvasion.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<OldOnesArmy_EnvironmentIcon>())];
}

public class Martian_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Martian;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Martian",
		CommonConditions.Events.MartianMadness.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Pirates_EnvironmentIcon>())];
}

public class OldOnesArmy_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => OldOnesArmy;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.OldOnesArmy",
		CommonConditions.Events.DD2Event.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Goblins_EnvironmentIcon>())];
}

public class PumpkinMoon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => PumpkinMoon;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.PumpkinMoon",
		CommonConditions.Events.PumpkinMoon.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Eclipse_EnvironmentIcon>())];
}

public class FrostMoon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => FrostMoon;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.FrostMoon",
		CommonConditions.Events.FrostMoon.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<PumpkinMoon_EnvironmentIcon>())];
}

public class FrostLegion_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => FrostLegion;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.FrostLegion",
		CommonConditions.Events.FrostLegion.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Christmas_EnvironmentIcon>())];
}
#endregion Invasions

#region Events
public class SlimeRain_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => SlimeRain;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.SlimeRain",
		() => Main.slimeRain); // not used in vanilla
	public override IEnumerable<Position>? GetConstraints() => [
		new After(ModContent.GetInstance<Christmas_EnvironmentIcon>()),
		new After(ModContent.GetInstance<FrostLegion_EnvironmentIcon>()),
	];
}

public class WindyDay_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => WindyDay;
	public override Condition Applies() => Condition.HappyWindyDay;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Party_EnvironmentIcon>())];
}

public class BloodMoon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => BloodMoon;
	public override Condition Applies() => Condition.BloodMoon;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<NightTime_EnvironmentIcon>())];
}

public class Halloween_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Halloween;
	public override Condition Applies() => Condition.Halloween;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<FrostMoon_EnvironmentIcon>())];
}

public class Rain_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Events.Rain;
	public override Condition Applies() => Condition.InRain;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<WindyDay_EnvironmentIcon>())];
}

public class Christmas_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Christmas;
	public override Condition Applies() => Condition.Christmas;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Halloween_EnvironmentIcon>())];
}

public class Eclipse_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Eclipse;
	public override Condition Applies() => Condition.Eclipse;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<Martian_EnvironmentIcon>())];
}

public class Party_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Party;
	public override Condition Applies() => Condition.BirthdayParty;
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<DayTime_EnvironmentIcon>())];
}

public class Blizzard_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Blizzard;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Blizzard",
		CommonConditions.Weather.Blizzard.IsActive); // hidden in vanilla
	public override IEnumerable<Position>? GetConstraints() => 
		[new After(ModContent.GetInstance<WindyDay_EnvironmentIcon>())]; // based on order in spritesheet
}

public class Sandstorm_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Events.Sandstorm;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Sandstorm",
		CommonConditions.Weather.Sandstorm.IsActive);
	public override IEnumerable<Position>? GetConstraints() =>
		[new After(ModContent.GetInstance<UndergroundDesert_EnvironmentIcon>())];
}
#endregion Events

public abstract class BestiaryEnvironmentIcon : ModEnvironmentIcon
{
	protected abstract IFilterInfoProvider InfoProvider { get; }

	public override LocalizedText DisplayName => Language.GetText(InfoProvider.GetDisplayNameKey());
	public override LocalizedText Description => Applies().Description;
	public override UIElement GetIconElement() => InfoProvider.GetFilterImage();
}

public abstract class ModBiomeEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected abstract ModBiome Biome { get; }
	protected override IFilterInfoProvider InfoProvider => Biome.ModBiomeBestiaryInfoElement;

	public bool IsBiomeActive() => Biome.IsBiomeActive(Main.LocalPlayer);
}
