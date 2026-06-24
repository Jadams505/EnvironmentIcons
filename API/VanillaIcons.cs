using Humanizer;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events;
using Events = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Invasions;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;
using EnvironmentIcons.Util;
using Terraria.GameContent.RGB;

namespace EnvironmentIcons.API;

#region Biomes
public class CrimsonEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheCrimson;

	public override Condition AppliesToEnvironment()
	{
		return Condition.InCrimson;
	}
}

public class CorruptionEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheCorruption;

	public override Condition AppliesToEnvironment() => Condition.InCorrupt;
}

public class SurfaceEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Surface;
	public override Condition AppliesToEnvironment() => new("Conditions.InForest", () => Main.LocalPlayer.ZoneForest);
}

public class GraveyardEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Graveyard;
	public override Condition AppliesToEnvironment() => Condition.InGraveyard;
}

public class UndergroundJungleEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundJungle;

	public override Condition AppliesToEnvironment() => new("Conditions.InUndergroundJungle", () =>
		Condition.InJungle.IsMet() && Condition.InRockLayerHeight.IsMet()); // TODO: is this true?
}

public class UnderworldEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheUnderworld;
	public override Condition AppliesToEnvironment()
	{
		return Condition.InUnderworld;
	}
}

public class Dungeon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheDungeon;
	public override Condition AppliesToEnvironment() => Condition.InDungeon;
}

public class Underground_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Underground;
	public override Condition AppliesToEnvironment() => Condition.InDirtLayerHeight;
}

public class Hallow_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheHallow;
	public override Condition AppliesToEnvironment() => Condition.InHallow;
}

public class UndergroundMushroom_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundMushroom;
	public override Condition AppliesToEnvironment() => new("Conditions.InUndergroundMushroom", () => 
		Main.LocalPlayer.ZoneGlowshroom && Condition.InRockLayerHeight.IsMet()); // TODO: check
}

public class Jungle_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Jungle;
	public override Condition AppliesToEnvironment() => Condition.InJungle;
}

public class Caverns_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Caverns;
	public override Condition AppliesToEnvironment() => Condition.InRockLayerHeight;
}

public class UndergroundSnow_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundSnow;
	public override Condition AppliesToEnvironment() => new("Conditions.InUndergroundSnow", () =>
		Condition.InSnow.IsMet() && Condition.InRockLayerHeight.IsMet()); // TODO: check
}

public class Ocean_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Ocean;
	public override Condition AppliesToEnvironment() => Condition.InBeach;
}

public class SurfaceMushroom_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => SurfaceMushroom;
	public override Condition AppliesToEnvironment() => new("Conditions.Glowshroom", () =>
		Main.LocalPlayer.ZoneGlowshroom && Main.LocalPlayer.ZoneOverworldHeight);
}

public class UndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => UndergroundDesert;
	public override Condition AppliesToEnvironment() => Condition.InUndergroundDesert;
}

public class Snow_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Snow;
	public override Condition AppliesToEnvironment() => Condition.InSnow;
}

public class Desert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Desert;
	public override Condition AppliesToEnvironment() => Condition.InDesert;
}

public class Meteor_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Meteor;
	public override Condition AppliesToEnvironment() => Condition.InMeteor;
}

public class Oasis_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Oasis;
	public override Condition AppliesToEnvironment() => new(LocalizedText.Empty, () => false); // Unused in vanilla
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
	public override Condition AppliesToEnvironment() => new("Conditions.SpiderNest", 
		() => ZoneSpiderNest(Main.LocalPlayer));
}

public class Temple_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheTemple;
	public override Condition AppliesToEnvironment() => Condition.InLihzhardTemple;
}

public class CorruptUndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CorruptUndergroundDesert;
	public override Condition AppliesToEnvironment() => new("Conditions.CorruptUndergroundDesert", () => 
		Condition.InUndergroundDesert.IsMet() && Condition.InCorrupt.IsMet());
}

public class CrimsonUndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CrimsonUndergroundDesert;
	public override Condition AppliesToEnvironment() => new("Conditions.CrimsonUndergroundDesert", () =>
		Condition.InUndergroundDesert.IsMet() && Condition.InCrimson.IsMet());
}

public class HallowUndergroundDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => HallowUndergroundDesert;
	public override Condition AppliesToEnvironment() => new("Conditions.HallowUndergroundDesert", () =>
		Condition.InUndergroundDesert.IsMet() && Condition.InHallow.IsMet());
}

public class CorruptDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CorruptDesert;
	public override Condition AppliesToEnvironment() => new("Conditions.CorruptDesert", () =>
		Condition.InDesert.IsMet() && Condition.InCorrupt.IsMet());
}

public class CrimsonDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CrimsonDesert;
	public override Condition AppliesToEnvironment() => new("Conditions.CrimsonDesert", () =>
		Condition.InDesert.IsMet() && Condition.InCrimson.IsMet());
}

public class HallowDesert_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => HallowDesert;
	public override Condition AppliesToEnvironment() => new("Conditions.HallowDesert", () =>
		Condition.InDesert.IsMet() && Condition.InHallow.IsMet());
}

public class Granite_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Granite;
	public override Condition AppliesToEnvironment() => Condition.InGranite;
}

public class Marble_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Marble;
	public override Condition AppliesToEnvironment() => Condition.InMarble;
}

public class CorruptIce_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CorruptIce;
	public override Condition AppliesToEnvironment() => new("Conditions.CorruptIce", () =>
		Condition.InCorrupt.IsMet() && Condition.InSnow.IsMet());
}

public class HallowIce_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => HallowIce;
	public override Condition AppliesToEnvironment() => new("Conditions.HallowIce", () =>
		Condition.InHallow.IsMet() && Condition.InSnow.IsMet());
}

public class CrimsonIce_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => CrimsonIce;
	public override Condition AppliesToEnvironment() => new("Conditions.CrimsonIce", () =>
		Condition.InCrimson.IsMet() && Condition.InSnow.IsMet());
}

public class Sky_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Sky;
	public override Condition AppliesToEnvironment() => Condition.InSkyHeight;
}

public class NebulaPillar_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => NebulaPillar;
	public override Condition AppliesToEnvironment() => Condition.InTowerNebula;
}

public class SolarPillar_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => SolarPillar;
	public override Condition AppliesToEnvironment() => Condition.InTowerSolar;
}

public class Vortex_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => VortexPillar;
	public override Condition AppliesToEnvironment() => Condition.InTowerVortex;
}

public class Stardust_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => StardustPillar;
	public override Condition AppliesToEnvironment() => Condition.InTowerStardust;
}
#endregion Biomes

#region Times
public class DayTime_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => DayTime;
	public override Condition AppliesToEnvironment() => Condition.TimeDay;
}

public class NightTime_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => NightTime;
	public override Condition AppliesToEnvironment() => Condition.TimeNight;
}
#endregion Times

#region Invasions
public class Goblins_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Goblins;
	public override Condition AppliesToEnvironment() => new("Conditions.Goblins", 
		() => Main.invasionType == InvasionID.GoblinArmy);
}

public class Pirates_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Pirates;
	public override Condition AppliesToEnvironment() => new("Conditions.Pirates",
		() => Main.invasionType == InvasionID.PirateInvasion);
}

public class Martian_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Martian;
	public override Condition AppliesToEnvironment() => new("Conditions.Martian",
		() => Main.invasionType == InvasionID.MartianMadness);
}

public class OldOnesArmy_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => OldOnesArmy;
	public override Condition AppliesToEnvironment() => new("Conditions.OldOnesArmy",
		() => DD2Event.Ongoing && Main.LocalPlayer.ZoneOldOneArmy);
}

public class PumpkinMoon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => PumpkinMoon;
	public override Condition AppliesToEnvironment() => new("Conditions.PumpkinMoon",
		() => (Condition.InOverworldHeight.IsMet() || Condition.InSkyHeight.IsMet()) && !Main.dayTime && Main.pumpkinMoon);
}

public class FrostMoon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => FrostMoon;
	public override Condition AppliesToEnvironment() => new("Conditions.FrostMoon",
		() => (Condition.InOverworldHeight.IsMet() || Condition.InSkyHeight.IsMet()) && !Main.dayTime && Main.snowMoon);
}

public class FrostLegion_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => FrostLegion;
	public override Condition AppliesToEnvironment() => new("Conditions.FrostLegion",
		() => Main.invasionType == InvasionID.SnowLegion);
}
#endregion Invasions

#region Events
public class SlimeRain_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => SlimeRain;
	public override Condition AppliesToEnvironment() => new("Conditions.SlimeRain",
		() => Main.slimeRain);
}

public class WindyDay_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => WindyDay;
	public override Condition AppliesToEnvironment() => Condition.HappyWindyDay;
}

public class BloodMoon_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => BloodMoon;
	public override Condition AppliesToEnvironment() => Condition.BloodMoon;
}

public class Halloween_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Halloween;
	public override Condition AppliesToEnvironment() => Condition.Halloween;
}

public class Rain_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Events.Rain;
	public override Condition AppliesToEnvironment() => Condition.InRain;
}

public class Christmas_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Christmas;
	public override Condition AppliesToEnvironment() => Condition.Christmas;
}

public class Eclipse_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Eclipse;
	public override Condition AppliesToEnvironment() => Condition.Eclipse;
}

public class Party_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Party;
	public override Condition AppliesToEnvironment() => Condition.BirthdayParty;
}

public class Blizzard_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Blizzard;
	public override Condition AppliesToEnvironment() => new("Conditions.Blizzard", () =>
		Condition.InRain.IsMet() && Condition.InSnow.IsMet());
}

public class Sandstorm_EnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => Events.Sandstorm;
	public override Condition AppliesToEnvironment() => new("Conditions.Sandstorm",
		CommonConditions.Weather.Sandstorm.IsActive);
}
#endregion Events

public abstract class BestiaryEnvironmentIcon : ModEnvironmentIcon
{
	protected abstract IFilterInfoProvider InfoProvider { get; }

	public override LocalizedText DisplayName => Language.GetText(InfoProvider.GetDisplayNameKey());
	public override UIElement GetIconElement() => InfoProvider.GetFilterImage();
    public override IEnumerable<int> GetNpcs()
    {
		return TooltipUtil.GetBestiaryEntriesWithMatchingFilter(InfoProvider)
			.Select(e => e.NpcId);
    }
}
