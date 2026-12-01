namespace VEngine;

/// <summary>
/// Registers and retrieves Game Services.
/// </summary>
public class GameServiceProvider
{
	private readonly Dictionary<Type, object> _services = [];

	/// <summary>
	/// Register a Game Service to this Provider.
	/// Only one service can be regsitered per Type.
	/// </summary>
	/// <exception cref="InvalidOperationException" />
	public void Register<TService>(TService service) where TService : notnull
	{
		if (!_services.TryAdd(typeof(TService), service))
			throw new InvalidOperationException($"Failed to add service of type \"{typeof(TService).FullName}\" because a service of the same type is already present in the provider.");
	}

	/// <summary>
	/// Retrieves a registered Game Service.
	/// </summary>
	/// <exception cref="KeyNotFoundException" />
	public TService Get<TService>()
	{
		var type = typeof(TService);

		if (!_services.TryGetValue(type, out var service))
			throw new KeyNotFoundException($"Couldn't find registered service of type \"{type.FullName}\".");

		return (TService)service;
	}
}
