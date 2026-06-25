using EnvironmentIcons.API;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace EnvironmentIcons.UI;
public class UIEnvironmentIcon : UIElement
{
	private readonly ModEnvironmentIcon _iconInfo;
	public bool ShouldBeActive { get; set; }

	public UIEnvironmentIcon(ModEnvironmentIcon icon)
	{
		// fixes blurry textures
		OverrideSamplerState = SamplerState.PointClamp;

		_iconInfo = icon;
		var element = _iconInfo.GetIconElement();
		element.Width = new() { Percent = 1f };
		element.Height = new() { Percent = 1f };
		Append(element);
	}

	public override void Update(GameTime gameTime)
	{
		ShouldBeActive = _iconInfo.AppliesToEnvironment().IsMet();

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
			string textValue = _iconInfo.DisplayName.Value;
            string tooltip = EnvironmentIconLoader.GetDescription(_iconInfo.Type);
            UICommon.TooltipMouseText(textValue + "\n" + tooltip);
        }
	}

	protected override void DrawChildren(SpriteBatch spriteBatch)
	{
		base.DrawChildren(spriteBatch);
	}
}
