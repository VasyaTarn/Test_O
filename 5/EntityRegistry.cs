using System;
using System.Collections.Generic;
using UnityEngine;

public class EntityRegistry : IEntityRegistry
{
    private readonly HashSet<ITrackableEntity> _all = new();
    private readonly List<ITrackableEntity> _activeCache = new();
    private bool _needsRebuild = true;

    public event Action<ITrackableEntity> Registered;
    public event Action<ITrackableEntity> Unregistered;

    public void Register(ITrackableEntity entity)
    {
        if (entity == null)
        {
            return;
        }

        if (_all.Add(entity))
        {
            _needsRebuild = true;
            Registered?.Invoke(entity);
        }
    }

    public void Unregister(ITrackableEntity entity)
    {
        if (entity == null)
        {
            return;
        }

        if (_all.Remove(entity))
        {
            _needsRebuild = true;
            Unregistered?.Invoke(entity);
        }
    }

    public IReadOnlyList<ITrackableEntity> GetActive()
    {
        RebuildActive();

        return _activeCache;
    }

    public IReadOnlyList<T> GetActive<T>() where T : class, ITrackableEntity
    {
        RebuildActive();

        var result = new List<T>();

        for (int i = 0; i < _activeCache.Count; i++)
        {
            if (_activeCache[i] is T t)
            {
                result.Add(t);
            }
        }
            
        return result;
    }

    private void RebuildActive()
    {
        if (!_needsRebuild)
        {
            return;
        }

        _activeCache.Clear();

        foreach (var e in _all)
        {
            // Если кто-то был уничтожен, но не смог корректно разрегистрироваться
            if (e == null)
            {
                continue;
            }

            if (e.IsActive)
            {
                _activeCache.Add(e);
            }
        }

        _needsRebuild = false;
    }
}
