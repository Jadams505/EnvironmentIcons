using EnvironmentIcons.API;
using Terraria.ModLoader;

namespace EnvironmentIcons
{
	// Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
	public class EnvironmentIcons : Mod
	{
		public const string ConditionLocalizationPath = "Mods.EnvironmentIcons.Conditions";
		public static EnvironmentIcons Instance => ModContent.GetInstance<EnvironmentIcons>();

		public override void Unload()
		{
			EnvironmentIconLoader.Unload();
		}
	}
}
