using VEngine.Audio;
using VEngine.Input;

namespace VEngine;

/// <summary>
/// Core of the engine.
/// Must be instantiated by each game.
/// Controls the flow of the application.
/// </summary>
public class GameManager(
	IResourceManager resources,
	IDrawManager drawer,
	ITimeManager time,
	IInputReader inputReader)
{
	private readonly GameScene _rootScene = new RootGameScene();

	public bool Initialized { get; private set; } = false;
	public GameContext? Context { get; private set; }

	/// <summary>
	/// Called ONCE to initialize the game engine.
	/// </summary>
	/// <exception cref="InvalidOperationException" />
	public void Initialize(GameScene entryScene, IEnumerable<IInputAction> inputActions = null, IEnumerable<IAudioTrack> audioTracks = null)
	{
		if (Initialized)
			throw new InvalidOperationException("Cannot initialize the GameManager twice.");

		_rootScene.AddChild(entryScene);
		_rootScene.Initialize(new(
			Time: time,
			Input: new(inputReader, inputActions),
			Audio: new(audioTracks)));

		Initialized = true;
	}

	/// <summary>
	/// Used to load resources, such as Textures.
	/// </summary>
	/// <exception cref="InvalidOperationException" />
	public void Load()
	{
		ThrowIfNotInitialized();
		_rootScene?.LoadScene(resources);
	}

	/// <summary>
	/// Used to unload resources, such as Textures.
	/// </summary>
	/// <exception cref="InvalidOperationException" />
	public void Unload()
	{
		ThrowIfNotInitialized();
		_rootScene?.UnloadScene(resources);
	}

	/// <summary>
	/// Updates the game logic.
	/// </summary>
	/// <exception cref="InvalidOperationException" />
	public void Update()
	{
		ThrowIfNotInitialized();
		_rootScene?.UpdateScene();
	}

	/// <summary>
	/// Draws game visuals.
	/// </summary>
	/// <exception cref="InvalidOperationException" />
	public void Draw()
	{
		ThrowIfNotInitialized();

		drawer.BeginDraw();
		_rootScene.DrawScene(drawer);
		drawer.EndDraw();
	}

	private void ThrowIfNotInitialized()
	{
		if (!Initialized)
			throw new InvalidOperationException("Game Manager is not yet initialized.");
	}
}
