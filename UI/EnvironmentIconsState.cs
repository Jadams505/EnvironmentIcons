using Microsoft.Xna.Framework;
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
		};
		Container.Append(Icons);

		for (int i = 0; i < 3; ++i)
		{
			var icon = new UIText($"I{i}");
			Icons.Add(icon);
		}
	}

	public override void Update(GameTime gameTime)
	{
		base.Update(gameTime);

		if (Main.GameUpdateCount % 300 == 0)
		{
			Icons!.Clear();
			int max = Main.rand.Next(5, 50);
			for (int i = 1; i < max; ++i)
			{
				var text = TextureAssets.Buff[i];
				var icon = new UIImage(text);
				Icons.Add(icon);
			}
		}
	}
}
