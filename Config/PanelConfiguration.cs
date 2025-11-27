using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnvironmentIcons.Config;

public class PanelConfiguration
{
	public ContextSettings ContextConfiguration = new()
    {
        InventoryOpen = false,
        MiniMapShowing = false,
    };

    public PanelSettings PanelOptions = new();

    public bool Applies()
    {
        return ContextConfiguration.Applies();
    }

    public override bool Equals(object? obj)
    {
        return obj is PanelConfiguration configuration &&
               EqualityComparer<ContextSettings>.Default.Equals(ContextConfiguration, configuration.ContextConfiguration) &&
               EqualityComparer<PanelSettings>.Default.Equals(PanelOptions, configuration.PanelOptions);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ContextConfiguration, PanelOptions);
    }
}
