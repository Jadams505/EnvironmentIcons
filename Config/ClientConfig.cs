using EnvironmentIcons.Config.UI;
using EnvironmentIcons.UI;
using System.Collections.Generic;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace EnvironmentIcons.Config;
public class ClientConfig : ModConfig
{
	public static ClientConfig Instance => ModContent.GetInstance<ClientConfig>();

	public override ConfigScope Mode => ConfigScope.ClientSide;

	public List<PanelConfiguration> PanelConfigurations = [];

	public PanelSettings DefaultPanelSettings = new()
	{
		Enabled = true,
		ShowBackground = true,
		Left = 0.6f,
		Width = 0.15f,
		Height = 0.01f,
	};

	public ItemDefinition TestItem = new();

	[CustomModConfigItem(typeof(UIIconConfigElement))]
	public HashSet<string> IconEnabler = [];

	public PanelSettings GetCurrentSettings()
	{
		foreach (var pConfig in PanelConfigurations)
		{
			if (pConfig.Applies()) return pConfig.PanelOptions;
		}
		return DefaultPanelSettings;
	}
}
