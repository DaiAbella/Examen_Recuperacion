using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class First : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        AudioManager.Instance.Play("Intro");  
    }

    public void Empezar()
    {
        AudioManager.Instance.Stop("Intro");
        AudioManager.Instance.Play("Nivel");
        SceneManager.LoadScene("Nivel1");
    }
}
