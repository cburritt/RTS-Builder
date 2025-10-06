using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.AI;

public class HumanAI : MonoBehaviour
{
    [Header("Refs")]
    private NavMeshAgent agent;
    private selectableObject selector;
    public troop troop;
    public village village;
    public VillagerAnimator villiAnimator;
    public Animator animator;
    

    [Header("Position")]
    private bool hasArrived = true;
    public GameObject objectToGoTo;

    [Header("Stats")]
    private float attackCooldown;
    private float dmg;
    public float targetradius = 15;
    private float lastAttackTime = -Mathf.Infinity;
    private bool manualOverride = false; // prevents auto-chase when manually commanded

    private float healTimer = 10f;
    private float healTimerLeft;

    //Rays
    Ray ray;
    RaycastHit hit;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        selector = GetComponent<selectableObject>();
        attackCooldown = troop.attackSpeed;
        dmg = troop.damage;
    }

    void Start()
    {
        resourceManager.instance.ChangeResource("Population", 1);
    }

    void Update()
    {
        // Manual movement 
        if (Mouse.current != null && selector.selected)
        {
            ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out hit))
            {
                if (Mouse.current.rightButton.wasPressedThisFrame)
                {
                    goTo(hit);
                    manualOverride = true; // Disable auto-target until we arrive
                    return;
                }
            }
        }

        // Only chase enemies if not in manual override mode
        if (!manualOverride)
        {
            GameObject target = IsTargetInRange();
            if (target != null)
            {
                agent.isStopped = false;
                agent.SetDestination(target.transform.position);
                hasArrived = false;
            }
        }

        // animations
        if (!hasArrived)
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                agent.isStopped = true;
                hasArrived = true;

                // If we just arrived at a manual destination, allow auto-chase again
                manualOverride = false;

                Idle();
            }
            else
            {
                agent.isStopped = false;
                Walk();
            }
        }
        else
        {
            Idle();
        }

        healTimerLeft -= Time.deltaTime;
        if (healTimerLeft < 0)
        {
            healTimerLeft = healTimer;
            heal();
            
        }


    }

    public void goTo(RaycastHit hit)
    {
        Vector3 targetPos = hit.collider.CompareTag("Ground") ? hit.point : hit.collider.transform.position;
        agent.SetDestination(targetPos);
        agent.isStopped = false;
        hasArrived = false;

        // Interactable handling
        if (hit.collider.GetComponent<villagerInteractable>() is villagerInteractable villI)
        {
            villI.isDestination(this.gameObject);
        }
        else if (hit.collider.GetComponent<villageInteractableWork>() is villageInteractableWork workI)
        {
            workI.isDestination(this.gameObject);
        }
    }

    GameObject IsTargetInRange()
    {
        GameObject[] targets = GameObject.FindGameObjectsWithTag("enemy");
        GameObject closestTarget = null;
        float closestDist = Mathf.Infinity;

        foreach (GameObject target in targets)
        {
            float distance = Vector3.Distance(transform.position, target.transform.position);
            if (distance <= targetradius && distance < closestDist)
            {
                closestDist = distance;
                closestTarget = target;
            }
        }
        return closestTarget;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("enemy"))
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                doDamage(other.gameObject);
                lastAttackTime = Time.time;
            }
        }
    }

    void doDamage(GameObject target)
    {
        if (target.TryGetComponent<zombie>(out zombie z))
        {
            z.takeDamage(dmg);
        }
    }
    void heal()
    {
        if (troop.healthPerFood <= troop.health - village.health && resourceManager.instance.GetResource("Food") >= 1)
        {
            resourceManager.instance.ChangeResource("Food", -1);
            village.health += troop.healthPerFood;
        }
    }

    public void Walk()
    {
        animator.SetBool("isWalking", true);
        animator.SetBool("isIdle", false);
    }

    public void Idle()
    {
        animator.SetBool("isWalking", false);
        animator.SetBool("isIdle", true);
    }
}
