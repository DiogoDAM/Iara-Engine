using System;

using Microsoft.Xna.Framework.Graphics;

namespace IaraEngine;

public sealed class TextureFrames
{
	public readonly Texture2D Texture;

	public readonly int Rows;
	public readonly int Columns;
	public readonly int Count;

	public readonly int RegionsWidth;
	public readonly int RegionsHeight;

	private TextureRegion[] _regions;

	public TextureRegion this[int index]
	{
		get 
		{
			if(index < 0 || index >= Count)
				throw new IndexOutOfRangeException("index is out of range: " + index);

			return _regions[index];
		}
	}

	public TextureFrames(Texture2D texture, int regionsWidth, int regionsHeight)
	{
		Texture = texture;

		RegionsWidth = regionsWidth;
		RegionsHeight = regionsHeight;

		Columns = Texture.Width / RegionsWidth;
		Rows = Texture.Height / RegionsHeight;
		Count = Columns * Rows;

		_regions = new TextureRegion[Count];

		for(int y=0; y<Rows; y++)
		{
			for(int x=0; x<Columns; x++)
			{
				_regions[x + y * Columns] = new TextureRegion(Texture, x * regionsWidth, y * regionsHeight, regionsWidth, regionsHeight);
			}
		}
	}

	public TextureFrames(Texture2D texture, int regionsWidth, int regionsHeight, int width, int height)
	{
		Texture = texture;

		RegionsWidth = regionsWidth;
		RegionsHeight = regionsHeight;

		Columns = width / RegionsWidth;
		Rows = height / RegionsHeight;
		Count = Columns * Rows;

		_regions = new TextureRegion[Count];

		for(int y=0; y<Rows; y++)
		{
			for(int x=0; x<Columns; x++)
			{
				_regions[x + y * Columns] = new TextureRegion(Texture, x * regionsWidth, y * regionsHeight, regionsWidth, regionsHeight);
			}
		}
	}

	public TextureFrames(string path, int regionsWidth, int regionsHeight)
	{
		Texture = Core.Content.Load<Texture2D>(path);

		RegionsWidth = regionsWidth;
		RegionsHeight = regionsHeight;

		Columns = Texture.Width / RegionsWidth;
		Rows = Texture.Height / RegionsHeight;
		Count = Columns * Rows;

		_regions = new TextureRegion[Count];

		for(int y=0; y<Rows; y++)
		{
			for(int x=0; x<Columns; x++)
			{
				_regions[x + y * Columns] = new TextureRegion(Texture, x * regionsWidth, y * regionsHeight, regionsWidth, regionsHeight);
			}
		}
	}

	public TextureFrames(string path, int regionsWidth, int regionsHeight, int width, int height)
	{
		Texture = Core.Content.Load<Texture2D>(path);

		RegionsWidth = regionsWidth;
		RegionsHeight = regionsHeight;

		Columns = width / RegionsWidth;
		Rows = height / RegionsHeight;
		Count = Columns * Rows;

		_regions = new TextureRegion[Count];

		for(int y=0; y<Rows; y++)
		{
			for(int x=0; x<Columns; x++)
			{
				_regions[x + y * Columns] = new TextureRegion(Texture, x * regionsWidth, y * regionsHeight, regionsWidth, regionsHeight);
			}
		}
	}
}
