using EnvironmentIcons.Config;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace EnvironmentIcons.UI;
public class UISystem : ModSystem
{
	public static UISystem Instance => ModContent.GetInstance<UISystem>();

	private UserInterface? _interface = null;
	public EnvironmentIconsState? IconsState { get; private set; } = null;

	public bool IsVisible { get; private set; }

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

	public override void PostSetupContent()
	{
		IconsState!.LateInitialize();
	}

	public override void Unload()
	{
		_interface = null;
		IconsState = null;
		FirstUpdate = false;
	}

	public override void UpdateUI(GameTime gameTime)
	{
		// This fixses issues with the UI updating before the screen dimesions are set properly
		if (!Main.LocalPlayer.active)
			return;

		var config = ClientConfig.Instance;

		if (IsVisible && (!Main.hideUI || Main.mapFullscreen))
		{
			IconsState!.GetConfigSettingsFrom(config);
			_interface?.Update(gameTime);
			IconsState.ApplyConfigSettingsTo(config);
		}
		IsVisible = false;
		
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
		IsVisible = true;
		return true;
	}
}
