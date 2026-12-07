using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    private Dictionary<string, AudioClip> nameAudioPair;
    public List<AudioClip> audioList;

    public AudioSource soundEffectSource;
    public AudioSource musicSource;
    public AudioSource train_ambiance;
    public AudioSource announcer_ambiance;

    private float default_announcerVolume;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public static AudioManager instance;

    private void Awake()
    {
        instance = this;
    }

    public static AudioManager Get()
    {
        return instance;
    }

    void Start()
    {
        nameAudioPair = new Dictionary<string, AudioClip>();
        foreach (AudioClip ac in audioList)
        {   
            nameAudioPair.Add(ac.name, ac);
        }

        default_announcerVolume = announcer_ambiance.volume;
    }

    public void PlayAudioBit(string audioName)
    {
        soundEffectSource.PlayOneShot(nameAudioPair[audioName]);
    }

    public void PlayMusic(float volume = 1.0f)
    {
        musicSource.volume = volume;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="level">Scales from 1-4 with it gradually getting quieter</param>
    public void PlayTrainAmbiance(int level)
    {
        float trainStartTime = Random.Range(0.0f, train_ambiance.clip.length - 5.5f);
        float announcerStartTime = Random.Range(0.0f, announcer_ambiance.clip.length - 5.5f);

        train_ambiance.time = trainStartTime;
        train_ambiance.Play();

        announcer_ambiance.volume = default_announcerVolume * (0.33f * (4.0f - (float)level));
        announcer_ambiance.time = announcerStartTime;
        announcer_ambiance.Play();
    }

    public void StopTrainAmbiance()
    {
        train_ambiance.Stop();
        announcer_ambiance.Stop();
    }
}
