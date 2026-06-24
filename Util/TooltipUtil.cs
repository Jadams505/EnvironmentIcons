using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NpcBestiaryEntry = (int NpcId, Terraria.GameContent.Bestiary.BestiaryEntry Entry);

namespace EnvironmentIcons.Util;

public static class TooltipUtil
{
	public static IEnumerable<NpcBestiaryEntry> GetBestiaryEntriesWithMatchingFilter(IFilterInfoProvider filter)
	{
		for (int i = 0; i < NPCLoader.NPCCount; ++i)
		{
			var entry = Main.BestiaryDB.FindEntryByNPCID(i);
			var infos = entry.Info.Select(e => e as IFilterInfoProvider);
			if (infos.Any(i => FilterInfoProviderComparer.Instance.Equals(i, filter)))
			{
				yield return (i, entry);
			}
		}
	}

	public static IEnumerable<IFilterInfoProvider> GetBiomes(int npc)
	{
		var entry = Main.BestiaryDB.FindEntryByNPCID(npc);
		return GetBiomes(entry.Info);
	}

	public static IEnumerable<IFilterInfoProvider> GetBiomes(IEnumerable<IBestiaryInfoElement> infos)
	{
		foreach (var info in infos)
		{
			if (info is ModBestiaryInfoElement modBiome and not ModSourceBestiaryInfoElement)
			{
				yield return modBiome;
			}
			else if (info is FilterProviderInfoElement filter)
			{
				yield return filter;
			}
		}

	}
}

public class FilterInfoProviderComparer : IEqualityComparer<IFilterInfoProvider>
{
	public static readonly FilterInfoProviderComparer Instance = new();
	private FilterInfoProviderComparer() 
	{
		
	}

	public bool Equals(IFilterInfoProvider? x, IFilterInfoProvider? y)
	{
		return x?.GetDisplayNameKey()?.Equals(y?.GetDisplayNameKey()) is true;
	}

	public int GetHashCode([DisallowNull] IFilterInfoProvider obj)
	{
		return 0;
	}
}