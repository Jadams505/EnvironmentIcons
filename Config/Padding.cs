using System;
using System.ComponentModel;

namespace EnvironmentIcons.Config;
public class Padding
{
	[DefaultValue(10)]
	public int Top;

	[DefaultValue(10)]
	public int Bottom;

	[DefaultValue(10)]
	public int Left;

	[DefaultValue(10)]
	public int Right;

	public override bool Equals(object? obj)
	{
		return obj is Padding padding &&
			   Top == padding.Top &&
			   Bottom == padding.Bottom &&
			   Left == padding.Left &&
			   Right == padding.Right;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Top, Bottom, Left, Right);
	}
}
