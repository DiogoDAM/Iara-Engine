using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using System;

namespace IaraEngine;

public sealed class Sprite : IDisposable
{
	public TextureRegion Region;

	public int Width => Region.Width;
	public int Height => Region.Height;

	public Transform Transform { get; set; }

	public Color Color = Color.White;
	public Vector2 Origin;
	public SpriteEffects Flip;
	public float Depth;

	public Sprite(TextureRegion region) : base()
	{
		Region = region;
		Transform = new();
	}

	public Sprite(Texture2D texture, int x, int y, int w, int h)
	{
		Region = new(texture, x, y, w, h);
		Transform = new();
	}

	public Sprite(Texture2D texture, int w, int h)
	{
		Region = new(texture, 0, 0, w, h);
		Transform = new();
	}

	public Sprite(string path, int x, int y, int w, int h)
	{
		Region = new(path, x, y, w, h);
		Transform = new();
	}

	public Sprite(string path, int w, int h)
	{
		Region = new(path, 0, 0, w, h);
		Transform = new();
	}

    public void Draw()
    {
		Core.SpriteBatch.Draw(Region.Texture,
				Transform.Position,
				Region.SourceRectangle,
				Color,
				Transform.Rotation,
				Origin,
				Transform.Scale,
				Flip,
				Depth);
    }


	public void Dispose()
	{
		Transform.Parent = null;
		Transform = null;
		Region = null;

		GC.SuppressFinalize(this);
	}

}
