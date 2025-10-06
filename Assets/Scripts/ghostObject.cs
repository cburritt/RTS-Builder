using System.Text.RegularExpressions;
using System;
using System.Resources;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

//class for the ghost object, takes in paramitors from the building scriptable and then spawns in the building 

public class ghostObject : MonoBehaviour
{
    Ray ray;
    RaycastHit hit;

    //ghost building layer
    public LayerMask ignoreLayer;
    private buildingScriptAbleObject bInfo;
    private bool canBuild = true;
    public Renderer rend;
    public float gridSize = 1f;


    private HashSet<Collider> nonGroundColliders = new HashSet<Collider>();

    void Start()
    {

    }

    void Update()
    {
         
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {

            refund();
        }

        if (Mouse.current != null)
        {
            ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, ~ignoreLayer))
            {
                if (hit.transform.CompareTag("Ground"))
                {
                    Vector3 point = hit.point;
                    Vector3 snappedPos = new Vector3(
                        Mathf.Round(point.x / gridSize) * gridSize,
                        Mathf.Round(point.y / gridSize) * gridSize,
                        Mathf.Round(point.z / gridSize) * gridSize
                    );
                    //this.transform.position = hit.point; PRE GRID
                    this.transform.position = snappedPos;

                    if (Mouse.current.leftButton.wasPressedThisFrame && canBuild)
                    {
                        buildObject(snappedPos);
                    }
                }
            }
        }
    }

    public void buildObject(Vector3 pos)
    {



        //make it occur 
        GameObject building = Instantiate(bInfo.buildingToBuild, pos, Quaternion.identity);
        building.transform.parent = null;

        Destroy(this.gameObject);
    }
    public void initialize(buildingScriptAbleObject b)
    {

        this.bInfo = b;

    }
    public void refund()
    {
        for (int i = 0; i < bInfo.resourceCosts.Count; i++)
        {
            resourceManager.instance.ChangeResource(bInfo.resourceCosts[i].resource.name, bInfo.resourceCosts[i].cost);
        }

        Destroy(this.gameObject);
    }

    void OnCollisionEnter(Collision other)
    {
        
        if (other.collider.tag != "Ground")
        {
            nonGroundColliders.Add(other.collider);
            canBuild = false;
            rend.material.color = Color.red;
        }
    }

    void OnCollisionExit(Collision other)
    {
        if (other.collider.tag != "Ground")
            nonGroundColliders.Remove(other.collider);

        if (nonGroundColliders.Count == 0)
        {
            canBuild = true;
            rend.material.color = Color.white;
        }
        else
        {
            canBuild = false;
            rend.material.color = Color.red;
        }
    }
}
