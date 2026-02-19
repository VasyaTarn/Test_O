
public readonly struct PopupResult
{
    public readonly bool IsCanceled;
    public readonly int ButtonIndex;

    private PopupResult(bool isCanceled, int buttonIndex)
    {
        IsCanceled = isCanceled;
        ButtonIndex = buttonIndex;
    }

    public static PopupResult FromButton(int index)
    { 
        return new PopupResult(false, index);
    }

    public static PopupResult Canceled()
    { 
        return new PopupResult(true, -1);
    }
}
