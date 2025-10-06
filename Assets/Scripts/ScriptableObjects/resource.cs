using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Resource", menuName = "ScriptableObject/ResourceScriptableObject", order = 1)]
public class resource : ScriptableObject
{
    public new string name;

    public float maxAmount;
    public float sellPrice;
    public Sprite sprite;
    

}
