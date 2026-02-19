using UnityEngine;
using Zenject;

public class EntityTrackingInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<IEntityRegistry>()
            .To<EntityRegistry>()
            .AsSingle()
            .NonLazy();
    }
}
