using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurrentOnOff : MonoBehaviour
{

    public static TurrentOnOff instance;

    public GameObject Turrent;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void TurrentOn()
    {
        Turrent.SetActive(true); 
    }

    public void TurrentOff()
    {
        Turrent.SetActive(false);
    }
}
