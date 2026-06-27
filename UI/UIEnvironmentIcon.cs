using EnvironmentIcons.API;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace EnvironmentIcons.UI;
public class UIEnvironmentIcon : UIElement
{
	public int IconType { get; private set; }
	public bool ShouldBeActive { get; set; }

	public UIEnvironmentIcon(int iconType)
	{
		// fixes blurry textures
		OverrideSamplerState = SamplerState.PointClamp;

		IconType = iconType;
		var element = EnvironmentIconLoader.GetIconElement(IconType);
		element.Width = new() { Percent = 1f };
		element.Height = new() { Percent = 1f };
		Append(element);
	}

	public override void Update(GameTime gameTime)
	{
		ShouldBeActive = EnvironmentIconLoader.IsIconConditionMet(IconType);

		base.Update(gameTime);
	}

    public override void LeftClick(UIMouseEvent evt)
    {
        base.LeftClick(evt);
    }

	public override void Draw(SpriteBatch spriteBatch)
	{
		if (ShouldBeActive)
			base.Draw(spriteBatch);
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		base.DrawSelf(spriteBatch);

		if (IsMouseHovering)
		{
			var displayText = EnvironmentIconLoader.GetIconTooltip(IconType);
            UICommon.TooltipMouseText(displayText);
        }
	}

	protected override void DrawChildren(SpriteBatch spriteBatch)
	{
		base.DrawChildren(spriteBatch);
	}
}
