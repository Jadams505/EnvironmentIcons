using EnvironmentIcons.API;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.UI;

namespace EnvironmentIcons.UI;
public class UIEnvironmentIcon : UIElement
{
	private readonly ModEnvironmentIcon _iconInfo;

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

	public override void OnInitialize()
	{
		
	}

	public override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		if (IsMouseHovering)
		{
			string textValue = _iconInfo.DisplayName.Value;
			Main.instance.MouseText(textValue, 0, 0);
		}
	}

	public override void Draw(SpriteBatch spriteBatch)
	{
		if (ShouldBeActive)
			base.Draw(spriteBatch);
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		base.DrawSelf(spriteBatch);
	}

	public bool ShouldBeActive => _iconInfo.AppliesToEnvironment().IsMet();

	protected override void DrawChildren(SpriteBatch spriteBatch)
	{
		base.DrawChildren(spriteBatch);
	}
}
