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

    [Serializable]
    private class GroupPair
    {
        [SerializeField] internal MixerGroup soundGroup;
        [SerializeField] internal AudioMixerGroup mixerGroup;
    }

    [SerializeField] private List<GroupPair> pairs;

    [SerializeField] private float distMinRolloff = 4.0f;
    [SerializeField] private float distMaxRolloff = 28.0f;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        groups = new();
        foreach (GroupPair pair in pairs) groups.Add(pair.soundGroup, pair.mixerGroup);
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

        source.spatialBlend = 1.0f;

        if (doAttenuation)
        {
            source.rolloffMode = AudioRolloffMode.Linear;

            source.minDistance = instance.distMinRolloff;
            source.maxDistance = instance.distMaxRolloff;
        }

        source.Play();

        instance.StartCoroutine(DelayedDestroy(obj, clip.length / pitch)); // adjust destroy time by pitch intensity.

        return obj;
    }

    private static IEnumerator DelayedDestroy(GameObject obj, float delaySecs)
    {
        yield return new WaitForSeconds(delaySecs);
        if (obj != null) Destroy(obj);
    }
}
