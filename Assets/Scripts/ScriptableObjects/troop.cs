using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "troop", menuName = "ScriptableObject/troop", order = 1)]
public class troop : ScriptableObject
{
    public float damage;
    public float health;
    public float attackSpeed;
    public float healthPerFood;
    
}
