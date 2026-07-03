using Microsoft.Xna.Framework;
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
	/// The translations for the description of this icon. <para/>
	/// By default uses the description returned by <see cref="Applies"/>.
	/// </summary>
	public virtual LocalizedText Description => Applies().Description;

	/// <summary>
	/// The UIElement that gets displayed for this icon.
	/// <para/> Vanilla icons use <see cref="UIImageFramed"/>.
	/// <para/> Note: This element will be set to 30x30 pixels in size when displayed on the UI.
	/// </summary>
	public virtual UIElement GetIconElement()
	{
		var asset = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Tags_Shadow");
		return new UIImageFramed(asset, new Rectangle(0, 120, 30, 30));
	}

	/// <summary>
	/// Use this to configure when the icon should be seen in the UI.
	/// </summary>
	/// <returns></returns>
	public virtual Condition Applies() => new(LocalizedText.Empty, () => true);

	/// <summary>
	/// By default icons are sorted in load order.<br/>
	/// This hook allows you to sort this icon before/after other icons.<br/>
	/// Example:
	/// <para>
	/// <c>yield return new After(ModContent.GetInstance&lt;Corruption_EnvironmentIcon&gt;());</c>
	/// </para>
	/// By default, this hook returns <c>[]</c>, which indicates that this icon has no ordering constraints.
	/// </summary>
	public virtual IEnumerable<Position> GetConstraints() => [];

	#region Sort Positions

	public abstract class Position;

	public sealed class Before : Position
	{
		public ModEnvironmentIcon Icon { get; }

		public Before(ModEnvironmentIcon icon)
		{
			Icon = icon;
		}
	}

	public sealed class After : Position
	{
		public ModEnvironmentIcon Icon { get; }

		public After(ModEnvironmentIcon icon)
		{
			Icon = icon;
		}
	}

	#endregion
}
