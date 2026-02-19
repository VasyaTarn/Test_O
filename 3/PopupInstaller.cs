using UnityEngine;
using Zenject;

public class PopupInstaller : MonoInstaller
{
    [SerializeField] private PopupView popupPrefab;
    [SerializeField] private Transform popupRoot;

    public override void InstallBindings()
    {
        Container.Bind<IPopupService>()
            .To<PopupService>()
            .AsSingle()
            .WithArguments(popupPrefab, popupRoot)
            .NonLazy();
    }
}
