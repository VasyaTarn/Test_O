using System;
using System.Collections.Generic;
using UnityEngine;

public interface IEntityRegistry
{
    void Register(ITrackableEntity entity);
    void Unregister(ITrackableEntity entity);

    IReadOnlyList<ITrackableEntity> GetActive();

    // Типобезопасный доступ по типу без is/cast
    IReadOnlyList<T> GetActive<T>() where T : class, ITrackableEntity;

    event Action<ITrackableEntity> Registered;
    event Action<ITrackableEntity> Unregistered;
}
