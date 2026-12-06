
using UnityEngine;

public class BirdbotAnimatorController : MonoBehaviour
{
    public Animator controller;

    private void OnEnable()
    {
        InputBirdbotController.Fly += ActivateFlyAnimation;
        BirdbotInputController.OnHit += ActivateHitAnimation;
        InputBirdbotController.FlyAway += ActivateFlyAwayAnimation;
        InputBirdbotController.Jump += ActivateJumpAnimation;
        ManagerInputController.BirdAppears += ActivateAppearsAnim;
    }

    private void OnDisable()
    {
        InputBirdbotController.Fly -= ActivateFlyAnimation;
        BirdbotInputController.OnHit -= ActivateHitAnimation;
        InputBirdbotController.FlyAway -= ActivateFlyAwayAnimation;
        InputBirdbotController.Jump -= ActivateJumpAnimation;
        ManagerInputController.BirdAppears -= ActivateAppearsAnim;
    }

    private void ActivateFlyAnimation(Vector2 moveInput)
    {
        if (controller == null) return;

        controller.SetBool("IsBMoving", moveInput.x != 0);
        Debug.Log("IsBMoving" + moveInput.x);

        GetComponent<SpriteRenderer>().flipX = moveInput.x == -1;
    }

    private void ActivateJumpAnimation()
    {
        if (controller == null) return;

        controller.SetTrigger("OnJump");
    }

    private void ActivateHitAnimation()
    {
        if (controller == null) return;

        controller.SetTrigger("OnHit");
    }

    private void ActivateFlyAwayAnimation()
    {
        if (controller == null) return;

        controller.SetTrigger("FinishRide");
    }

    private void ActivateAppearsAnim()
    {
        if (controller == null) return;

        controller.SetTrigger("BirdAppears");
    }
}
