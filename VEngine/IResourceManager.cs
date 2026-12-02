namespace VEngine
{
  public interface IResourceManager
    {
        TResource Load<TResource>(string resourceName) where TResource : IResource;
    }
}