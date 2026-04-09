using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using System;

namespace IaraEngine;

public sealed class Canvas
{
	public RenderTarget2D Target { get; private set; }

	private Rectangle _destinationRectangle;

	public SamplerState SamplerState = SamplerState.PointWrap;

	public Canvas()
	{
	}

	public void OnWindowSizeChanged()
	{
		Target = new(Core.GraphicsDevice, Core.VirtualWindowWidth, Core.VirtualWindowHeight);
		RecalculateResolution();
	}

	private void RecalculateResolution()
	{
		var screenSize = Core.GraphicsDevice.PresentationParameters.Bounds;

        float scaleX = (float)screenSize.Width / Target.Width;
        float scaleY = (float)screenSize.Height / Target.Height;
        float scale = Math.Min(scaleX, scaleY);

        int newWidth = (int)(Target.Width * scale);
        int newHeight = (int)(Target.Height * scale);

        int posX = (screenSize.Width - newWidth) / 2;
        int posY = (screenSize.Height - newHeight) / 2;

        _destinationRectangle = new Rectangle(posX, posY, newWidth, newHeight);
	}

	public void StartRenderTarget()
	{
		Core.GraphicsDevice.SetRenderTarget(Target);
		Core.GraphicsDevice.Clear(Core.ClearColor);
	}

	public void EndRenderTarget()
	{
		Core.GraphicsDevice.SetRenderTarget(null);
		Core.GraphicsDevice.Clear(Color.Black);

		Core.SpriteBatch.Begin(samplerState: SamplerState );

			Core.SpriteBatch.Draw(Target, _destinationRectangle, Color.White);

		Core.SpriteBatch.End();
	}
}
