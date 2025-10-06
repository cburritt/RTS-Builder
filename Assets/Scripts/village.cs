using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class village : MonoBehaviour
{
    public troop troop;
    public buildingScriptAbleObject building;

    public float health;

    void Awake()
    {
        if (troop != null)
        {
            health = troop.health;
        }
        else if (building != null)
        {
            health = building.health;
        }
    }

    public void takeDamage(float dmg)
    {
        health -= dmg;
        if (health <= 0)
        {
            die();
        }
    }
    void die()
    {
        
        if (building == null)
        {
            resourceManager.instance.ChangeResource("population", -1);
        }
        Destroy(this.gameObject);
    }
}
