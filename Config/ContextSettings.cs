using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace EnvironmentIcons.Config;

public sealed class ContextSettings
{
    [DefaultValue(false)]
	public bool MiniMapShowing;

    [DefaultValue(false)]
	public bool InventoryOpen;

    public bool Applies()
    {
        return MiniMapShowing == (Main.mapStyle == 1) &&
            InventoryOpen == Main.playerInventory;
    }

    public override bool Equals(object? obj)
    {
        return obj is ContextSettings settings &&
               MiniMapShowing == settings.MiniMapShowing &&
               InventoryOpen == settings.InventoryOpen;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(MiniMapShowing, InventoryOpen);
    }
}