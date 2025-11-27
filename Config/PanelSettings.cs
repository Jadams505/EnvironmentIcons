using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader.Config;

namespace EnvironmentIcons.Config;

public class PanelSettings
{
	[DefaultValue(false)]
	public bool ShowBackground;

	[DefaultValue(false)]
	public bool LockPosition;

	[DefaultValue(true)]
	public bool Enabled;

	[Range(0f, 1f)]
	public float Top;
	[Range(0f, 1f)]
	public float Left;
	[Range(0f, 1f)]
	public float Width;
	[Range(0f, 1f)]
	public float Height;

	public Padding Padding = new()
	{
		Top = 0,
		Left = 0,
		Right = 0,
		Bottom = 0,
	};

	public override bool Equals(object? obj)
	{
		return obj is PanelSettings settings &&
			   ShowBackground == settings.ShowBackground &&
			   LockPosition == settings.LockPosition &&
			   Top == settings.Top &&
			   Left == settings.Left &&
			   Width == settings.Width &&
			   Height == settings.Height &&
			   EqualityComparer<Padding>.Default.Equals(Padding, settings.Padding);
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(ShowBackground, LockPosition, Top, Left, Padding);
	}
}
