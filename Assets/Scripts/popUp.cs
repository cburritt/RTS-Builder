using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class popUp : MonoBehaviour
{
    public TextMeshPro textpopUp;
    public Image img;

    public float maxFadeTimer = 1f;
    public float fadeSpeed = 1f;
    private float fadeTimer;
    private Color fadeTextColor;
    private Color fadeImageColor;

    void LateUpdate()
    {
        // Make popup face camera
        if (Camera.main != null)
        {
            transform.LookAt(
                transform.position + Camera.main.transform.rotation * Vector3.forward,
                Camera.main.transform.rotation * Vector3.up
            );
        }

        fadeTimer -= Time.deltaTime;

        if (fadeTimer < 0)
        {
            // Fade text
            fadeTextColor.a -= fadeSpeed * Time.deltaTime;
            textpopUp.color = fadeTextColor;

            // Fade image
            fadeImageColor.a -= fadeSpeed * Time.deltaTime;
            img.color = fadeImageColor;
        }

        if (fadeTimer < -fadeSpeed - maxFadeTimer)
        {
            Destroy(this.gameObject);
        }
    }

    public void initialize(Sprite newImage, float amt)
    {
        img.sprite = newImage;
        textpopUp.text = "+" + amt.ToString();

        fadeTextColor = textpopUp.color;
        fadeImageColor = img.color;

        fadeTimer = maxFadeTimer; // start fade timer
    }
}
