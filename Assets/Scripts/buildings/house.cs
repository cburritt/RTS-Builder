using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class house : MonoBehaviour
{
    [Header("Data")]
    public houseScriptAbleObject houseInfo;
    public villagerInteractable villi;

    [Header("Info")]
    private int maxLevel;
    private int realLevel = 0;
    private int maxPopulation;
    public int upgradeInc = 1;

    [Header("Baby Making Settings")]
    public float babyMakingCD = 10f;        // Cooldown between making babies
    private float babyMakingCDTimer;
    public float babyMakeDuration = 5f;     // How long making a baby takes
    private float babyMakeDurationTimer;
    private bool isMakingBaby = false;
    public GameObject villager;

    [Header("UI")]
    public TextMeshProUGUI lvlText;
    public Button makeBabyButton;
    public Slider waitTimer;

    void Awake()
    {
        maxLevel = houseInfo.bInfo.upgradeCosts.Count;
        maxPopulation = houseInfo.amountPopulation;
        lvlText.text = (realLevel + 1).ToString();
    }

    void Start()
    {
        resourceManager.instance.ChangeResource("MaxPopulation", maxPopulation);
        

        if (waitTimer != null)
            waitTimer.gameObject.SetActive(false); // Hide slider initially
    }

    void Update()
    {
        // Baby making progress
        if (isMakingBaby)
        {
            babyMakeDurationTimer -= Time.deltaTime;
            if (waitTimer != null)
                waitTimer.value = 1 - (babyMakeDurationTimer / babyMakeDuration);

            if (babyMakeDurationTimer <= 0f)
            {
                FinishBabyMaking();
            }
        }
        else
        {
            // Cooldown countdown
            if (babyMakingCDTimer > 0f)
            {
                babyMakingCDTimer -= Time.deltaTime;
                 if (waitTimer != null)
                waitTimer.value = 1 - (babyMakingCDTimer / babyMakingCD);
                if (babyMakingCDTimer <= 0f && makeBabyButton != null)
                {
                    makeBabyButton.gameObject.SetActive(true); // Show makeBabyButton again
                    waitTimer.gameObject.SetActive(false);
                    
                }
            }
        }
    }

    public void releaseWorker()
    {
        if (!isMakingBaby)
        {
            villi.releaseWorker();
        }
    }

    public void upgradeCostCheck()
    {
        if (realLevel >= houseInfo.bInfo.upgradeCosts.Count)
        {
            Debug.Log("Max upgrade level reached.");
            return;
        }

        // Check resources
        for (int e = 0; e < houseInfo.bInfo.upgradeCosts[realLevel].costs.Count; e++)
        {
            var costEntry = houseInfo.bInfo.upgradeCosts[realLevel].costs[e];
            if (costEntry.cost > resourceManager.instance.GetResource(costEntry.resource.name))
            {
                Debug.Log("Not enough resources to upgrade");
                return;
            }
        }

        // Deduct resources
        for (int e = 0; e < houseInfo.bInfo.upgradeCosts[realLevel].costs.Count; e++)
        {
            var costEntry = houseInfo.bInfo.upgradeCosts[realLevel].costs[e];
            resourceManager.instance.ChangeResource(costEntry.resource.name, -costEntry.cost, this.transform);
        }

        Upgrade();
    }

    private void Upgrade()
    {
        realLevel += 1;
        maxPopulation += upgradeInc;
        lvlText.text = (realLevel + 1).ToString();
        resourceManager.instance.ChangeResource("MaxPopulation", upgradeInc);
    }

    public void makeBaby()
    {
        if (resourceManager.instance.GetResource("Population") + 1 > resourceManager.instance.GetResource("MaxPopulation"))
        {
            return;
        }
        if (villi.villagersWorking.Count == 2 && !isMakingBaby && babyMakingCDTimer <= 0f)
        {
            Debug.Log("Is making baby");
            
            isMakingBaby = true;
            babyMakeDurationTimer = babyMakeDuration;

            // UI changes
            if (makeBabyButton != null) makeBabyButton.gameObject.SetActive(false);
            if (waitTimer != null)
            {
                waitTimer.gameObject.SetActive(true);
                waitTimer.value = 0f;
            }
        }
    }

    private void FinishBabyMaking()
    {
        isMakingBaby = false;
        babyMakingCDTimer = babyMakingCD;

        // Hide slider
        if (waitTimer != null) waitTimer.gameObject.SetActive(true);

       
        
        Instantiate(villager);
        

        // Example: resourceManager.instance.ChangeResource("Population", 1);
    }
    
}
