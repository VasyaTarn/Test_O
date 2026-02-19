using UnityEngine;
using Zenject;

[DisallowMultipleComponent]
public class EntityTrackerHook : MonoBehaviour, ITrackableEntity
{
    private IEntityRegistry _registry;

    [Inject]
    public void Construct(IEntityRegistry registry)
    {
        _registry = registry;
    }

    public GameObject GameObject => gameObject;
    public bool IsActive => isActiveAndEnabled;

    private void OnEnable()
    {
        _registry?.Register(this);
    }

    private void OnDisable()
    {
        _registry?.Unregister(this);
    }

    private void OnDestroy()
    {
        _registry?.Unregister(this);
    }
}
