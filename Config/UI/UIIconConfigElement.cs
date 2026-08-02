using EnvironmentIcons.API;
using EnvironmentIcons.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader.Config.UI;
using Terraria.ModLoader.UI.Elements;
using Terraria.UI;

namespace EnvironmentIcons.Config.UI;

public class UIIconConfigElement : ConfigElement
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

			panel.Append(new UIEnvironmentIcon(icon.Type)
			{
				Width = { Percent = 1f },
				Height = { Percent = 1f },
			});

			panel.OnLeftClick += (m, e) =>
			{
				panel.Toggle();
			};
			Icons!.Add(panel);
		}

		Append(Icons);
		Height.Set(30f * 4f, 0f);
	}

	public override void OnInitialize()
	{
		
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		base.DrawSelf(spriteBatch);

		//InnerIcon?.Draw(spriteBatch);
	}
}

public class UIEnabledPanel : UIPanel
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

// Copied from tNodLoader to support nested scrolling
public class NestedUIGrid : UIGrid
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