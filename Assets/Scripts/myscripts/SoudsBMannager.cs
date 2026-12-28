using System;
using UnityEngine;

public class SoudsBMannager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.Stop();
        audioSource.loop = true;
    }

    public void ChangeVolume(float amount)
    {
        audioSource.volume = Mathf.Clamp01(audioSource.volume + amount);
    }

    public void PlaySound()
    {
        audioSource.Play();
    }

    public void StopSound()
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
