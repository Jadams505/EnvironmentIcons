using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events;
using Events = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Invasions;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;
using Terraria.GameContent.RGB;

namespace EnvironmentIcons.API;

#region Biomes
public class CrimsonEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheCrimson;

	public override Condition Applies()
	{
		return Condition.InCrimson;
	}
}

public class CorruptionEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheCorruption;

	public override Condition Applies() => Condition.InCorrupt;
}

public class SurfaceEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Surface;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.InForest", () => Main.LocalPlayer.ZoneForest);
}

public class GraveyardEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Graveyard;
	public override Condition Applies() => Condition.InGraveyard;
}

public class UndergroundJungleEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundJungle;

	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.InUndergroundJungle",
		CommonConditions.UndergroundBiome.Jungle.IsActive);
}

public class UnderworldEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheUnderworld;
	public override Condition Applies()
	{
		return Condition.InUnderworld;
	}
}

public class Dungeon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheDungeon;
	public override Condition Applies() => Condition.InDungeon;
}

public class Underground_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Underground;
	public override Condition Applies() => Condition.InDirtLayerHeight;
}

public class Hallow_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheHallow;
	public override Condition Applies() => Condition.InHallow;
}

public class UndergroundMushroom_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundMushroom;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.InUndergroundMushroom",
		CommonConditions.UndergroundBiome.Mushroom.IsActive);
}

public class Jungle_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Jungle;
	public override Condition Applies() => Condition.InJungle;
}

public class Caverns_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Caverns;
	public override Condition Applies() => Condition.InRockLayerHeight;
}

public class UndergroundSnow_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundSnow;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.InUndergroundSnow",
		CommonConditions.UndergroundBiome.Ice.IsActive); // TODO: check
}

public class Ocean_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Ocean;
	public override Condition Applies() => Condition.InBeach;
}

public class SurfaceMushroom_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => SurfaceMushroom;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Glowshroom",
		CommonConditions.SurfaceBiome.Mushroom.IsActive);
}

public class UndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundDesert;
	public override Condition Applies() => Condition.InUndergroundDesert;
}

public class Snow_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Snow;
	public override Condition Applies() => Condition.InSnow;
}

public class Desert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Desert;
	public override Condition Applies() => Condition.InDesert;
}

public class Meteor_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Meteor;
	public override Condition Applies() => Condition.InMeteor;
}

public class Oasis_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Oasis;
	public override Condition Applies() => new(LocalizedText.Empty, () => false); // Unused in vanilla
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
}

public class Temple_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheTemple;
	public override Condition Applies() => Condition.InLihzhardTemple;
}

public class CorruptUndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CorruptUndergroundDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CorruptUndergroundDesert",
		CommonConditions.UndergroundBiome.CorruptDesert.IsActive);
}

public class CrimsonUndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CrimsonUndergroundDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CrimsonUndergroundDesert",
		CommonConditions.UndergroundBiome.CrimsonDesert.IsActive);
}

public class HallowUndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => HallowUndergroundDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.HallowUndergroundDesert",
		CommonConditions.UndergroundBiome.HallowDesert.IsActive);
}

public class CorruptDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CorruptDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CorruptDesert", () =>
		Condition.InDesert.IsMet() && Condition.InCorrupt.IsMet());
}

public class CrimsonDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CrimsonDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CrimsonDesert", () =>
		Condition.InDesert.IsMet() && Condition.InCrimson.IsMet());
}

public class HallowDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => HallowDesert;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.HallowDesert", () =>
		Condition.InDesert.IsMet() && Condition.InHallow.IsMet());
}

public class Granite_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Granite;
	public override Condition Applies() => Condition.InGranite;
}

public class Marble_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Marble;
	public override Condition Applies() => Condition.InMarble;
}

public class CorruptIce_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CorruptIce;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CorruptIce", () =>
		Condition.InCorrupt.IsMet() && Condition.InSnow.IsMet());
}

public class HallowIce_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => HallowIce;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.HallowIce", () =>
		Condition.InHallow.IsMet() && Condition.InSnow.IsMet());
}

public class CrimsonIce_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CrimsonIce;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.CrimsonIce", () =>
		Condition.InCrimson.IsMet() && Condition.InSnow.IsMet());
}

public class Sky_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Sky;
	public override Condition Applies() => Condition.InSkyHeight;
}

public class NebulaPillar_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => NebulaPillar;
	public override Condition Applies() => Condition.InTowerNebula;
}

public class SolarPillar_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => SolarPillar;
	public override Condition Applies() => Condition.InTowerSolar;
}

public class Vortex_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => VortexPillar;
	public override Condition Applies() => Condition.InTowerVortex;
}

public class Stardust_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => StardustPillar;
	public override Condition Applies() => Condition.InTowerStardust;
}
#endregion Biomes

#region Times
public class DayTime_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => DayTime;
	public override Condition Applies() => Condition.TimeDay;
}

public class NightTime_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => NightTime;
	public override Condition Applies() => Condition.TimeNight;
}
#endregion Times

#region Invasions
public class Goblins_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Goblins;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Goblins", 
		CommonConditions.Events.GoblinArmy.IsActive);
}

public class Pirates_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Pirates;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Pirates",
		CommonConditions.Events.PirateInvasion.IsActive);
}

public class Martian_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Martian;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Martian",
		CommonConditions.Events.MartianMadness.IsActive);
}

public class OldOnesArmy_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => OldOnesArmy;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.OldOnesArmy",
		CommonConditions.Events.DD2Event.IsActive);
}

public class PumpkinMoon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => PumpkinMoon;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.PumpkinMoon",
		CommonConditions.Events.PumpkinMoon.IsActive);
}

public class FrostMoon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => FrostMoon;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.FrostMoon",
		CommonConditions.Events.FrostMoon.IsActive);
}

public class FrostLegion_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => FrostLegion;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.FrostLegion",
		CommonConditions.Events.FrostLegion.IsActive);
}
#endregion Invasions

#region Events
public class SlimeRain_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => SlimeRain;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.SlimeRain",
		() => Main.slimeRain);
}

public class WindyDay_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => WindyDay;
	public override Condition Applies() => Condition.HappyWindyDay;
}

public class BloodMoon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => BloodMoon;
	public override Condition Applies() => Condition.BloodMoon;
}

public class Halloween_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Halloween;
	public override Condition Applies() => Condition.Halloween;
}

public class Rain_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Events.Rain;
	public override Condition Applies() => Condition.InRain;
}

public class Christmas_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Christmas;
	public override Condition Applies() => Condition.Christmas;
}

public class Eclipse_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Eclipse;
	public override Condition Applies() => Condition.Eclipse;
}

public class Party_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Party;
	public override Condition Applies() => Condition.BirthdayParty;
}

public class Blizzard_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Blizzard;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Blizzard",
		CommonConditions.Weather.Blizzard.IsActive);
}

public class Sandstorm_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Events.Sandstorm;
	public override Condition Applies() => new($"{EnvironmentIcons.ConditionLocalizationPath}.Sandstorm",
		CommonConditions.Weather.Sandstorm.IsActive);
}
#endregion Events

public abstract class BestiaryEnvironmentIcon : ModEnvironmentIcon
{
	protected abstract IFilterInfoProvider InfoProvider { get; }

	public override LocalizedText DisplayName => Language.GetText(InfoProvider.GetDisplayNameKey());
    public override LocalizedText Description => Applies().Description;
	public override UIElement GetIconElement() => InfoProvider.GetFilterImage();
}
