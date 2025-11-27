using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace EnvironmentIcons.Config;
public class ClientConfig : ModConfig
{
	public static ClientConfig Instance => ModContent.GetInstance<ClientConfig>();

	public override ConfigScope Mode => ConfigScope.ClientSide;

	public List<PanelConfiguration> PanelConfigurations = [];

	public PanelSettings DefaultPanelSettings = new();

	public PanelSettings GetCurrentSettings()
	{
		foreach (var pConfig in PanelConfigurations)
		{
			if (pConfig.Applies()) return pConfig.PanelOptions;
		}
		return DefaultPanelSettings;
	}
}
