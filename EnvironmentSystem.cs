using EnvironmentIcons.API;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI.Chat;
using Terraria.WorldBuilding;

namespace EnvironmentIcons;
public class EnvironmentSystem : ModSystem
{
	public static EnvironmentSystem Instance => ModContent.GetInstance<EnvironmentSystem>();

	public override void ResizeArrays()
	{
		EnvironmentIconLoader.ResizeArrays();
	}
}
