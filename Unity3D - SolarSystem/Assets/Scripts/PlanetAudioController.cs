using UnityEngine;
using System.Collections;
using System.Collections.Generic; // Adicione esta linha

public class PlanetAudioController : MonoBehaviour {

    public static List<PlanetAudioController> allPlanetAudioControllers = new List<PlanetAudioController>(); // Lista de todos os controladores de áudio de planetas

    public AudioClip planetMusic;
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.clip = planetMusic;
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        // Adiciona este controlador à lista estática
        allPlanetAudioControllers.Add(this);
    }

    void OnDestroy()
    {
        // Remove este controlador da lista quando o objeto é destruído
        allPlanetAudioControllers.Remove(this);
    }

    public void PlayPlanetMusic()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    public void StopPlanetMusic()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}