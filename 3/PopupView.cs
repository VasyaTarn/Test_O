using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class PopupView : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI bodyText;

    [SerializeField] private Transform buttonsContainer;
    [SerializeField] private PopupButtonView buttonPrefab;

    private readonly List<PopupButtonView> _spawnedButtons = new();

    private UniTaskCompletionSource<PopupResult> _tcs;
    private Action _requestClose;

    public UniTask<PopupResult> SetupAndWait(PopupConfig config, Action requestClose)
    {
        _requestClose = requestClose;
        _tcs = new UniTaskCompletionSource<PopupResult>();

        titleText.text = config.Title ?? string.Empty;
        bodyText.text = config.Body ?? string.Empty;

        RebuildButtons(config);
        Show();

        return _tcs.Task;
    }

    public void Close()
    {
        Hide();

        // Если закрыли извне,то считаем отменой
        _tcs?.TrySetResult(PopupResult.Canceled());

        Destroy(gameObject);
    }

    private void RebuildButtons(PopupConfig config)
    {
        foreach (var btn in _spawnedButtons)
            if (btn != null) Destroy(btn.gameObject);

        _spawnedButtons.Clear();

        int count = Mathf.Clamp(config.Buttons.Count, 0, 5);

        for (int i = 0; i < count; i++)
        {
            int index = i;
            var btnCfg = config.Buttons[i];

            var btn = Instantiate(buttonPrefab, buttonsContainer);
            _spawnedButtons.Add(btn);

            btn.Setup(btnCfg.Text, btnCfg.Interactable, () =>
            {
                btnCfg.Callback?.Invoke();

                _tcs.TrySetResult(PopupResult.FromButton(index));

                if (btnCfg.CloseOnClick)
                    _requestClose?.Invoke();
            });
        }

        if (_spawnedButtons.Count > 0)
            EventSystem.current?.SetSelectedGameObject(_spawnedButtons[0].gameObject);
    }

    private void Show()
    {
        // TODO: Можно реализовать анимацию через DOTween

        if (canvasGroup == null) 
        {
            return;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    private void Hide()
    {
        // TODO: Можно реализовать анимацию через DOTween

        if (canvasGroup == null) 
        {
            return;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}
