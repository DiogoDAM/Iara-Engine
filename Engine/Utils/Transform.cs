using Microsoft.Xna.Framework;

namespace IaraEngine;

public sealed class Transform
{
	public Transform Parent { get; set; }

	public Vector2 LocalPosition { get; set; } = Vector2.Zero;
	public Vector2 LocalScale { get; set; } = Vector2.One;
	public float LocalRotation { get; set; } = 0f;

	public Vector2 Position => LocalPosition + ((Parent == null) ? Vector2.Zero : Parent.Position);
	public Vector2 Scale => LocalScale * ((Parent == null) ? Vector2.One : Parent.Scale);
	public float Rotation => LocalRotation * ((Parent == null) ? 0f : Parent.Rotation);

	public Matrix Matrix => Matrix.CreateTranslation(-Position.X, -Position.Y, 0f) *
		Matrix.CreateRotationZ(Rotation) *
		Matrix.CreateScale(Scale.X, Scale.Y, 1f);

	public Transform()
	{
	}

	public Transform(Transform other)
	{
		LocalPosition = other.LocalPosition;
		LocalScale = other.LocalScale;
		LocalRotation = other.LocalRotation;
	}

	public Transform(float x, float y)
	{
		LocalPosition = new Vector2(x, y);
	}

	public Transform(Vector2 pos)
	{
		LocalPosition = pos;
	}

	public Transform(Vector2 pos, float rotation)
	{
		LocalPosition = pos;
		LocalRotation = rotation;
	}

	public Transform(Vector2 pos, float rotation, Vector2 scale)
	{
		LocalPosition = pos;
		LocalRotation = rotation;
		LocalScale = scale;
	}
}
