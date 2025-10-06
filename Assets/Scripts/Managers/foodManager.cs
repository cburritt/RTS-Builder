using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class foodManager : MonoBehaviour
{
    public static foodManager instance;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    
    
}
