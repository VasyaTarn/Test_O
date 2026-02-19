using System;
using System.IO;
using System.Text;
using UnityEngine;

public class FileSaveService : ISaveService
{
    private readonly string _basePath;
    private readonly IJsonSerializer _serializer;

    public FileSaveService(string basePath, IJsonSerializer serializer)
    {
        _basePath = basePath;
        _serializer = serializer;
        Directory.CreateDirectory(_basePath);
    }

    public void Save<T>(string key, T data)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new ArgumentException("Key is null/empty.", nameof(key));
        }

        string path = GetPath(key);

        // Cериализуем
        string json = _serializer.ToJson(data);
        byte[] bytes = Encoding.UTF8.GetBytes(json);

        // Атомарная запись, пишем во временный файл, потом заменяем
        string tmpPath = path + ".tmp";
        File.WriteAllBytes(tmpPath, bytes);

        if (File.Exists(path))
        {
            File.Delete(path);
        }

        File.Move(tmpPath, path);
    }

    public bool TryLoad<T>(string key, out T data)
    {
        data = default;

        if (string.IsNullOrWhiteSpace(key))
        {
            return false;
        }

        string path = GetPath(key);
        if (!File.Exists(path))
        {
            return false;
        }

        try
        {
            string json = File.ReadAllText(path, Encoding.UTF8);

            // Защита от пустого файла
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            data = _serializer.FromJson<T>(json);

            // JsonUtility может вернуть null для классов
            if (data == null)
            {
                return false;
            }

            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Save load failed for key='{key}'. Reason: {e.Message}");

            // Бэкапнуть битый файл, чтобы не терять
            TryBackupCorrupted(path);

            return false;
        }
    }

    public T LoadOrCreate<T>(string key, Func<T> factory)
    {
        if (factory == null)
        {
            throw new ArgumentNullException(nameof(factory));
        }

        if (TryLoad<T>(key, out var data))
        {
            return data;
        }

        T created = factory();
        Save(key, created);
        return created;
    }

    public bool Exists(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return false;
        }

        return File.Exists(GetPath(key));
    }

    public void Delete(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return;
        }

        string path = GetPath(key);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    private string GetPath(string key)
    {
        // Санация имени файла
        foreach (var c in Path.GetInvalidFileNameChars())
        {
            key = key.Replace(c, '_');
        }

        return Path.Combine(_basePath, key + ".json");
    }

    private void TryBackupCorrupted(string path)
    {
        try
        {
            string backup = path + ".corrupted_" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
            File.Copy(path, backup, overwrite: true);
        }
        catch { }
    }
}
