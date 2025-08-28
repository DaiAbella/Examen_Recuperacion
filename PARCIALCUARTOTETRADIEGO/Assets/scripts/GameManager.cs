using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int moneda;


    void Start()
    {
        if (Instance == null)
        {

            Instance = this;

            DontDestroyOnLoad(this.gameObject);

        }
        else
        {

            Destroy(gameObject);

        }
    }
}
