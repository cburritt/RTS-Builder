using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // Add this for the new Input System

public class cameraController : MonoBehaviour
{
    public float minY = -20f; // Minimum Z position
    public float maxY = 20f;  // Maximum Z position
    public float smoothTime = 0.2f; // Smoothing time

    private float targetY;
    private float velocityY = 0f;
    private float scrollValue = 0f;
    public float cameraSpeed = 0.1f; // Speed of camera movement
    public float rotationSpeed = 50f; // Speed of rotation
    public float maxrotation = 90f; // Maximum rotation angle
    public float minrotation = 0f; // Minimum rotation angle
    
    public GameObject pivot; 


    void Start()
    {
        targetY = transform.position.y;
    }

    void Update()
    {
        // Get scroll value from the new Input System
        scrollValue = Mouse.current.scroll.ReadValue().y;

        if (scrollValue != 0f)
        {
            targetY -= scrollValue * cameraSpeed; // Use cameraSpeed for sensitivity
            targetY = Mathf.Clamp(targetY, minY, maxY);
        }

        float newY = Mathf.SmoothDamp(transform.position.y, targetY, ref velocityY, smoothTime);

        // WASD movement
        Vector3 move = Vector3.zero;
        if (Keyboard.current.wKey.isPressed) move += Vector3.forward;
        if (Keyboard.current.sKey.isPressed) move += Vector3.back;
        if (Keyboard.current.aKey.isPressed) move += Vector3.left;
        if (Keyboard.current.dKey.isPressed) move += Vector3.right;
        //rotation
        if (Keyboard.current.eKey.isPressed) 
        {
            float currentX = pivot.transform.localEulerAngles.x;
            if (currentX > 180f) currentX -= 360f;
            float newX = Mathf.Clamp(currentX + rotationSpeed * Time.deltaTime, minrotation, maxrotation);
            pivot.transform.localEulerAngles = new Vector3(newX, pivot.transform.localEulerAngles.y, pivot.transform.localEulerAngles.z);
        }
        if (Keyboard.current.qKey.isPressed) 
        {
            float currentX = pivot.transform.localEulerAngles.x;
            if (currentX > 180f) currentX -= 360f;
            float newX = Mathf.Clamp(currentX - rotationSpeed * Time.deltaTime, minrotation, maxrotation);
            pivot.transform.localEulerAngles = new Vector3(newX, pivot.transform.localEulerAngles.y, pivot.transform.localEulerAngles.z);
        }

        float moveSpeed = 5f; // You can expose this as a public variable if desired
        move *= moveSpeed * Time.deltaTime;

        transform.position += new Vector3(move.x, 0, move.z);
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
