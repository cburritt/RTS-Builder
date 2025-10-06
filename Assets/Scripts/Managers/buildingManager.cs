using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
this handles most information about buildings aswell as the actual building mechanics

*/
[Serializable]
public class building
{
    public string name;
    public buildingScriptAbleObject b;
    

    
}
public class buildingManager : MonoBehaviour
{
    public List<building> buildings = new List<building>();

    public void build(string buildingName)
    {
       
        for (int i = 0; i < buildings.Count; i++)
        {
            
            if (buildings[i].b.buildingName.Equals(buildingName))
            {
                
                if (costCheck(buildings[i]))
                {
                    
                    costSub(buildings[i]);
                }
                else
                {
                    Debug.Log("Insignificant funds");
                }
            }
        }
    }

    public bool costCheck(building building)
    {
        for (int i = 0; i < building.b.resourceCosts.Count; i++)
        {
            if (building.b.resourceCosts[i].cost > resourceManager.instance.GetResource(building.b.resourceCosts[i].resource.name))
            {

                return false;
            }
        }
        return true;
    }
    public void costSub(building building)
    {
        
        for (int i = 0; i < building.b.resourceCosts.Count; i++)
        {
            resourceManager.instance.ChangeResource(building.b.resourceCosts[i].resource.name, building.b.resourceCosts[i].cost * (-1));
            if ((building.b.resourceCosts.Count - 1) == i)
            {
                create(building);
            }
            
        }
    }
    public void create(building building)
    {
        
        GameObject ghost = Instantiate(building.b.ghost);
        ghost.GetComponent<ghostObject>().initialize(building.b);
        ghost.transform.parent = null;
    }

    
}
