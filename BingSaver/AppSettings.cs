using System;
using System.Collections.Generic;
using System.IO;
using System.IO.IsolatedStorage;
using Newtonsoft.Json;


internal static class AppSettings
{
    private static string FileName = "settings.json";
    internal static void Save(string key, object src)
    {
        var items = LoadAll();
        items[key] = src;

        try
        {
            // GetUserStoreForApplication doesn't work - can't identify.
            // application unless published by ClickOnce or Silverlight
            IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForAssembly();
            using (IsolatedStorageFileStream stream = new IsolatedStorageFileStream(FileName, FileMode.Create, storage))
            using (StreamWriter writer = new StreamWriter(stream))
            {
                writer.Write(JsonConvert.SerializeObject(items));
            }

        }
        catch (Exception) { }   // If fails - just don't use preferences
    }

    internal static T Load<T>(string key)
    {
        object source;
        T target;
        var items = LoadAll();
        if(!items.TryGetValue(key, out source))
        {
            return default(T);
        }

        Type type = typeof(T);
        try
        {
            target = (T)Convert.ChangeType(source, type);
            return target;
        }
        catch (Exception) { }
        return default(T);
    }

    private static Dictionary<string, object> LoadAll()
    {
        try
        {
            // GetUserStoreForApplication doesn't work - can't identify
            // application unless published by ClickOnce or Silverlight
            IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForAssembly();
            using (IsolatedStorageFileStream stream = new IsolatedStorageFileStream(FileName, FileMode.Open, storage))
            using (StreamReader reader = new StreamReader(stream))
            {
                return (JsonConvert.DeserializeObject<Dictionary<string, object>>(reader.ReadToEnd()));
            }
        }
        catch (Exception) { return new Dictionary<string, object>(); }   // If fails - just don't use preferences.
    }
}