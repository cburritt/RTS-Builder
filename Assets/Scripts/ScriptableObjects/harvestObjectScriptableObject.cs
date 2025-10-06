using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ResourceAmount
{
    public resource resource; // Reference to resource ScriptableObject
    public float amount;

}
[CreateAssetMenu(fileName = "harvestObject", menuName = "ScriptableObject/harvestObjectScriptableObject", order = 1)]
public class harvestObjectScriptableObject : ScriptableObject
{
    public List<ResourceAmount> resourceAmount = new List<ResourceAmount>();
    public float harvestTime;
    public ParticleSystem harvestParticles;

}
