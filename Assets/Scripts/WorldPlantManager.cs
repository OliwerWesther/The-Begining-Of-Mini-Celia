using System;
using System.Collections.Generic;
using UnityEngine;

public class WorldPlantManager : MonoBehaviour, ISavable
{
    public static WorldPlantManager Instance { get; private set; }

    [Header("Regrowth Settings")]
    [Tooltip("Time in seconds before a harvested plant grows back.")]
    [SerializeField] private float defaultRespawnTime = 120f;

    // Maps plantId -> remaining seconds until respawn
    private readonly Dictionary<string, float> respawningPlants = new Dictionary<string, float>();
    private readonly List<string> keysBuffer = new List<string>();
    private readonly List<string> finishedBuffer = new List<string>();

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (respawningPlants.Count == 0) return;

        keysBuffer.Clear();
        keysBuffer.AddRange(respawningPlants.Keys);
        finishedBuffer.Clear();

        foreach (string id in keysBuffer)
        {
            float remaining = respawningPlants[id] - Time.deltaTime;
            if (remaining <= 0f)
            {
                finishedBuffer.Add(id);
            }
            else
            {
                respawningPlants[id] = remaining;
            }
        }

        if (finishedBuffer.Count > 0)
        {
            WorldPlant[] scenePlants = FindObjectsByType<WorldPlant>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (string id in finishedBuffer)
            {
                respawningPlants.Remove(id);

                foreach (WorldPlant wp in scenePlants)
                {
                    if (wp.PlantId == id)
                    {
                        RestorePlant(wp);
                        break;
                    }
                }
            }
        }
    }

    public void MarkPlantCollected(string plantId)
    {
        if (!string.IsNullOrEmpty(plantId))
        {
            respawningPlants[plantId] = defaultRespawnTime;
        }
    }

    private void RestorePlant(WorldPlant wp)
    {
        wp.gameObject.SetActive(true);

        var droppedItem = wp.GetComponent<DroppedItem>() ?? wp.GetComponentInChildren<DroppedItem>();
        if (droppedItem != null)
        {
            droppedItem.pickedUp = false;
        }

        var plant = wp.GetComponent<Plant>() ?? wp.GetComponentInChildren<Plant>();
        if (plant != null)
        {
            plant.ResetPlant();
        }

        var col = wp.GetComponent<Collider2D>() ?? wp.GetComponentInChildren<Collider2D>();
        if (col != null)
        {
            col.enabled = true;
        }
    }

    // --- ISavable Implementation ---
    [Serializable]
    private struct WorldPlantSaveData
    {
        public List<string> collectedIds;
        public List<float> remainingTimes;
    }

    public object save()
    {
        List<string> ids = new List<string>(respawningPlants.Count);
        List<float> times = new List<float>(respawningPlants.Count);

        foreach (var kvp in respawningPlants)
        {
            ids.Add(kvp.Key);
            times.Add(kvp.Value);
        }

        return new WorldPlantSaveData
        {
            collectedIds = ids,
            remainingTimes = times
        };
    }

    public void load(object data)
    {
        var saveData = (WorldPlantSaveData)data;
        respawningPlants.Clear();

        if (saveData.collectedIds != null)
        {
            for (int i = 0; i < saveData.collectedIds.Count; i++)
            {
                string id = saveData.collectedIds[i];
                if (string.IsNullOrEmpty(id)) continue;

                float timeLeft = (saveData.remainingTimes != null && i < saveData.remainingTimes.Count)
                    ? saveData.remainingTimes[i]
                    : defaultRespawnTime;

                if (timeLeft > 0f)
                {
                    respawningPlants[id] = timeLeft;
                }
            }
        }

        WorldPlant[] scenePlants = FindObjectsByType<WorldPlant>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (WorldPlant wp in scenePlants)
        {
            if (respawningPlants.ContainsKey(wp.PlantId))
            {
                wp.gameObject.SetActive(false);
            }
            else
            {
                RestorePlant(wp);
            }
        }
    }
}