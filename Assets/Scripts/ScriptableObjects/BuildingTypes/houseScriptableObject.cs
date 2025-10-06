using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "houseScriptAble", menuName = "ScriptableObject/houseScriptAble", order = 1)]
public class houseScriptAbleObject : ScriptableObject
{
    [Header("Data")]
    public buildingScriptAbleObject bInfo;


    [Header("House info")]

    public int amountPopulation;
}
