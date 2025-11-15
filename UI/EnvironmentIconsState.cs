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
			MinWidth = { Pixels = 40 },
			MinHeight = { Pixels = 40 },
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
			
		base.Update(gameTime);
		Tick++;

		if (EnvironmentIconsState.Tick >= 10)
		{
			EnvironmentIconsState.Tick = 0;
			var icons = EnvironmentIconLoader.icons;
			//Icons!.Clear();
			//foreach (var icon in icons.Where(icon => icon.AppliesToEnvironment().IsMet()))
			//{
			//	var uiIcon = new UIEnvironmentIcon(icon)
			//	{
			//		Width = { Pixels = 30 },
			//		Height = { Pixels = 30 },
			//	};
			//	Icons.Add(uiIcon);
			//}

			foreach (var icon in Icons._items)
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

			//for (int i = 0; i < 10; ++i)
			//{
			//	Icons.Add(new UIText($"{i}"));
			//}
		}
	}
}
