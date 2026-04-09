using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace IaraEngine;

public sealed class SpriteText : IDisposable
{
	public string Text;
	public SpriteFont Font;

	public float TextWidth => Font.MeasureString(Text).X;
	public float TextHeight => Font.MeasureString(Text).Y;

	public Color Color = Color.White;
	public Vector2 Origin;
	public SpriteEffects Flip;
	public float Depth;

	public Transform Transform;

	public SpriteText(SpriteFont font)
	{
		Font = font;
		Transform = new();
	}

	public SpriteText(SpriteFont font, string text)
	{
		Font = font;
		Text = text;
		Transform = new();
	}

	public SpriteText(SpriteFont font, string text, Transform parent)
	{
		Font = font;
		Text = text;
		Transform = new();
		Transform.Parent = parent;
	}

	public SpriteText(string path)
	{
		Font = Core.Content.Load<SpriteFont>(path);
		Transform = new();
	}

	public SpriteText(string path, string text)
	{
		Font = Core.Content.Load<SpriteFont>(path);
		Text = text;
		Transform = new();
	}

	public SpriteText(string path, string text, Transform parent)
	{
		Font = Core.Content.Load<SpriteFont>(path);
		Text = text;
		Transform = new();
		Transform.Parent = parent;
	}

	public void Draw()
	{
		Core.SpriteBatch.DrawString(Font,
				Text,
				Transform.Position,
				Color,
				Transform.Rotation,
				Origin,
				Transform.Scale,
				Flip,
				Depth);
	}

	public void Dispose()
	{
		Font = null;
		Text = null;

		Transform.Parent = null;
		Transform = null;

		GC.SuppressFinalize(this);
	}
}
