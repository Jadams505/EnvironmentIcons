using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace EnvironmentIcons.UI;
public class UIDraggableContainer : UIPanel
{
	private bool _dragging;
	public bool Dragging => _dragging && !Main.ingameOptionsWindow && !Main.hideUI && !Main.mapFullscreen;

	private bool _resizing;
	public bool Resizing => _resizing && !Main.ingameOptionsWindow && !Main.hideUI && !Main.mapFullscreen;

	public bool Locked => false;

	protected Vector2 LastMousePercent { get; set; }

	public override void OnInitialize()
	{

	}

	public override void Update(GameTime gameTime)
	{
		Drag();
		Resize();
		base.Update(gameTime);
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		base.DrawSelf(spriteBatch);
		var dims = GetDimensions();
		var bounds = dims.ToRectangle();
		//spriteBatch.Draw(TextureAssets.MagicPixel.Value, bounds, Color.White);

		if (ContainsPoint(Main.MouseScreen))
		{
			Main.LocalPlayer.mouseInterface = true;
		}

		var resizingBounds = ResizingBounds().ToRectangle();
		spriteBatch.Draw(TextureAssets.MagicPixel.Value, resizingBounds, Color.Blue);
	}

	protected override void DrawChildren(SpriteBatch spriteBatch)
	{
		base.DrawChildren(spriteBatch);
	}

	public override void LeftMouseDown(UIMouseEvent evt)
	{
		LastMousePercent = Main.MouseScreen / Parent.GetDimensions().ToRectangle().Size();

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

		base.LeftMouseUp(evt);
	}

	protected virtual void Drag()
	{
		if (Dragging)
		{
			var parentDim = Parent.GetDimensions().ToRectangle();
			var selfDim = GetDimensions().ToRectangle();
			Vector2 currentMousePercent = Main.MouseScreen / parentDim.Size();
			Vector2 delta = currentMousePercent - LastMousePercent;
			float newX = Left.Percent + delta.X;
			float newY = Top.Percent + delta.Y;
			newX = Math.Clamp(newX, 0, 1f - ((float)selfDim.Width / parentDim.Width));
			newY = Math.Clamp(newY, 0, 1f - ((float)selfDim.Height / parentDim.Height));
			Left.Set(0, newX);
			Top.Set(0, newY);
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
			Vector2 delta = currentMousePercent - LastMousePercent;
			float newWidth = Width.Percent + delta.X;
			float newHeight = Height.Percent + delta.Y;
			//newWidth = Math.Clamp(newWidth, 0, 1f - ((float)selfDim.Width / parentDim.Width));
			//newHeight = Math.Clamp(newHeight, 0, 1f - ((float)selfDim.Height / parentDim.Height));
			Width.Set(0, newWidth);
			Height.Set(0, newHeight);
			LastMousePercent = currentMousePercent;
		}
	}

	private CalculatedStyle ResizingBounds()
	{
		var dim = GetDimensions();
		float percentBounds = 0.1f;
		float minSize = 20f;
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
}
