using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public Sonido[] sounds;
    public static AudioManager Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

        else
        {
            Destroy(this.gameObject);
        }

        foreach (Sonido s in sounds)
        { 
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.loop = s.loop;
            s.source.volume = s.volume;
        }
    }

    public void Play(string nombre)
    {
        foreach (Sonido s in sounds)
        {
            if (s.name == nombre)
            { 
                s.source.Play();
            }
        }
        Debug.Log("La rola" + nombre + " no se encontro");
    }

    public void Stop(string nombre)
    {
        foreach (Sonido s in sounds)
        {
            if (s.name == nombre)
            {
                s.source.Stop();
                return;
            }
        }
        Debug.Log("La rola" + nombre + " no se encontro");
    }
}
