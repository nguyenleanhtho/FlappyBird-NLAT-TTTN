using UnityEngine;
using System.Collections.Generic;

public static class JsonHelper {
    public static List<T> FromJson<T>(string json) {
        string newJson = "{ \"items\": " + json + "}";
        Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(newJson);
        return wrapper.items;
    }

    [System.Serializable]
    private class Wrapper<T> { public List<T> items; }
}