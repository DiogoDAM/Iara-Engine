using System;

namespace IaraEngine;

public abstract class Scene : IDisposable
{
	public bool Active { get; set; } = true;
	public bool Visible { get; set; } = true;
	public bool Alive { get; set; } = true;
	public bool Disposed { get; protected set; }
	public bool ToDispose { get; private set; }

	public bool Updateable => Active && Alive && !Disposed;
	public bool Drawable => Visible && Alive && !Disposed;

	public Scene()
	{
	}

	public virtual void Activate()
	{
	}

	public virtual void Disable()
	{
	}

	public virtual void Start()
	{
	}

	public virtual void Update(float dt)
	{
	}
	
	public virtual void Draw()
	{
	}

	public void Suspend()
	{
		Active = false;
		Visible = false;
		Alive = false;
	}

	public void Resume()
	{
		Active = true;
		Visible = true;
		Alive = true;
	}

	public void Dispose()
	{
		if(!Disposed)
		{
			Dispose(true);
			Disposed = true;
			GC.SuppressFinalize(this);
		}
	}

	protected virtual void Dispose(bool disposable)
	{
		if(!disposable)
			return;
	}
}
