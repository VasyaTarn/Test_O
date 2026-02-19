using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PopupConfig
{
    public string Title;
    public string Body;

    /// 1–5 buttons
    public readonly List<PopupButtonConfig> Buttons = new();

    public PopupConfig(string title, string body)
    {
        Title = title;
        Body = body;
    }

    public PopupConfig AddButton(string text, Action callback = null, bool closeOnClick = true, bool interactable = true)
    {
        Buttons.Add(new PopupButtonConfig(text, callback, closeOnClick, interactable));

        return this;
    }
}

[Serializable]
public class PopupButtonConfig
{
    public string Text;
    public Action Callback;
    public bool CloseOnClick;
    public bool Interactable;

    public PopupButtonConfig(string text, Action callback, bool closeOnClick, bool interactable)
    {
        Text = text;
        Callback = callback;
        CloseOnClick = closeOnClick;
        Interactable = interactable;
    }
}
