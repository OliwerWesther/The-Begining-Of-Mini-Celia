using UnityEngine;
using System;

public enum SoundType
{
    Footstep,
    Climbing,
    Jump,
    Background,
    ItemPickup,
    ItemDrop,
    QuestComplete,
    ButtonHover,
    ButtonClick
}

[RequireComponent(typeof(AudioSource)), ExecuteInEditMode]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private SoundList[] soundList;
    private static SoundManager instance;
    private AudioSource audioSource;

    private static float lastHoverSoundTime;
    private const float hoverSoundCooldown = 0.08f; // Prevents rapid-fire hover spam

    private void Awake()
    {
        if (Application.isPlaying)
        {
            instance = this;
        }
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public static void PlaySound(SoundType sound, float volume = 1f)
    {
        if (instance == null || instance.audioSource == null || !instance.audioSource.enabled) return;

        // Prevent ButtonHover from playing multiple times per frame
        if (sound == SoundType.ButtonHover)
        {
            if (Time.unscaledTime - lastHoverSoundTime < hoverSoundCooldown) return;
            lastHoverSoundTime = Time.unscaledTime;
        }

        int index = (int)sound;
        if (index < 0 || index >= instance.soundList.Length) return;

        AudioClip[] clips = instance.soundList[index].Sounds;
        if (clips == null || clips.Length == 0) return;

        AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];
        if (randomClip != null)
        {
            instance.audioSource.PlayOneShot(randomClip, volume);
        }
    }

#if UNITY_EDITOR
    public void OnEnable()
    {
        string[] names = Enum.GetNames(typeof(SoundType));
        Array.Resize(ref soundList, names.Length);
        for (int i = 0; i < soundList.Length; i++)
        {
            soundList[i].name = names[i];
        }
    }
#endif
}

[Serializable]
public struct SoundList
{
    public AudioClip[] Sounds { get => sounds; }
    [SerializeField] public string name;
    [SerializeField] private AudioClip[] sounds;
}