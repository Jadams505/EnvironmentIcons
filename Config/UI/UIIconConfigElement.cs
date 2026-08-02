using EnvironmentIcons.API;
using EnvironmentIcons.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.ModLoader.Config.UI;
using Terraria.ModLoader.UI;
using Terraria.ModLoader.UI.Elements;
using Terraria.UI;

namespace EnvironmentIcons.Config.UI;

internal class UIIconConfigElement : ConfigElement<HashSet<string>>
{
	public NestedUIGrid? Icons { get; private set; }
	public override void OnBind()
	{
		base.OnBind();

		Icons = new()
		{
			HAlign = 0.5f,
			Top = { Pixels = 30f },
			Width = { Percent = 1f, Pixels = - 60f, },
			Height = { Percent = 1f, Pixels = -30f },
			ListPadding = 0,
			ManualSortMethod = e => { } // hack to preserve add order
		};

		UIScrollbar scrollbar = new UIScrollbar();
		scrollbar.SetView(100f, 1000f);
		scrollbar.Height.Set(-38f, 1f);
		scrollbar.Top.Set(30f, 0f);
		scrollbar.Left.Pixels += 0;
		scrollbar.HAlign = 1f;
		Icons.SetScrollbar(scrollbar);
		Append(scrollbar);

		foreach (var icon in EnvironmentIconLoader.OrderedIcons)
		{
			var panel = new UIEnabledPanel()
			{
				MinWidth = { Pixels = 30 },
				MinHeight = { Pixels = 30 },
			};
			panel.SetPadding(0f);

			var uiIcon = new UIConfigEnvironmentIcon(icon.Type)
			{
				Width = { Percent = 1f },
				Height = { Percent = 1f },
			};

			// populate with saved config values
			// TODO: this doesn't support legacy names, but do I need to?
			if (Value.Contains(icon.FullName))
			{
				panel.IsEnabled = false;
			}

			panel.Append(uiIcon);

			panel.OnLeftClick += (m, e) =>
			{
				panel.Toggle();
				UpdateConfigChanges(icon.FullName, panel.IsEnabled);
			};

			uiIcon.DisplayText = () =>
			{
				var orig = EnvironmentIconLoader.GetIconTooltip(uiIcon.IconType);
				var enabled = panel.IsEnabled ? 
					$"[c/00FF00:{Language.GetText("Mods.EnvironmentIcons.UI.Enabled")}]" :
					$"[c/FF0000:{Language.GetText("Mods.EnvironmentIcons.UI.Disabled")}]";
				var mod = Language.GetText("Mods.EnvironmentIcons.UI.AddedMod").Format(EnvironmentIconLoader.GetIcon(uiIcon.IconType).Mod.DisplayNameClean);
				return $"{orig}\n{enabled}\n{mod}";
			};
			Icons!.Add(panel);
		}

		Append(Icons);
		Height.Set(30f * 4f, 0f);
	}

	private void UpdateConfigChanges(string iconFullName, bool status)
	{
		var list = Value;
		if (list is null)
			return;

		if (list.Contains(iconFullName) && status)
		{
			list.Remove(iconFullName);
			Value = list;
		}
		else if (!status)
		{
			list.Add(iconFullName);
			Value = list;
		}
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		base.DrawSelf(spriteBatch);
	}
}

internal class UIEnabledPanel : UIPanel
{
	public bool IsEnabled { get; set; } = true;

	public Color EnabledColor;
	public Color DisabledColor = Color.Red * 0.7f;

	public UIEnabledPanel()
	{
		EnabledColor = BackgroundColor;
	}

	public void Toggle()
	{
		IsEnabled = !IsEnabled;
	}

	public override void Update(GameTime gameTime)
	{
		base.Update(gameTime);

		BackgroundColor = IsEnabled ? EnabledColor : DisabledColor;
	}
}

// Copied from tModLoader to support nested scrolling
internal class NestedUIGrid : UIGrid
{
	public NestedUIGrid()
	{
	}

	public override void ScrollWheel(UIScrollWheelEvent evt)
	{
		if (this._scrollbar != null)
		{
			float oldpos = this._scrollbar.ViewPosition;
			this._scrollbar.ViewPosition -= (float)evt.ScrollWheelValue;
			if (oldpos == _scrollbar.ViewPosition)
			{
				base.ScrollWheel(evt);
			}
		}
		else
		{
			base.ScrollWheel(evt);
		}
	}
}

internal class UIConfigEnvironmentIcon : UIEnvironmentIcon
{
	public Func<string> DisplayText { get; set; }

	public UIConfigEnvironmentIcon(int iconType) : base(iconType)
	{
		DisplayText = () => EnvironmentIconLoader.GetIconTooltip(IconType);
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		if (IsMouseHovering)
		{
			UICommon.TooltipMouseText(DisplayText());
		}
	}
}