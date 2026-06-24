using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace EnvironmentIcons.API;
public abstract class ModEnvironmentIcon : ModType, ILocalizedModType
{
	public int Type { get; internal set; }

	protected sealed override void Register()
	{
		ModTypeLookup<ModEnvironmentIcon>.Register(this);
		Type = EnvironmentIconLoader.Add(this);
	}

	public sealed override void SetupContent() => SetStaticDefaults();

	public string LocalizationCategory => "EnvironmentIcons";

	/// <summary>
	/// The translations for the display name of this icon.
	/// </summary>
	public virtual LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), PrettyPrintName);

	/// <summary>
	/// The translations for the description of this icon.
	/// </summary>
	public virtual LocalizedText Description => this.GetLocalization(nameof(Description), () => "");

	public virtual UIElement GetIconElement()
	{
		var asset = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Tags_Shadow");
		return new UIImage(asset);
	}

	public virtual IEnumerable<int> GetNpcs()
	{
		return [];
	}

	public virtual string Tooltip()
	{
		var applies = AppliesToEnvironment();
		return applies.Description.Value;
	}

	public virtual Condition AppliesToEnvironment() => new(LocalizedText.Empty, () => false);
}
