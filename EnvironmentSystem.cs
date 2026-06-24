using EnvironmentIcons.ChatTags;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI.Chat;
using Terraria.WorldBuilding;

namespace EnvironmentIcons;
public class EnvironmentSystem : ModSystem
{
	public static EnvironmentSystem Instance => ModContent.GetInstance<EnvironmentSystem>();

	public static readonly int SpiderWallCountThreshold = 80;
	public int SpiderWallCount { get; set; }
	public bool ZoneSpiderNest => SpiderWallCount >= SpiderWallCountThreshold;

	public override void Load()
	{
		ChatManager.Register<NpcTagHandler>("npctag"); // TODO: find a better place for this
		On_SceneMetrics.ScanAndExportToMain += On_SceneMetrics_ScanAndExportToMain;
	}

	private void On_SceneMetrics_ScanAndExportToMain(On_SceneMetrics.orig_ScanAndExportToMain orig, SceneMetrics self, SceneMetricsScanSettings settings)
	{
		orig(self, settings);

		Reset();
		if (settings.BiomeScanCenterPositionInWorld.HasValue)
		{
			var point = settings.BiomeScanCenterPositionInWorld.Value.ToTileCoordinates();
			var tileRectangle = new Rectangle(point.X - Main.buffScanAreaWidth / 2, point.Y - Main.buffScanAreaHeight / 2, Main.buffScanAreaWidth, Main.buffScanAreaHeight);
			tileRectangle = WorldUtils.ClampToWorld(tileRectangle);
			for (int i = tileRectangle.Left; i < tileRectangle.Right; i++)
			{
				for (int j = tileRectangle.Top; j < tileRectangle.Bottom; j++)
				{
					if (!tileRectangle.Contains(i, j))
						continue;

					var tile = Framing.GetTileSafely(i, j);
					if (tile.WallType == WallID.SpiderUnsafe) SpiderWallCount++;
				}
			}
		}

		if (settings.VisualScanArea.HasValue)
		{
			Rectangle rectangle = WorldUtils.ClampToWorld(settings.VisualScanArea.Value);
			for (int k = rectangle.Left; k < rectangle.Right; k++)
			{
				for (int l = rectangle.Top; l < rectangle.Bottom; l++)
				{
					var tile = Main.tile[k, l];
					if (tile.WallType == WallID.SpiderUnsafe) SpiderWallCount++;
				}
			}
		}
	}

	private void Reset()
	{
		SpiderWallCount = 0;
	}
}
