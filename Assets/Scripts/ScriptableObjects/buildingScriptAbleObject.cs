using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
    This stores information about buildings in the base format

*/
[Serializable]
public class ResourceCost
{
    public resource resource; // Reference to resource ScriptableObject
    public float cost;
    
}

[Serializable]
public class UpgradeLevelCost
{
    public List<ResourceCost> costs = new List<ResourceCost>();
}

[CreateAssetMenu(fileName = "BuildingScriptable", menuName = "ScriptableObject/BuildingScriptableObject", order = 1)]
public class buildingScriptAbleObject : ScriptableObject
{
    [Header("Info")]
    public string buildingName;
    public GameObject ghost;
    public GameObject buildingToBuild;
    public int maxUpgrades;
    public float health;
    [Header("VillagerInteraction info")]
    public int maxWorkers;

    [Header("Resource Costs")]
    public List<ResourceCost> resourceCosts = new List<ResourceCost>();
    public List<ResourceCost> demolishCosts = new List<ResourceCost>();
    public List<UpgradeLevelCost> upgradeCosts = new List<UpgradeLevelCost>();



    
}
