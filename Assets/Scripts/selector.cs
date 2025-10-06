using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

/*
    This class handles player input when it comes to selecting selectable object objects

*/
public class selector : MonoBehaviour

// CLass that handles player input to select something
{
    Ray ray;
    RaycastHit hit;
    public GameObject target;
    public selectableObject selectableObject;
    public string selectableTag;



    void Update()
    {
        //select functionality
        if (Mouse.current != null)
        {
            ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out hit))
            {

                //&& !IsPointerOverUI() FIX THIS
                if (Mouse.current.leftButton.wasPressedThisFrame && hit.collider.GetComponent<selectableObject>() && !IsPointerOverUI())
                {
                    target = hit.collider.gameObject;
                    deselect();
                    select(target);
                }
                // FIX THIS
                if (Mouse.current.leftButton.wasPressedThisFrame && !hit.collider.GetComponent<selectableObject>() && hit.collider != target && !IsPointerOverUI())
                {
                    deselect();
                }

            }
        }


    }
    public void select(GameObject target)
    {

        selectableObject = target.GetComponent<selectableObject>();

        if (selectableObject != null)
        {

            selectableObject.select();
        }
    }
    public void deselect()
    {
        if (selectableObject != null)
        {
            selectableObject.unselect();
        }
    }
    bool IsPointerOverUI()
    {
        // Check if EventSystem.current exists before using it
        if (EventSystem.current == null)
            return false;
        return EventSystem.current.IsPointerOverGameObject(Mouse.current.deviceId);
    }
}
