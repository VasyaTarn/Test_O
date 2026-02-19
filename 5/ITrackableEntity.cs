using UnityEngine;

public interface ITrackableEntity
{
    GameObject GameObject { get; }
    bool IsActive { get; }
}
