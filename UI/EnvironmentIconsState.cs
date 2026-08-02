using EnvironmentIcons.API;
using EnvironmentIcons.Config;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria.ModLoader.UI.Elements;
using Terraria.UI;

namespace EnvironmentIcons.UI;
public class EnvironmentIconsState : UIState, IConfigurable<ClientConfig>
{
	public const int IconSize = 30;
	public UIDraggableContainer? Container { get; private set; }
	public UIGrid? Icons { get; private set; }
	public int Tick { get; internal set; } = 0;

	private int _updateDelay;
	public int UpdateDelay
	{
		get => _updateDelay;
		private set
		{
			// if the delay changes reset the tick count too
			if (_updateDelay != value)
				Tick = 0;
			_updateDelay = value;
		}
	}

	public HashSet<string> Blacklist { get; private set; } = [];

	public override void OnInitialize()
	{
		var config = ClientConfig.Instance.GetCurrentSettings();
		Container = new()
		{
			// All these setting get set internally by the container itself using the config
			Top = { Percent = config.Top },
			Left = { Percent = config.Left },
			Width = { Percent = config.Width },
			Height = { Percent = config.Height },
			MinWidth = { Pixels = 24 + IconSize },
			MinHeight = { Pixels = 24 + IconSize },
		};
		Append(Container);

		Icons = new()
		{
			Width = { Percent = 1f },
			Height = { Percent = 1f },
			ListPadding = 0,
			ManualSortMethod = e => { } // hack to preserve add order
		};
		Container.Append(Icons);
	}

	// OnInitialize is called too early to populate icons
	// Call this after content has been initialized. i.e PostSetupContent();
	public void LateInitialize()
	{
		foreach (var icon in EnvironmentIconLoader.OrderedIcons)
		{
			Icons!.Add(new UIEnvironmentIcon(icon.Type));
		}
	}

	public override void Update(GameTime gameTime)
	{
		Tick++;
		if (Tick >= UpdateDelay)
		{
			Tick = 0;
			UpdateIcons();
		}

		var dims = GetDimensions();
		var percentY = IconSize / dims.Height;
		var percentX = IconSize / dims.Width;

		Container!.ResizeFactor = new(percentX, percentY);
		Container.ResizeBounds = new(IconSize, IconSize);
		
		base.Update(gameTime);
	}

	public void UpdateIcons()
	{
		foreach (var icon in Icons!._items)
		{
			if (icon is not UIEnvironmentIcon envIcon) continue;

			var shouldBeActive = !Blacklist.Contains(EnvironmentIconLoader.GetIcon(envIcon.IconType).FullName)
				&& EnvironmentIconLoader.IsIconConditionMet(envIcon.IconType);

			if (shouldBeActive)
			{
				envIcon.Width.Set(IconSize, 0);
				envIcon.Height.Set(IconSize, 0);
			}
			else
			{
				envIcon.Width.Set(0, 0);
				envIcon.Height.Set(0, 0);
			}
		}
	}

	public virtual void GetConfigSettingsFrom(ClientConfig config)
	{
		Container!.GetConfigSettingsFrom(config);
		UpdateDelay = config.GetCurrentSettings().UpdateDelay;
		Blacklist = config.IconBlacklist;
	}

	public virtual void ApplyConfigSettingsTo(ClientConfig config)
	{
		Container!.ApplyConfigSettingsTo(config);
	}
}
