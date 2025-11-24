using EnvironmentIcons.API;
using EnvironmentIcons.Config;
using Microsoft.Xna.Framework;
using System;
using System.Diagnostics;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader.UI.Elements;
using Terraria.UI;

namespace EnvironmentIcons.UI;
public class EnvironmentIconsState : UIState
{
	public UIDraggableContainer? Container { get; private set; }
	public UIGrid? Icons { get; private set; }
	public static int Tick { get; internal set; } = 0;

	public override void OnInitialize()
	{
		Container = new()
		{
			Top = { Percent = 0.5f },
			Left = { Percent = 0.5f },
			Width = { Percent = 0.1f },
			Height = { Percent = 0.1f },
			MinWidth = { Pixels = 24 + 30 },
			MinHeight = { Pixels = 24 + 30 },
		};
		Append(Container);

		Icons = new()
		{
			Width = { Percent = 1f },
			Height = { Percent = 1f },
			ListPadding = 0,
		};
		Container.Append(Icons);

		foreach (var icon in EnvironmentIconLoader.icons)
		{
			Icons.Add(new UIEnvironmentIcon(icon));
		}
	}

	public override void Update(GameTime gameTime)
	{
		Debug.Assert(Container is not null);

		Tick++;

		if (Tick >= 10)
		{
			Tick = 0;
			var icons = EnvironmentIconLoader.icons;

			foreach (var icon in Icons!._items)
			{
				if (icon is not UIEnvironmentIcon envIcon) continue;

				if (envIcon.ShouldBeActive)
				{
					envIcon.Width.Set(30, 0);
					envIcon.Height.Set(30, 0);
				}
				else
				{
					envIcon.Width.Set(0, 0);
					envIcon.Height.Set(0, 0);
				}
			}
		}

		var config = ClientConfig.Instance;
		Container.ApplyConfigSettings(config);
		Container.MinWidth.Pixels = config.PanelOptions.Padding.Left + 30 + config.PanelOptions.Padding.Right;
		Container.MinHeight.Pixels = config.PanelOptions.Padding.Top + 30 + config.PanelOptions.Padding.Bottom;

		var dims = GetDimensions();
		var percentY = 30 / dims.Height;
		var percentX = 30 / dims.Width;

		var containerDims = Container.GetDimensions();

		var factorX = Container.Width.Percent / percentX;
		var factorY = Container.Height.Percent / percentY;

		Container.ResizeFactor = new(percentX, percentY);

		//Container.Width.Percent = (int)Math.Ceiling(factorX) * percentX;
		//Container.Height.Percent = (int)Math.Ceiling(factorY) * percentY;


		base.Update(gameTime);
	}
}
