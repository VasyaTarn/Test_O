using UnityEngine;

public interface IJsonSerializer
{
    string ToJson<T>(T data);
    T FromJson<T>(string json);
}

public sealed class JsonSerializer : IJsonSerializer
{
    public string ToJson<T>(T data) => JsonUtility.ToJson(data, prettyPrint: true);

    public T FromJson<T>(string json) => JsonUtility.FromJson<T>(json);
}
