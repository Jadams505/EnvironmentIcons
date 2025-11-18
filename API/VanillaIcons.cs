using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using static Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;

namespace EnvironmentIcons.API;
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
		Main.LocalPlayer.ZoneGlowshroom); // TODO: add surface?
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

public abstract class BestiaryEnvironmentIcon : ModEnvironmentIcon
{
	protected abstract IFilterInfoProvider InfoProvider { get; }

	public override LocalizedText DisplayName => Language.GetText(InfoProvider.GetDisplayNameKey());
	public override UIElement GetIconElement() => InfoProvider.GetFilterImage();
}
