using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class zombie : MonoBehaviour
{
    public enemy enemyInfo;
    private NavMeshAgent agent;
    public float health;
    public string buildingTag = "buildings"; // Tag for objects to check
    public string villagerTag = "villager";
    public Transform nearestTarget;
    private float attackCooldown; // Seconds between attacks
    private float lastAttackTime = -Mathf.Infinity;



    public void Awake()
    {
        health = enemyInfo.maxHealth;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = enemyInfo.speed;
        attackCooldown = enemyInfo.attackSpeed;
    }
    void Update()
    {
        FindNearest();
        if (nearestTarget != null)
            agent.SetDestination(nearestTarget.position);
    }

    void doDamage(GameObject target)
    {
        if (target.GetComponent<village>())
        {
            target.GetComponent<village>().takeDamage(enemyInfo.dmg);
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
        
        Destroy(this.gameObject);
    }
    

    private void OnTriggerStay(Collider other)
    {
        
        // Check if the object is a building or villager
        if (other.gameObject.CompareTag(buildingTag) || other.gameObject.CompareTag(villagerTag))
        {
            // Check cooldown
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                doDamage(other.gameObject);
                
                lastAttackTime = Time.time; // Reset cooldown
            }
        }
    }


    void FindNearest()
    {
        // Find all buildings
        GameObject[] buildings = GameObject.FindGameObjectsWithTag(buildingTag);
        float closestBuildingDistance = Mathf.Infinity;
        Transform nearestBuilding = null;

        foreach (GameObject b in buildings)
        {
            float distance = Vector3.Distance(transform.position, b.transform.position);
            if (distance < closestBuildingDistance)
            {
                closestBuildingDistance = distance;
                nearestBuilding = b.transform;
            }
        }

        // Find all villagers
        GameObject[] villagers = GameObject.FindGameObjectsWithTag(villagerTag);
        float closestVillagerDistance = Mathf.Infinity;
        Transform nearestVillager = null;

        foreach (GameObject v in villagers)
        {
            float distance = Vector3.Distance(transform.position, v.transform.position);
            if (distance < closestVillagerDistance)
            {
                closestVillagerDistance = distance;
                nearestVillager = v.transform;
            }
        }

        // Decide which to target
        if (nearestVillager != null && closestVillagerDistance < closestBuildingDistance * 1.5f)
        {
            nearestTarget = nearestVillager;
        }
        else
        {
            nearestTarget = nearestBuilding;
        }

        
    }

}
