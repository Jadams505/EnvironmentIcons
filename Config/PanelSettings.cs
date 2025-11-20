using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnvironmentIcons.Config;
public class PanelSettings
{
	[DefaultValue(false)]
	public bool ShowBackground;

	[DefaultValue(false)]
	public bool LockPosition;

	internal float CachedPositionX { get; set; }
	public float PositionX => CachedPositionX;

	internal float CachedPositionY { get; set; }
	public float PositionY => CachedPositionY;

	public Padding Padding = new()
	{
		Top = 4,
		Left = 4,
		Right = 4,
		Bottom = 4,
	};

	public override bool Equals(object? obj)
	{
		return obj is PanelSettings settings &&
			   ShowBackground == settings.ShowBackground &&
			   LockPosition == settings.LockPosition &&
			   PositionX == settings.PositionX &&
			   PositionY == settings.PositionY &&
			   EqualityComparer<Padding>.Default.Equals(Padding, settings.Padding);
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(ShowBackground, LockPosition, PositionX, PositionY, Padding);
	}
}
