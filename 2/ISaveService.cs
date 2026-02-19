using System;
using UnityEngine;

public interface ISaveService
{
    void Save<T>(string key, T data);
    bool TryLoad<T>(string key, out T data);
    T LoadOrCreate<T>(string key, Func<T> factory);
    bool Exists(string key);
    void Delete(string key);
}
