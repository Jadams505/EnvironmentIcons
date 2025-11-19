using EnvironmentIcons.API;
using Microsoft.Xna.Framework;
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
			MinWidth = { Pixels = PaddingLeft + 30 + PaddingRight },
			MinHeight = { Pixels = PaddingTop + 30 + PaddingBottom },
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
		base.Update(gameTime);
	}
}
