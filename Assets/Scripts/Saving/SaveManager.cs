using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private ISavable[] savables;
    private string savePath;

    private void Awake()
    {
        Instance = this;
        savables = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .OfType<ISavable>()
            .ToArray();

        savePath = Path.Combine(Application.persistentDataPath, "save.json");
    }

    public void SaveGame()
    {
        List<SaveEntry> entries = new List<SaveEntry>();
        foreach (var s in savables)
        {
            string typeKey = GetSavableKey(s);
            string dataJson = JsonUtility.ToJson(s.save());
            entries.Add(new SaveEntry { key = typeKey, json = dataJson });
        }

        SaveWrapper wrapper = new SaveWrapper { entries = entries };
        string finalJson = JsonUtility.ToJson(wrapper, true);
        File.WriteAllText(savePath, finalJson);
        Debug.Log($"Saved {entries.Count} systems to: {savePath}");
    }

    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("No save file found.");
            return;
        }

        string finalJson = File.ReadAllText(savePath);
        SaveWrapper wrapper = JsonUtility.FromJson<SaveWrapper>(finalJson);

        if (wrapper == null || wrapper.entries == null)
        {
            Debug.LogWarning("Save file format outdated. Please save again to overwrite it.");
            return;
        }

        foreach (var s in savables)
        {
            string typeKey = GetSavableKey(s);
            SaveEntry match = wrapper.entries.Find(e => e.key == typeKey);

            if (match != null && !string.IsNullOrEmpty(match.json))
            {
                System.Type dataType = s.save().GetType();
                s.load(JsonUtility.FromJson(match.json, dataType));
            }
            else
            {
                Debug.LogWarning($"No saved data found for {typeKey} yet.");
            }
        }

        Debug.Log("Game Loaded!");
    }

    private string GetSavableKey(ISavable savable)
    {
        MonoBehaviour mb = (MonoBehaviour)savable;
        return $"{mb.gameObject.name}_{savable.GetType().Name}";
    }

    [ContextMenu("Delete Save File")]
    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("Save file deleted.");
        }
    }

    [System.Serializable]
    private class SaveEntry
    {
        public string key;
        public string json;
    }

    [System.Serializable]
    private class SaveWrapper
    {
        public List<SaveEntry> entries;
    }
}