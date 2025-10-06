using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using UnityEngine;

[System.Serializable]
public class ResourceEntry
{
    public resource resource;
    public float amount;
    public GameObject nameTextObject;

    [HideInInspector]
    public TextMeshProUGUI nameText;
    
}

public class resourceManager : MonoBehaviour
{
    public static resourceManager instance;
    public List<ResourceEntry> resourceList = new List<ResourceEntry>();
    [Header("PopUp settings")]
    public GameObject textPopUp;
    public float textPopUpOffset = 1f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        for (int i = 0; i < resourceList.Count; i++)
        {
            if (resourceList[i].nameTextObject != null)
            {
                resourceList[i].nameText = resourceList[i].nameTextObject.GetComponent<TextMeshProUGUI>();
            }
        }
        UpdateUI();

    }
    public void Start()
    {
        UpdateUI();
    }





    //no pop up
    public void ChangeResource(string name, float amount)
    {
        
        for (int i = 0; i < resourceList.Count; i++)
        {
            if (resourceList[i].resource.name == name)
            {
                resourceList[i].amount += amount;
                UpdateUI();
                return;
            }
        }
        //update UI
    }
    //with pop up
    public void ChangeResource(string name, float amount, Transform position)
    {
        
        for (int i = 0; i < resourceList.Count; i++)
        {
            if (resourceList[i].resource.name == name)
            {
                resourceList[i].amount += amount;
                GameObject popUp = Instantiate(textPopUp, position.position + Vector3.up * textPopUpOffset, Quaternion.identity);
                popUp.GetComponent<popUp>().initialize(resourceList[i].resource.sprite, amount);
                popUp.transform.SetParent(null, false);
                UpdateUI();
                return;
            }
        }
        //update UI
    }

    public float GetResource(string name)
    {
        for (int i = 0; i < resourceList.Count; i++)
        {
            if (resourceList[i].resource.name == name)
            {
                return resourceList[i].amount;
            }
        }
        return -1f; // Placeholder for getting resource amount
    }
    public void UpdateUI()
    {
        for (int i = 0; i < resourceList.Count; i++)
        {
            if (resourceList[i].nameText != null)
            {
                resourceList[i].nameText.text = resourceList[i].amount.ToString();
            }
        }
    }

    // SPECIFIC RESOURCE FUNCTIONS
    public int checkPopulation()
    {
        for (int i = 0; i < resourceList.Count; i++)
        {
            if (resourceList[i].resource.name == "MaxPopulation")
            {
                return (int)resourceList[i].amount;

            }
        }
        return 0;
    }
}
