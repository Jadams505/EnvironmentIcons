using EnvironmentIcons.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Localization;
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

	public static UIElement GetIconElement(int type)
	{
		var icon = GetIcon(type);

		try
		{
			return icon?.GetIconElement() ?? new();
		}
		catch (Exception ex)
		{
			throw new EnvironmentIconException($"Bad data supplied by: {icon.FullName}", ex);
		}
	}

	public static Condition GetIconCondition(int type)
	{
		var icon = GetIcon(type);

		try
		{
			return icon?.Applies() ?? new Condition(LocalizedText.Empty, () => false);
		}
		catch (Exception ex)
		{
			throw new EnvironmentIconException($"Bad data supplied by: {icon.FullName}", ex);
		}
	}

	public static bool IsIconConditionMet(int type)
	{
		var condition = GetIconCondition(type);

		try
		{
			return condition?.IsMet() ?? false;
		}
		catch (Exception ex)
		{
			throw new EnvironmentIconException($"Bad data supplied by Condition: {condition?.GetType()?.FullName}", ex);
		}
	}

	public static string GetIconTooltip(int type)
	{
		var icon = GetIcon(type);

		try
		{
			var name = icon?.DisplayName?.Value;
			var description = icon?.Description?.Value;

			return $"{name}\n{description}";
		}
		catch (Exception ex)
		{
			throw new EnvironmentIconException($"Bad data supplied by: {icon.FullName}", ex);
		}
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

	internal static void Unload()
	{
		_icons.Clear();
		_orderedIcons = [];
	}
}
