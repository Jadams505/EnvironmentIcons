using EnvironmentIcons.Content;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ModLoader;

namespace EnvironmentIcons.API;

public abstract class ModBiomeEnvironmentIcon : BestiaryEnvironmentIcon
{
	protected abstract ModBiome Biome { get; }
	protected override IFilterInfoProvider InfoProvider => Biome.ModBiomeBestiaryInfoElement;
	public bool IsBiomeActive() => Biome.IsBiomeActive(Main.LocalPlayer);
}