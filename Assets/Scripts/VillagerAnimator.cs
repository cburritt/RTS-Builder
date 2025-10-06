using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class VillagerAnimator : MonoBehaviour
{
    public Animator animator;

    public void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        
    }
    public void Start()
    {
        
    }

    public void Walk()
    {
        Debug.Log("getting called");
        // Set "isWalking" parameter to true
        animator.SetBool("isWalking", true);
        animator.SetBool("isIdle", false);
    }

    public void Idle()
    {
        // Set "isWalking" parameter to false
        animator.SetBool("isWalking", false);
        animator.SetBool("isIdle", true);
    }
}
