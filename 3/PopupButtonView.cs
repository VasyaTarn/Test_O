using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopupButtonView : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI label;

    private Action _onClick;

    public void Setup(string text, bool interactable, Action onClick)
    {
        if (label != null)
        {
            label.text = text;
        }

        _onClick = onClick;

        button.onClick.RemoveAllListeners();
        button.interactable = interactable;
        button.onClick.AddListener(HandleClick);
    }

    private void HandleClick()
    {
        _onClick?.Invoke();
    }

    private void OnDisable()
    {
        // На случай если объект пулится (ObjectPool)
        button.onClick.RemoveAllListeners();
        _onClick = null;
    }
}
