namespace VEngine;

public class GameScene
{
	private readonly List<GameScene> _children = [];
	private GameScene? _parent;
	private bool _queuedForRemoval = false;
	private bool _initialized = false;

	internal virtual bool IsRoot => false;

	public bool IsActive { get; set; } = true;
	public bool IsVisible { get; set; } = true;
	public bool IsActiveAndVisible => IsActive && IsVisible;
	public bool InTree => IsRoot || (_parent != null && _parent.InTree);
	protected GameContext Context { get; private set; }

	public void AddChild(GameScene child)
	{
		child._parent?.RemoveChild(child);

		child._parent = this;

		_children.Add(child);

		if (!child._initialized && _initialized)
			child.Initialize(Context);
	}

	public void RemoveChild(GameScene child)
	{
		if (!_children.Remove(child))
			throw new InvalidOperationException("Cannot remove child from parent beacuse they are not related.");

		child._parent = null;
		child._queuedForRemoval = false;
	}

	public void Initialize(GameContext context)
	{
		Context = context;
		OnInitialize();
		_initialized = true;
		IterateChildren(child => child.Initialize(context));
	}

	public void LoadScene(IResourceManager resources)
	{
		OnLoad(resources);
		IterateChildren(child => child.LoadScene(resources));
	}

	public void UnloadScene(IResourceManager resources)
	{
		OnUnload(resources);
		IterateChildren(child => child.UnloadScene(resources));
	}

	public void UpdateScene()
	{
		if (!IsActive)
			return;

		OnUpdate();
		IterateChildren(child => child.UpdateScene());
		CheckForRemoval();
	}

	public void DrawScene(IDrawManager drawer)
	{
		if (!IsVisible)
			return;

		OnDraw(drawer);
		IterateChildren(child => child.DrawScene(drawer));
	}

	private void CheckForRemoval()
	{
		for (int i = _children.Count - 1; i >= 0; i--)
		{
			if (_children[i]._queuedForRemoval)
				RemoveChild(_children[i]);
		}
	}

	private void IterateChildren(Action<GameScene> onChild)
	{
		foreach (var child in _children)
			onChild?.Invoke(child);
	}

	protected virtual void OnInitialize() { }
	protected virtual void OnLoad(IResourceManager resources) { }
	protected virtual void OnUnload(IResourceManager resources) { }
	protected virtual void OnUpdate() { }
	protected virtual void OnDraw(IDrawManager drawer) { }
}
