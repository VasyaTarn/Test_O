using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

public class PopupService : IPopupService, IDisposable
{
    private readonly DiContainer _container;
    private readonly PopupView _popupPrefab;
    private readonly Transform _popupRoot;

    private readonly Queue<PopupRequest> _queue = new();

    private PopupView _current;
    private bool _isShowing;

    public PopupService(DiContainer container, PopupView popupPrefab, Transform popupRoot)
    {
        _container = container;
        _popupPrefab = popupPrefab;
        _popupRoot = popupRoot;
    }

    public void Show(PopupConfig config)
    {
        ShowAsync(config).Forget();
    }

    public UniTask<PopupResult> ShowAsync(PopupConfig config)
    {
        PopupRequest request = new(config);
        _queue.Enqueue(request);

        if (!_isShowing)
        {
            ProcessQueue().Forget();
        }

        return request.Tcs.Task;
    }

    public void CloseCurrent()
    {
        if (_current == null)
        {
            return;
        }

        var v = _current;
        _current = null;

        v.Close();
    }

    private async UniTaskVoid ProcessQueue()
    {
        _isShowing = true;

        while (_queue.Count > 0)
        {
            var request = _queue.Dequeue();

            _current = _container.InstantiatePrefabForComponent<PopupView>(_popupPrefab, _popupRoot);

            var result = await _current.SetupAndWait(request.Config, CloseCurrent);

            request.Tcs.TrySetResult(result);

            if (_current != null)
            {
                CloseCurrent();
            }

            await UniTask.Yield();
        }

        _isShowing = false;
    }

    public void Dispose()
    {
        CloseCurrent();

        while (_queue.Count > 0)
        {
            var request = _queue.Dequeue();
            request.Tcs.TrySetCanceled();
        }
    }

    private sealed class PopupRequest
    {
        public readonly PopupConfig Config;
        public readonly UniTaskCompletionSource<PopupResult> Tcs = new();

        public PopupRequest(PopupConfig config)
        {
            Config = config;
        }
    }
}
