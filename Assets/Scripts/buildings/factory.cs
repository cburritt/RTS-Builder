using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class factory : MonoBehaviour
{
    [Header("Info")]
    public float realDuration;
    private float durationTemp;
    private float duration;
    private float amountPer;

    private int maxLevel;
    private int realLevel = 0;

    [Header("UI")]
    public Slider slider;
    public TextMeshProUGUI lvlText;

    [Header("Building")]
    public factoryScriptAbleObject fact;
    public villagerInteractable villi;

    // Track last known worker percent to detect changes
    private float lastWorkerPercent;

    void Awake()
    {
        villi = GetComponent<villagerInteractable>();
        duration = fact.durationPer;
        lastWorkerPercent = Mathf.Max(villi.getWorkerPercent(), 0.01f);
        durationTemp = duration / lastWorkerPercent;
        realDuration = durationTemp;
        amountPer = fact.amountPer;
        maxLevel = fact.bInfo.upgradeCosts.Count;
        lvlText.text = (realLevel + 1).ToString();
    }

    void Update()
    {
        // Detect worker percent change
        float currentPercent = Mathf.Max(villi.getWorkerPercent(), 0.01f);
        if (!Mathf.Approximately(currentPercent, lastWorkerPercent))
        {
            lastWorkerPercent = currentPercent;

            // Adjust durationTemp and scale realDuration to match new speed
            float progress = 1f - (realDuration / durationTemp); // how far we are into the cycle
            durationTemp = duration / currentPercent;
            realDuration = durationTemp * (1f - progress); // keep the same progress %
        }

        // Update UI
        slider.maxValue = durationTemp;
        slider.value = durationTemp - realDuration; // shows progress increasing

        // Countdown
        realDuration -= Time.deltaTime;
        if (realDuration <= 0f)
        {
            harvest();
            realDuration = durationTemp;
        }
    }

    public void harvest()
    {
        resourceManager.instance.ChangeResource(fact.resourceToHarvest.name, amountPer, this.transform);
    }

    public void upgradeCostCheck()
    {
        if (realLevel >= fact.bInfo.upgradeCosts.Count)
        {
            Debug.Log("Max upgrade level reached.");
            return;
        }

        for (int e = 0; e < fact.bInfo.upgradeCosts[realLevel].costs.Count; e++)
        {
            var costEntry = fact.bInfo.upgradeCosts[realLevel].costs[e];
            if (costEntry.cost > resourceManager.instance.GetResource(costEntry.resource.name))
            {
                Debug.Log("Not enough resources to upgrade");
                return;
            }
        }

        for (int e = 0; e < fact.bInfo.upgradeCosts[realLevel].costs.Count; e++)
        {
            var costEntry = fact.bInfo.upgradeCosts[realLevel].costs[e];
            resourceManager.instance.ChangeResource(costEntry.resource.name, -costEntry.cost, this.transform);
        }

        Upgrade();
    }

    private void Upgrade()
    {
        realLevel += 1;
        amountPer *= 2;
        lvlText.text = (realLevel + 1).ToString();
    }

    public void Demolish()
    {
        for (int i = 0; i < fact.bInfo.demolishCosts.Count; i++)
        {
            resourceManager.instance.ChangeResource(
                fact.bInfo.demolishCosts[i].resource.name,
                (-1) * fact.bInfo.demolishCosts[i].cost,
                this.transform
            );
        }
        Destroy(this.gameObject);
    }
}
