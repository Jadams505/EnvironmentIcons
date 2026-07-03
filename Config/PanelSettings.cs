using System;
using System.Collections.Generic;
using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace EnvironmentIcons.Config;

public class PanelSettings
{
	[DefaultValue(true)]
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

	[DefaultValue(0)]
	[Range(0, 600)]
	public int UpdateDelay;

	public override bool Equals(object? obj)
	{
		return obj is PanelSettings settings &&
			   ShowBackground == settings.ShowBackground &&
			   LockPosition == settings.LockPosition &&
			   Enabled == settings.Enabled &&
			   Top == settings.Top &&
			   Left == settings.Left &&
			   Width == settings.Width &&
			   UpdateDelay == settings.UpdateDelay &&
			   Height == settings.Height;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(ShowBackground, LockPosition, Enabled, Top, Left);
	}
}
