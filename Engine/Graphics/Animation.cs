using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace IaraEngine;

public sealed class Animation : IDisposable
{
	public readonly Texture2D Texture;

	public readonly AnimationFrame[] Frames;

	private int CurrentFrameIndex;

	public AnimationFrame CurrentFrame => Frames[CurrentFrameIndex];

	public float CurrentFrameDuration => CurrentFrame.Duration;

	public float DurationLeft { get; private set; }

	public bool IsRunning { get; set; }
	public bool IsInfinite { get; set; }

	public Color Color = Color.White;
	public Vector2 Origin;
	public SpriteEffects Flip;
	public float Depth;

	public delegate void AnimationEndedEventHandler();
	public event AnimationEndedEventHandler AnimationEnded;

	public Animation(Texture2D texture, Rectangle[] sourceRectangles, float duration, bool infinite=false)
	{
		Texture = texture;

		Frames = new AnimationFrame[sourceRectangles.Length];
		for(int i=0; i<Frames.Length; i++)
		{
			Frames[i] = new AnimationFrame(sourceRectangles[i], duration);
		}

		CurrentFrameIndex = 0;
		DurationLeft = CurrentFrameDuration;

		IsRunning = true;
		IsInfinite = infinite;
	}

	public Animation(Texture2D texture, Rectangle[] sourceRectangles, float[] durations, bool infinite=false)
	{
		Texture = texture;

		Frames = new AnimationFrame[sourceRectangles.Length];
		for(int i=0; i<Frames.Length; i++)
		{
			Frames[i] = new AnimationFrame(sourceRectangles[i], durations[i]);
		}

		CurrentFrameIndex = 0;
		DurationLeft = CurrentFrameDuration;

		IsRunning = true;
		IsInfinite = infinite;
	}

	public void Restart()
	{
		CurrentFrameIndex = 0;
		IsRunning = true;
		DurationLeft = CurrentFrameDuration;
	}

	public void Update(float dt)
	{
		if(IsRunning)
		{
			DurationLeft -= dt;
			
			if(DurationLeft <= 0)
			{
				CurrentFrameIndex++;

				if(CurrentFrameIndex == Frames.Length)
				{
					if(!IsInfinite)
					{
						IsRunning = false;
						CurrentFrameIndex--;
						return;
					}
					else
						CurrentFrameIndex = 0;

					AnimationEnded?.Invoke();
				}

				DurationLeft = CurrentFrameDuration;
			}
		}
	}

	public void Draw(Transform transform)
	{
		Core.SpriteBatch.Draw(Texture,
				transform.Position,
				CurrentFrame.SourceRectangle,
				Color,
				transform.Rotation,
				Origin,
				transform.Scale,
				Flip,
				Depth);
	}

	public void Dispose()
	{
		IsRunning = false;
		IsInfinite = false;

		AnimationEnded = null;

		GC.SuppressFinalize(this);
	}
}
