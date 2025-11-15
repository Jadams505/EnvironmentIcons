using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.Bestiary;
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
		//Main.NewText($"Crimson: {Condition.InCrimson.IsMet()}");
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
	public override Condition AppliesToEnvironment() => new Condition("Conditions.InUndergroundJungle",
		() => Condition.InJungle.IsMet() && Condition.InRockLayerHeight.IsMet()); // TODO: is this true?
}

public class UnderworldEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected override IFilterInfoProvider InfoProvider => TheUnderworld;
	public override Condition AppliesToEnvironment()
	{
		//Main.NewText($"Underworld: {Condition.InUnderworld.IsMet()}");
		return Condition.InUnderworld;
	}
}

public abstract class BestiaryEnvironmentIcon : ModEnvironmentIcon
{
	protected abstract IFilterInfoProvider InfoProvider { get; }

	public override LocalizedText DisplayName => Language.GetText(InfoProvider.GetDisplayNameKey());
	public override UIElement GetIconElement() => InfoProvider.GetFilterImage();
}
