using EnvironmentIcons.Config;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace EnvironmentIcons.UI;
public class UIDraggableContainer : UIPanel, IConfigurable<ClientConfig>
{
	private bool _dragging;
	public bool Dragging => _dragging && !Main.ingameOptionsWindow && !Main.hideUI && !Main.mapFullscreen;

	private bool _resizing;
	public bool Resizing => _resizing && !Main.ingameOptionsWindow && !Main.hideUI && !Main.mapFullscreen;

	private bool _locked;
	public bool Locked => _locked;

	private bool _enabled;
	public bool Enabled => _enabled;

	public bool ShowBackground { get; set; }

	public Vector2 ResizeFactor { get; set; } = new(float.BitIncrement(0), float.BitIncrement(0));

	private Vector2 _lastMousePercent;
	protected Vector2 LastMousePercent
	{
		get => _lastMousePercent;
		set
		{
			_lastMousePercent = new(Math.Clamp(value.X, 0, 1f), Math.Clamp(value.Y, 0, 1f));
		}
	}

	public override void OnInitialize()
	{

	}

	public override void Update(GameTime gameTime)
	{
		if (!Enabled) 
			return;

		Drag();
		Resize();

		// If the container is off screen for any other reason, return it back on screen
		// This is needed when the UI Scale or resolution changes 
		if (!Resizing && !Dragging)
		{
			ForceToResizeFactor();

			ForceOnScreen(Left.Percent, Top.Percent);
		}

		base.Update(gameTime);
	}

	public override void Draw(SpriteBatch spriteBatch)
	{
		if (!Enabled)
			return;

		base.Draw(spriteBatch);
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		if (ShowBackground || Dragging || Resizing || IsMouseHovering)
		{
			base.DrawSelf(spriteBatch);

			var dims = GetDimensions();
			var bounds = dims.ToRectangle();

			if (ContainsPoint(Main.MouseScreen))
			{
				Main.LocalPlayer.mouseInterface = true;
			}

			var resizingBounds = ResizingBounds().ToRectangle();
			var resizingCenter = resizingBounds.Center();
			var resizeAsset = EnvironmentIcons.Instance.Assets.Request<Texture2D>("Assets/Resize_Icon");
			spriteBatch.Draw(resizeAsset.Value, resizingBounds, Color.White);
		}
	}

	protected override void DrawChildren(SpriteBatch spriteBatch)
	{
		base.DrawChildren(spriteBatch);
	}

	public override void LeftMouseDown(UIMouseEvent evt)
	{
		var localMousePercent = Main.MouseScreen / Parent.GetDimensions().ToRectangle().Size();
		LastMousePercent = localMousePercent;

        if (!Locked)
		{
			Main.LocalPlayer.mouseInterface = true;

			if (InResizingRegion(Main.MouseScreen))
			{
				_resizing = true;
			}
			else
			{
				_dragging = true;
			}
		}

		base.LeftMouseDown(evt);
	}

	public override void LeftMouseUp(UIMouseEvent evt)
	{
		_dragging = false;
		_resizing = false;

        ForceToResizeFactor();

        base.LeftMouseUp(evt);
	}

	protected virtual void Drag()
	{
		if (Dragging)
		{
			var parentDim = Parent.GetDimensions().ToRectangle();
			var selfDim = GetDimensions().ToRectangle();
			Vector2 currentMousePercent = Main.MouseScreen / parentDim.Size();
			currentMousePercent.X = Math.Clamp(currentMousePercent.X, 0, 1f);
            currentMousePercent.Y = Math.Clamp(currentMousePercent.Y, 0, 1f);

            Vector2 delta = currentMousePercent - LastMousePercent;
			float newX = Left.Percent + delta.X;
			float newY = Top.Percent + delta.Y;
			ForceOnScreen(newX, newY);

			LastMousePercent = currentMousePercent;
		}
	}

	protected virtual void Resize()
	{
		if (Resizing)
		{
			var parentDim = Parent.GetDimensions().ToRectangle();
			var selfDim = GetDimensions().ToRectangle();
			Vector2 currentMousePercent = Main.MouseScreen / parentDim.Size();
			currentMousePercent.X = Math.Clamp(currentMousePercent.X, 0, 1f);
			currentMousePercent.Y = Math.Clamp(currentMousePercent.Y, 0, 1f);

			Vector2 delta = currentMousePercent - LastMousePercent;
			float newWidth = Width.Percent + delta.X;
			float newHeight = Height.Percent + delta.Y;

			newWidth = Math.Clamp(newWidth, 0, 1);
			newHeight = Math.Clamp(newHeight, 0, 1);
			Width.Set(0, newWidth);
			Height.Set(0, newHeight);
			LastMousePercent = currentMousePercent;
		}
	}

	private void ForceToResizeFactor()
	{
        var factorWidth = (int)Math.Round(Width.Percent / ResizeFactor.X);
        Width.Percent = factorWidth * ResizeFactor.X;
        var factorHeight = (int)Math.Round(Height.Percent / ResizeFactor.Y);
        Height.Percent = factorHeight * ResizeFactor.Y;
    }

	private void ForceOnScreen(float newX, float newY)
	{
        var parentDim = Parent.GetDimensions().ToRectangle();
        var selfDim = GetDimensions().ToRectangle();

        newX = Math.Clamp(newX, 0, 1f - ((float)selfDim.Width / parentDim.Width));
        newY = Math.Clamp(newY, 0, 1f - ((float)selfDim.Height / parentDim.Height));
        Left.Set(0, newX);
        Top.Set(0, newY);
    }

	private CalculatedStyle ResizingBounds()
	{
		var dim = GetDimensions();
		float percentBounds = 0.1f;
		float minSize = 30f;
		float size = minSize;
		return new()
		{
			X = dim.X + dim.Width - size,
			Y = dim.Y + dim.Height - size,
			Width = size,
			Height = size
		};
	}

	protected bool InResizingRegion(Vector2 pos)
	{
		var dim = ResizingBounds();
		float percentBounds = 0.1f;
		if (pos.X >= dim.X && pos.X <= dim.X + dim.Width &&
			pos.Y >= dim.Y && pos.Y <= dim.Y + dim.Height)
		{
			return true;
		}
		return false;
	}

	public virtual void GetConfigSettings(ClientConfig config)
	{
		var options = config.GetCurrentSettings();
		PaddingLeft = options.Padding.Left;
		PaddingBottom = options.Padding.Bottom;
		PaddingRight = options.Padding.Right;
		PaddingTop = options.Padding.Top;

		MinWidth.Pixels = options.Padding.Left + 30 + options.Padding.Right;
		MinHeight.Pixels = options.Padding.Top + 30 + options.Padding.Bottom;

		_locked = options.LockPosition;
		_enabled = options.Enabled;

		ShowBackground = options.ShowBackground;

		Top.Percent = options.Top;
		Left.Percent = options.Left;
		Width.Percent = options.Width;
		Height.Percent = options.Height;
	}

	public virtual void SetConfigSettings(ClientConfig config)
	{
		var options = config.GetCurrentSettings();
		options.Top = Top.Percent;
		options.Left = Left.Percent;
		options.Width = Width.Percent;
		options.Height = Height.Percent;
	}
}
