using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class audiomanager : MonoBehaviour
{
    public static audiomanager instance;
    public AudioSource bgMusic;
    public AudioSource BreathKong;
    public AudioSource sfxSource; // New AudioSource for sound effects
    public AudioClip roarSound;
    public AudioClip breathSound;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            if (bgMusic == null)
                bgMusic = GetComponent<AudioSource>(); // Ensure AudioSource is attached
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (bgMusic != null && !bgMusic.isPlaying)
        {
            bgMusic.loop = true;
            bgMusic.Play();
            BreathKong.loop = true;
            BreathKong.Play();
        }
    }
    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
