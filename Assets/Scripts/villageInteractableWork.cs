using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class villageInteractableWork : MonoBehaviour
{
    [Header("Worker Info")]
    public int maxWorkers;
    public float arrivalDistance = 2f;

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

        for (int i = villagersComing.Count - 1; i >= 0; i--)
        {
            GameObject villager = villagersComing[i];
            if (villager == null) continue;

            float distance = Vector3.Distance(transform.position, villager.transform.position);

            if (distance <= arrivalDistance)
            {
                villager.GetComponent<NavMeshAgent>().isStopped = true;
                villager.GetComponent<NavMeshAgent>().isStopped = false;
                villagersWorking.Add(villager);
                villagersComing.RemoveAt(i);
                updateUI();
            }
        }
        for (int i = villagersWorking.Count - 1; i >= 0; i--)
        {
            GameObject villager = villagersWorking[i];
            if (villager == null) continue;

            float distance = Vector3.Distance(transform.position, villager.transform.position);

            if (distance > arrivalDistance)
            {
                villager.GetComponent<NavMeshAgent>().isStopped = false; // Let them move again
                villagersWorking.RemoveAt(i);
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
