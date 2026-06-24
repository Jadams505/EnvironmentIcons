using EnvironmentIcons.API;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using rail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.UI.Elements;
using Terraria.UI;

namespace EnvironmentIcons.UI;
public class UIIconGrid : UIElement
{
	public UIGrid? Grid { get; private set; }

	public UIIconGrid()
	{
		Grid = new()
		{
			Width = { Percent = 1f },
			Height = { Percent = 1f },
			ManualSortMethod = e => { }
		};
		Append(Grid);
	}

	public override void OnInitialize()
	{
		foreach (var icon in EnvironmentIconLoader.icons)
		{
			var uiIcon = new UIEnvironmentIcon(icon)
			{
				Width = { Pixels = 30 },
				Height = { Pixels = 30 },
			};
			Grid!.Add(uiIcon);
		}
	}

	public override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		if (EnvironmentIconsState.Tick >= 10)
		{
			EnvironmentIconsState.Tick = 0;
			var icons = EnvironmentIconLoader.icons;
			//Grid!.Clear();
			//foreach (var icon in icons.Where(icon => icon.AppliesToEnvironment().IsMet()))
			//{
			//	var uiIcon = new UIEnvironmentIcon(icon)
			//	{
			//		Width = { Pixels = 30 },
			//		Height = { Pixels = 30 },
			//	};
			//	Grid.Add(uiIcon);
			//}

			/*
			foreach (var icon in icons)
			{
				var uiIcon = new UIEnvironmentIcon(icon)
				{
					Width = { Pixels = 30 },
					Height = { Pixels = 30 },
				};
				Grid.Add(uiIcon);
			}
			*/

			foreach (var icon in Grid._items)
			{
				if (icon is UIEnvironmentIcon uiEnvIcon)
				{
					// check whether applies and change size accordingly
					if (uiEnvIcon.ShouldBeActive)
					{
						uiEnvIcon.Width = new(pixels: 30f, 0f);
						uiEnvIcon.Height = new(pixels: 30f, 0f);
					}
					else
					{
						uiEnvIcon.Width = new(pixels: 0f, 0f);
						uiEnvIcon.Height = new(pixels: 0f, 0f);
					}
				}
			}
		}
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		base.DrawSelf(spriteBatch);
	}

	protected override void DrawChildren(SpriteBatch spriteBatch)
	{
		base.DrawChildren(spriteBatch);
	}
}
