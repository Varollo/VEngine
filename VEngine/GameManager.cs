namespace VEngine;

/// <summary>
/// Core of the engine.
/// Must be instantiated by each game.
/// Controls the flow of the application.
/// </summary>
public class GameManager(GameScene rootScene)
{
	public bool Initialized { get; private set; } = false;

	/// <summary>
	/// Called ONCE to initialize the game engine.
	/// </summary>
	/// <exception cref="InvalidOperationException" />
	public void Initialize(GameServiceProvider serviceProvider)
	{
		if (Initialized)
			throw new InvalidOperationException("Cannot initialize the GameManager twice.");
		Initialized = true;
	}
}
