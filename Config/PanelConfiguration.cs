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

    public PanelSettings PanelOptions = new()
    {
        Enabled = true,
        ShowBackground = true,
        Left = 0.6f,
        Width = 0.15f,
        Height = 0.01f,
    };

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
