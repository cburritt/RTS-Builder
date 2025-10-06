using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
/*
    this class is just a script that contains information and handles when ai can get there and work for the building. 

*/
public class villagerInteractable : MonoBehaviour
{
    [Header("Worker Info")]
    public int maxWorkers;
    public float arrivalDistance = 3f;

    [Header("UI")]
    public TextMeshProUGUI workersAmtText;

    [Header("Workers Lists")]
    public List<GameObject> villagersWorking = new List<GameObject>();
    public List<GameObject> villagersComing = new List<GameObject>();

    public void isDestination(GameObject villager)
    {
        if (!checkFull())
        {
            villagersComing.Add(villager);
        }
    }

    void Update()
    {
        // Loop backwards so we can remove from the list safely
        for (int i = villagersComing.Count - 1; i >= 0; i--)
        {
            GameObject villager = villagersComing[i];
            if (villager == null) continue;

            float distance = Vector3.Distance(transform.position, villager.transform.position);

            if (distance <= arrivalDistance)
            {
                villager.SetActive(false);
                villagersWorking.Add(villager);
                villagersComing.RemoveAt(i);
                updateUI();
            }
        }
    }

    public bool checkFull()
    {
        return villagersWorking.Count >= maxWorkers;
    }
    public void releaseWorker()
    {
        if (villagersWorking.Count > 0)
        {
            villagersWorking[0].SetActive(true);
            villagersWorking.Remove(villagersWorking[0]);
            updateUI();

        }


    }
    void updateUI()
    {
        if (workersAmtText != null)
            workersAmtText.text = villagersWorking.Count.ToString();
    }
    public float getWorkerPercent()
    {
        return (float)villagersWorking.Count / maxWorkers;
    }
}
