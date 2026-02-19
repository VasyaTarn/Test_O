using Cysharp.Threading.Tasks;
using UnityEngine;

public interface IPopupService
{
    UniTask<PopupResult> ShowAsync(PopupConfig config);
    void Show(PopupConfig config);
    void CloseCurrent();
}
