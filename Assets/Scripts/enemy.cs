using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemy", menuName = "ScriptableObject/enemy", order = 1)]
public class enemy : ScriptableObject
{
    public float maxHealth;
    public float speed;

    public float dmg;

    public float attackSpeed;

    
}
