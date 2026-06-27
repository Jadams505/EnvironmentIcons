using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader;

namespace EnvironmentIcons.API;
public class EnvironmentIconLoader
{
	public static int IconCount => _icons.Count;
	private static readonly List<ModEnvironmentIcon> _icons = [];
	private static ModEnvironmentIcon[] _orderedIcons = _icons.ToArray();
	public static IReadOnlyList<ModEnvironmentIcon> OrderedIcons => _orderedIcons;

	internal static int Add(ModEnvironmentIcon icon)
	{
		_icons.Add(icon);
		return IconCount - 1;
	}

	public static ModEnvironmentIcon? GetIcon(int type)
	{
		return type >= 0 && type < IconCount ? _icons[type] : null;
	}

	internal static void ResizeArrays()
	{
		int slots = 1;
		var sortingSlots = new List<ModEnvironmentIcon>[slots];
        for (int i = 0; i < sortingSlots.Length; ++i)
            sortingSlots[i] = [];

		sortingSlots[0].AddRange(_icons);

        List<ModEnvironmentIcon> sortedLayers = [];

		for (int i = 0; i < slots; ++i)
		{
			var elements = sortingSlots[i];
			var sort = new TopoSort<ModEnvironmentIcon>(elements,
				i => i.GetConstraints()?.OfType<ModEnvironmentIcon.After>().Select(a => a.Icon).Where(elements.Contains) ?? [],
				i => i.GetConstraints()?.OfType<ModEnvironmentIcon.Before>().Select(a => a.Icon).Where(elements.Contains) ?? []);

			foreach (ModEnvironmentIcon icon in sort.Sort())
			{
				sortedLayers.Add(icon);
			}
        }

		_orderedIcons = sortedLayers.ToArray();
	}

	internal static string GetDescription(int type)
	{
		var icon = GetIcon(type);
		if (icon is null)
			return "";

		return icon.Description.Value;
	}

	internal static void Unload()
	{
		_icons.Clear();
	}
}
