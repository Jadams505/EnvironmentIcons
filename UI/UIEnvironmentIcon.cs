using EnvironmentIcons.API;
using EnvironmentIcons.ChatTags;
using EnvironmentIcons.Util;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace EnvironmentIcons.UI;
public class UIEnvironmentIcon : UIElement
{
	private readonly ModEnvironmentIcon _iconInfo;
	public bool ShouldBeActive { get; set; }
	
	/// <summary>
	/// When a icon is selected it displays its tooltip
	/// </summary>
	public bool Selected { get; set; }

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

	public virtual void Clear()
	{
		ShouldBeActive = false;
		Selected = false;
	}

	public override void Update(GameTime gameTime)
	{
		ShouldBeActive = _iconInfo.AppliesToEnvironment().IsMet();

		if (!ShouldBeActive)
			Selected = false;

		base.Update(gameTime);
	}

    public override void LeftClick(UIMouseEvent evt)
    {
		Selected = !Selected;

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

		if (Selected)
		{
			string textValue = _iconInfo.DisplayName.Value;
			string tooltip = EnvironmentIconLoader.GetTooltip(_iconInfo.Type);
			UICommon.TooltipMouseText(textValue + "\n" + tooltip);
		}

		if (IsMouseHovering && !Selected)
		{
			string textValue = _iconInfo.DisplayName.Value;
			UICommon.TooltipMouseText(textValue);
		}
	}

	protected override void DrawChildren(SpriteBatch spriteBatch)
	{
		base.DrawChildren(spriteBatch);
	}
}
