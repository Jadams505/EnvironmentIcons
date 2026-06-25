using System;
using System.Collections.Generic;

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
