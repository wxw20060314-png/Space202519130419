using System;
using JetBrains.Annotations;
using UnityEngine;

public class SoundwsController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    
    public void PlayMusic([CanBeNull] AudioClip music)
    {
        if (music == null)
            return;
        audioSource.Stop();
        audioSource.clip = music;
        audioSource.Play();
    }

    public void StopMusic()
    {
        audioSource.Stop();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
