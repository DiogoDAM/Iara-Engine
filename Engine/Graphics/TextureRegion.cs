using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace IaraEngine;

public sealed class TextureRegion
{
	public readonly Texture2D Texture;
	public Rectangle SourceRectangle;

	public int X => SourceRectangle.X;
	public int Y => SourceRectangle.Y;
	public int Width => SourceRectangle.Width;
	public int Height => SourceRectangle.Height;

	public TextureRegion(Texture2D texture)
	{
		Texture = texture;
		SourceRectangle = new Rectangle(0, 0, Texture.Width, Texture.Height);
	}

	public TextureRegion(Texture2D texture, int x, int y, int width, int height)
	{
		Texture = texture;
		SourceRectangle = new Rectangle(x, y, width, height);
	}

	public TextureRegion(string path)
	{
		Texture = Core.Content.Load<Texture2D>(path);
		SourceRectangle = new Rectangle(0, 0, Texture.Width, Texture.Height);
	}

	public TextureRegion(string path, int x, int y, int width, int height)
	{
		Texture = Core.Content.Load<Texture2D>(path);
		SourceRectangle = new Rectangle(x, y, width, height);
	}
}
