using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]

    public class Sonido
    {
        public string name;

        public bool loop;

        public AudioClip clip;

        [Range(0, 1)]
        public float volume = 0.7f;

        [HideInInspector]
        public AudioSource source;
    }
