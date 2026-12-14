using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class WorldPlant : MonoBehaviour
{
    [SerializeField] private string plantId;
    public string PlantId => plantId;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying) return;

        if (PrefabUtility.IsPartOfPrefabAsset(this))
        {
            if (!string.IsNullOrEmpty(plantId))
            {
                SetPlantIdSerialized(this, string.Empty);
            }
            return;
        }

        if (string.IsNullOrEmpty(plantId) || IsDuplicateId())
        {
            SetPlantIdSerialized(this, Guid.NewGuid().ToString());
        }
    }

    private static void SetPlantIdSerialized(WorldPlant wp, string newId)
    {
        SerializedObject so = new SerializedObject(wp);
        SerializedProperty prop = so.FindProperty("plantId");
        if (prop != null)
        {
            prop.stringValue = newId;
            so.ApplyModifiedProperties();
            PrefabUtility.RecordPrefabInstancePropertyModifications(wp);
            EditorUtility.SetDirty(wp);
        }
    }

    private bool IsDuplicateId()
    {
        WorldPlant[] allPlants = FindObjectsByType<WorldPlant>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (WorldPlant other in allPlants)
        {
            if (other != this && other.plantId == this.plantId)
            {
                return true;
            }
        }
        return false;
    }

    [MenuItem("Tools/Assign All World Plant IDs")]
    private static void AssignAllScenePlantIds()
    {
        HashSet<string> usedIds = new HashSet<string>();
        int updatedCount = 0;

        // 1. Ensure every Plant has a WorldPlant component
        Plant[] scenePlants = FindObjectsByType<Plant>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Plant plant in scenePlants)
        {
            WorldPlant wp = plant.GetComponent<WorldPlant>()
                            ?? plant.GetComponentInParent<WorldPlant>()
                            ?? plant.GetComponentInChildren<WorldPlant>();

            if (wp == null)
            {
                Undo.AddComponent<WorldPlant>(plant.gameObject);
            }
        }

        // 2. Assign a guaranteed unique ID to EVERY WorldPlant using SerializedObject so prefab overrides stick!
        WorldPlant[] allWorldPlants = FindObjectsByType<WorldPlant>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (WorldPlant wp in allWorldPlants)
        {
            if (string.IsNullOrEmpty(wp.plantId) || usedIds.Contains(wp.plantId))
            {
                Undo.RecordObject(wp, "Assign WorldPlant ID");
                SetPlantIdSerialized(wp, Guid.NewGuid().ToString());
                updatedCount++;
            }
            else
            {
                // Even if it already has an ID, ensure Unity recorded it as a prefab override!
                PrefabUtility.RecordPrefabInstancePropertyModifications(wp);
                EditorUtility.SetDirty(wp);
            }

            usedIds.Add(wp.plantId);
        }

        EditorSceneManager.MarkAllScenesDirty();
        Debug.Log($"Assigned & locked unique IDs for {allWorldPlants.Length} WorldPlants ({updatedCount} newly generated). Press Ctrl+S to save!");
    }
#endif
}