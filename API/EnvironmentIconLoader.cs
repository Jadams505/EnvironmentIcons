using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace EnvironmentIcons.API;
public class EnvironmentIconLoader
{
	public static int IconCount => _icons.Count;
	private static readonly List<ModEnvironmentIcon> _icons = [];
	private static ModEnvironmentIcon[] _orderedIcons = _icons.ToArray();
	public static IReadOnlyList<ModEnvironmentIcon> OrderedIcons => _orderedIcons;

	public static ModEnvironmentIcon GetIcon(int type)
	{
		return _icons[type];
	}

	internal static int Add(ModEnvironmentIcon icon)
	{
		_icons.Add(icon);
		return IconCount - 1;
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
		return icon.Description.Value;
	}

	internal static UIElement GetIconElement(int type)
	{
		var icon = GetIcon(type);
		return icon.GetIconElement();
	}

	internal static Condition GetIconCondition(int type)
	{
		var icon = GetIcon(type);
		return icon.Applies();
	}

	internal static bool IsIconConditionMet(int type)
	{
		var condition = GetIconCondition(type);
		return condition.IsMet();
	}

	internal static string GetIconTooltip(int type)
	{
		var icon = GetIcon(type);

		var name = icon.DisplayName.Value;
		var description = icon.Description.Value;

		return $"{name}\n{description}";
	}

	internal static void Unload()
	{
		_icons.Clear();
	}
}
