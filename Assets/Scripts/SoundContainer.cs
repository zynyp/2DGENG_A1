using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Audio;

using Random = UnityEngine.Random;

public class SoundContainer : MonoBehaviour
{
    public enum MixerGroup
    {
        BACKGROUND,
        EFFECTS
    }

    private static SoundContainer instance;

    private static Dictionary<MixerGroup, AudioMixerGroup> groups;
    private static Dictionary<MixerGroup, string> groupKeysVolume;

    [SerializeField] private AudioMixer mixer;

    [Serializable]
    private class GroupData
    {
        [SerializeField] internal MixerGroup soundGroup;
        [SerializeField] internal AudioMixerGroup mixerGroup;

        [SerializeField] internal string keyVolume;
    }

    [SerializeField] private List<GroupData> data;

    [SerializeField] private string keyPitchMaster = "Pitch";

    [SerializeField] private float distMinRolloff = 4.0f;
    [SerializeField] private float distMaxRolloff = 28.0f;

    private void Awake()
    {
        instance = this;

        groups = new();
        groupKeysVolume = new();

        foreach (GroupData pair in data) 
        {
            groups.Add(pair.soundGroup, pair.mixerGroup);
            groupKeysVolume.Add(pair.soundGroup, pair.keyVolume);
        }
    }

    public static GameObject Play(AudioClip clip, Vector2 pos, MixerGroup group, float volume = 1.0f, float pitchVariance = 0.12f, bool doAttenuation = true, bool doLoop = false)
    {
        GameObject obj = new(clip.name);
        obj.transform.SetParent(instance.transform);
        obj.transform.position = pos;

        float pitch = 1.0f + Random.Range(-pitchVariance, pitchVariance);

        AudioSource source = obj.AddComponent<AudioSource>();
        source.clip = clip;
        if (groups.TryGetValue(group, out AudioMixerGroup mixerGroup)) source.outputAudioMixerGroup = mixerGroup;

        source.volume = volume;
        source.pitch = pitch;

        source.loop = doLoop;

        source.spatialBlend = doAttenuation ? 1.0f : 0.0f;

        if (doAttenuation)
        {
            source.rolloffMode = AudioRolloffMode.Linear;

            source.minDistance = instance.distMinRolloff;
            source.maxDistance = instance.distMaxRolloff;
        }

        source.Play();

        if (!doLoop) instance.StartCoroutine(DelayedDestroy(obj, clip.length / pitch)); // adjust destroy time by pitch intensity.

        return obj;
    }

    public static float GetVolume(MixerGroup group)
    {
        if (groupKeysVolume.TryGetValue(group, out string key))
        {
            instance.mixer.GetFloat(key, out float volume);
            return volume;
        }

        return 0.0f;
    }

    public static void SetVolume(MixerGroup group, float volume)
    {
        if (groupKeysVolume.TryGetValue(group, out string key)) instance.mixer.SetFloat(key, volume);
    }
    
    public static float GetPitchGlobal()
    {
        instance.mixer.GetFloat(instance.keyPitchMaster, out float pitch);
        return pitch;
    }
    
    public static void SetPitchGlobal(float pitch)
    {
        instance.mixer.SetFloat(instance.keyPitchMaster, pitch);
    }

    private static IEnumerator DelayedDestroy(GameObject obj, float delaySecs)
    {
        yield return new WaitForSeconds(delaySecs);
        if (obj != null) Destroy(obj);
    }
}
