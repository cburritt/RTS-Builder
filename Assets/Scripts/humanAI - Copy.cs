using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;
using Unity.AI;
using UnityEngine.AI;
/*
Human Ai is a script that controlls AI movement as well as going to buildings or villagerInteractable objects

*/
public class humanAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private selectableObject selector;

    public GameObject objectToGoTo;




    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        selector = GetComponent<selectableObject>();
    }
    public void Start()
    {

    }

    Ray ray;
    RaycastHit hit;

    public void Update()
    {
        if (Mouse.current != null && selector.selected)
        {
            ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out hit))
            {

                //&& !IsPointerOverUI() FIX THIS
                if (Mouse.current.rightButton.wasPressedThisFrame)
                {
                    //agent.SetDestination(hit.point);
                    goTo(hit);

                }



            }
        }
    }
    public void goTo(RaycastHit hit)
    {
        if (hit.collider.CompareTag("Ground"))
        {
            agent.SetDestination(hit.point);

        }
        else if (hit.collider.GetComponent<villagerInteractable>() != null)
        {
            Debug.Log(hit.collider.gameObject);
            villagerInteractable villI = hit.collider.GetComponent<villagerInteractable>();
            villI.isDestination(this.gameObject);
            agent.SetDestination(hit.collider.transform.position);
        }
    }

}
