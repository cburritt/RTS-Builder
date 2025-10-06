using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FactoryScriptable", menuName = "ScriptableObject/FactorScriptableObject", order = 1)]
public class factoryScriptAbleObject : ScriptableObject
{
    [Header("Data")]
    public buildingScriptAbleObject bInfo;


    [Header("Factory Info")]
    public resource resourceToHarvest;
    public float durationPer;
    public float amountPer;
    

    
}
