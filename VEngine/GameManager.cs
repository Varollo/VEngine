namespace VEngine;

/// <summary>
/// Core of the engine.
/// Must be instantiated by each game.
/// Controls the flow of the application.
/// </summary>
public class GameManager
{
	private readonly GameScene _rootScene = new RootGameScene();

	public bool Initialized { get; private set; } = false;
	public IGameContext? Context { get; private set; }

	/// <summary>
	/// Called ONCE to initialize the game engine.
	/// </summary>
	/// <exception cref="InvalidOperationException" />
	public void Initialize(GameScene entryScene, IGameContext context)
	{
		if (Initialized)
			throw new InvalidOperationException("Cannot initialize the GameManager twice.");

		Context = context;
		
		_rootScene.AddChild(entryScene);
		_rootScene.Initialize();

		Initialized = true;
	}

	/// <summary>
	/// Used to load resources, such as Textures.
	/// </summary>
	public void Load()
	{
		ThrowIfNotInitialized();
		_rootScene?.LoadScene(Context.ResourceManager);
	}

	/// <summary>
	/// Used to unload resources, such as Textures.
	/// </summary>
	public void Unload()
	{
		ThrowIfNotInitialized();
		_rootScene?.UnloadScene(Context.ResourceManager);
	}

	/// <summary>
	/// Updates the game logic.
	/// </summary>
	public void Update()
	{
		ThrowIfNotInitialized();
		_rootScene?.UpdateScene(Context.TimeManager);
	}

	/// <summary>
	/// Draws game visuals.
	/// </summary>
	public void Draw()
	{
		ThrowIfNotInitialized();
		
		Context.DrawManager.BeginDraw();
		_rootScene.DrawScene(Context.DrawManager);
		Context.DrawManager.EndDraw();
	}

	private void ThrowIfNotInitialized()
	{
		if (!Initialized)
			throw new InvalidOperationException("Game Manager is not yet initialized.");
	}
}
