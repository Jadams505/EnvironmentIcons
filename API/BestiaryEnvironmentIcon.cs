using Terraria.GameContent.Bestiary;
using Terraria.Localization;
using Terraria.UI;

namespace EnvironmentIcons.API;

public abstract class BestiaryEnvironmentIcon : ModEnvironmentIcon
{
	protected abstract IFilterInfoProvider InfoProvider { get; }

	public override LocalizedText DisplayName => Language.GetText(InfoProvider.GetDisplayNameKey());
	public override LocalizedText Description => Applies().Description;
	public override UIElement GetIconElement() => InfoProvider.GetFilterImage();
}