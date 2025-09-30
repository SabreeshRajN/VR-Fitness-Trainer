using UnityEngine;

public class TrainerController : MonoBehaviour // <-- This is the important part!
{
    // A variable to hold the Animator component
    private Animator animator;

    // This function is called when the object first comes into existence
    void Start()
    {
        // Get the Animator component that is on the same GameObject as this script
        animator = GetComponent<Animator>();
    }

    // This function will be called by our "Perform Situp" button
    public void PerformSitup()
    {
        animator.SetTrigger("DoSitup");
    }

    // This function will be called by our "Perform Crunch" button
    public void PerformCrunch()
    {
        animator.SetTrigger("DoCrunch");
    }

    // This function will be called by our "Perform Squat" button
    public void PerformSquat()
    {
        animator.SetTrigger("DoSquat");
    }

    // This function will be called by our "Perform Pushup" button
    public void PerformPushup()
    {
        animator.SetTrigger("DoPushup");
    }

    // This function will be called by our "Perform Plank" button
    public void PerformPlank()
    {
        animator.SetTrigger("DoPlank");
    }

    // This function will be called by our "Perform Pistol" button
    public void PerformPistol()
    {
        animator.SetTrigger("DoPistol");
    }
}