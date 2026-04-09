using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace IaraEngine;

public abstract class Core : Game
{
	private static Core _instance;
	public static Core Instance => _instance;

	public static SpriteBatch SpriteBatch;
	public static GraphicsDeviceManager Graphics;
	public static new GraphicsDevice GraphicsDevice;
	public static new ContentManager Content;

	public static Input Input { get; private set; }

	public static int WindowWidth => Graphics.PreferredBackBufferWidth;
	public static int WindowHeight => Graphics.PreferredBackBufferHeight;

	public static bool IsWindowFullScreen => Graphics.IsFullScreen;

	public static int VirtualWindowWidth { get; private set; }
	public static int VirtualWindowHeight { get; private set; }

	public delegate void WindowSizeChangedEventHandler();
	public event WindowSizeChangedEventHandler WindowSizeChanged;

	public Canvas MainCanvas { get; protected set; }

	public bool DebugMode { get; protected set; }

	public static Color ClearColor = Color.CornflowerBlue;

	public static Random Rand;

	public Matrix TransformMatrix { get; set; } = Matrix.CreateTranslation(Vector3.Zero) * Matrix.CreateRotationZ(0f) * Matrix.CreateScale(Vector3.One);

	public Scene PreviousScene { get; private set; }
	public Scene ActiveScene { get; private set; }
	private Scene _nextScene;
	private bool _disposeScene;

	public UiManager UiManager { get; private set; }

	public DebugManager DebugManager { get; private set; }

	public Core(string windowTitle, int windowWidth, int windowHeight, bool isFullScreen, bool debugMode=false) : base()
	{
		_instance = this;

		Graphics = new GraphicsDeviceManager(this);

		Content = base.Content;
		Content.RootDirectory = "Content";

		Input = new();

		Window.Title = windowTitle;

		Graphics.PreferredBackBufferWidth = windowWidth;
		Graphics.PreferredBackBufferHeight = windowHeight;

		VirtualWindowWidth = windowWidth;
		VirtualWindowHeight = windowHeight;

		Graphics.IsFullScreen = isFullScreen;

		Graphics.ApplyChanges();

		DebugMode = debugMode;
		if(DebugMode)
			System.Console.WriteLine("Start game in deubg mode: ON");

		IsMouseVisible = true;

		Rand = new();
	}

    protected override void Initialize()
    {
		GraphicsDevice = base.GraphicsDevice;
		SpriteBatch = new SpriteBatch(GraphicsDevice);

		MainCanvas = new();
		MainCanvas.OnWindowSizeChanged();
		WindowSizeChanged += MainCanvas.OnWindowSizeChanged;

        base.Initialize();

		if(_nextScene == null)
			throw new NullReferenceException("Initial Scene not implemented");

		UiManager = new();
		DebugManager = new();
    }

    protected override void LoadContent()
    {
        base.LoadContent();
    }

    protected override void Update(GameTime gameTime)
    {
		if(_nextScene != null)
			ChangeActiveScene();

		float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

		Input.Update(dt);

		if(ActiveScene.Updateable)
			ActiveScene.Update(dt);

		if(DebugManager.Updateable)
			DebugManager.Update(dt);

		if(UiManager.Updateable)
			UiManager.Update(dt);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
		MainCanvas.StartRenderTarget();

			if(ActiveScene.Drawable)
				ActiveScene.Draw();

			if(DebugManager.Drawable)
				DebugManager.Draw();

		MainCanvas.EndRenderTarget();

		if(UiManager.Drawable)
			UiManager.Draw();

        base.Draw(gameTime);
    }

	public void ToggleDebugMode()
	{
		DebugMode = !DebugMode;
	}

	public void SetWindowSize(int windowWidth, int windowHeight)
	{
		Graphics.PreferredBackBufferWidth = windowWidth;
		Graphics.PreferredBackBufferHeight = windowHeight;
		Graphics.ApplyChanges();
		WindowSizeChanged?.Invoke();
	}

	public void SetVirtualWindowSize(int windowWidth, int windowHeight)
	{
		VirtualWindowWidth = windowWidth;
		VirtualWindowHeight = windowHeight;
		WindowSizeChanged?.Invoke();
	}

	public void SetWindowTitle(string windowTitle)
	{
		if(string.IsNullOrEmpty(windowTitle))
			throw new ArgumentNullException("windowTitle is null or empty");

		Window.Title = windowTitle;
	}

	public void SetWindowFullScreen(bool value)
	{
		Graphics.IsFullScreen = value;

		if(IsWindowFullScreen)
			SetWindowSize(Window.ClientBounds.Width, Window.ClientBounds.Height);

		Graphics.ApplyChanges();
	}

	public void ToggleWindowFullScreen()
	{
		Graphics.ToggleFullScreen();

		if(IsWindowFullScreen)
			SetWindowSize(Window.ClientBounds.Width, Window.ClientBounds.Height);

		Graphics.ApplyChanges();
	}

	public void ChangeScene<T>(bool toDispose=false) where T : Scene, new()
	{
		if(ActiveScene is T)
			return;

		T nextScene = new();

		_disposeScene = toDispose;

		_nextScene = nextScene;
	}

	private void ChangeActiveScene()
	{
		if(ActiveScene != null)
		{
			ActiveScene.Disable();
			PreviousScene = ActiveScene;

			if(_disposeScene)
			{
				PreviousScene.Dispose();
				_disposeScene = false;
			}
		}

		ActiveScene = _nextScene;

		ActiveScene.Activate();
		ActiveScene.Start();
		ActiveScene.Resume();

		_nextScene = null;
	}
}
