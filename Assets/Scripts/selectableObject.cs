using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/*
    script for selecting object and mainly just enabling UI

*/
public class selectableObject : MonoBehaviour
{

    //handle UI HERE
    public bool selected;
    public GameObject UI;

    public void select()
    {
        selected = true;
        if (UI != null)
            UI.SetActive(true);
    }
    public void unselect()
    {
        selected = false;
        if (UI != null)
            UI.SetActive(false);

    }
}
