using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class harvestObject : MonoBehaviour
{
    public harvestObjectScriptableObject h;
    public villageInteractableWork interactable;
    [Header("UI")]
    public Slider slider;
    public Button button;
    public void Harvest()
    {
                           
        if (interactable.villagersWorking.Count >= interactable.maxWorkers)//checks if it has enough workers 
        {
            button.gameObject.SetActive(false); // Hide the button
            slider.gameObject.SetActive(true);  // Show the slider
            slider.maxValue = h.harvestTime;    // Set slider max to harvest time
            slider.value = 0;// Reset slider
            StartCoroutine(HarvestWithDelay());
        }
        else
        {
            Debug.Log("Not enough workers");
        }
        
    }

    private IEnumerator HarvestWithDelay()
    {
        float elapsed = 0f;
        slider.value = 0;
        while (elapsed < h.harvestTime)
        {
            elapsed += Time.deltaTime;
            slider.value = Mathf.Min(elapsed, h.harvestTime);
            yield return null;
        }
        for (int i = 0; i < h.resourceAmount.Count; i++)
        {
            resourceManager.instance.ChangeResource(h.resourceAmount[i].resource.name, (int)h.resourceAmount[i].amount);
            Debug.Log(h.resourceAmount[i].resource.name + " " + h.resourceAmount[i].amount);
            destroy();
            

        }
    }
    public void destroy()
    {
        if (h.harvestParticles != null)
        {
            Instantiate(h.harvestParticles, this.transform, false);
            //play animation

        }
        Destroy(this.gameObject);

    }
}
