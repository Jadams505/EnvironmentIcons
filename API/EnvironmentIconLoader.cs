using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace EnvironmentIcons.API;
public class EnvironmentIconLoader
{
	public static int IconCount => icons.Count;
	internal static readonly List<ModEnvironmentIcon> icons = [];

	internal static int Add(ModEnvironmentIcon icon)
	{
		icons.Add(icon);
		return IconCount - 1;
	}

	public static ModEnvironmentIcon? GetIcon(int type)
	{
		return type >= 0 && type < IconCount ? icons[type] : null;
	}

	internal static string GetTooltip(int type)
	{
		var icon = GetIcon(type);
		if (icon is null)
			return "";

		return icon.Description.Value;
	}

	internal static void Unload()
	{
		icons.Clear();
	}
}
