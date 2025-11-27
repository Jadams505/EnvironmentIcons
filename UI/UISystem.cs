using EnvironmentIcons.Config;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace EnvironmentIcons.UI;
public class UISystem : ModSystem
{
	public static UISystem Instance => ModContent.GetInstance<UISystem>();

	private UserInterface? _interface = null;
	public EnvironmentIconsState? IconsState { get; private set; } = null;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			_interface = new();
			IconsState = new();
			IconsState.Activate();
			_interface?.SetState(IconsState);
		}
	}

	public override void Unload()
	{
		_interface = null;
		IconsState = null;
	}

	public override void UpdateUI(GameTime gameTime)
	{
		var config = ClientConfig.Instance;

		IconsState!.GetConfigSettings(config);
		_interface?.Update(gameTime);
		IconsState.SetConfigSettings(config);
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
	{
		int inventoryLayer = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Resource Bars"));
		if (inventoryLayer != -1)
		{
			layers.Insert(inventoryLayer, new LegacyGameInterfaceLayer(
				$"{Mod.Name}: Environment Icons", DrawGUI, InterfaceScaleType.UI));
		}
	}

	public bool DrawGUI()
	{
		_interface?.Draw(Main.spriteBatch, new GameTime());
		return true;
	}
}
