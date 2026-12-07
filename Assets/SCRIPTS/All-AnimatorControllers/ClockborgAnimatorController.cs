
using System;
using UnityEngine;

public class ClockborgAnimatorController : MonoBehaviour
{
    public Animator controller;
    [SerializeField] private ClockborgInputController inputController;

    private void Update()
    {
        controller.SetBool("IsParedNear", inputController.isParedNear);
    }

    private void OnEnable()
    {
        ClockborgInputController.OnLand += SetGroundAnimation;
        InputClockborgController.OnMovement += PlayMoveAnimation;
        InputClockborgController.OnCBShortJump += PlayJumpAnimation;
        InputClockborgController.OnCBPunchImpulse += PlayPunchJumpAnimation;
        ClockborgInputController.OnSpin += PlaySpinAnimation;
        ClockborgInputController.OnHit += PlayHitAnimation;
        InputClockborgController.OnCallBirdbot += PlayCallAnimation;
    }

    private void OnDisable()
    {
        ClockborgInputController.OnLand -= SetGroundAnimation;
        InputClockborgController.OnMovement -= PlayMoveAnimation;
        InputClockborgController.OnCBShortJump -= PlayJumpAnimation;
        InputClockborgController.OnCBPunchImpulse -= PlayPunchJumpAnimation;
        ClockborgInputController.OnSpin -= PlaySpinAnimation;
        ClockborgInputController.OnHit -= PlayHitAnimation;
        InputClockborgController.OnCallBirdbot -= PlayCallAnimation;
    }

    private void SetGroundAnimation(bool value)
    {
        if (controller == null) return;
        controller.SetBool("OnLand", value);
    }

    private void PlayMoveAnimation(Vector2 moveInput)
    {
        if (inputController.isParedNear)
        {
            controller.SetBool("IsMoving", false);
            return;
        }

        if (controller == null) return;

        controller.SetBool("IsMoving", moveInput.x != 0);

        GetComponent<SpriteRenderer>().flipX = moveInput.x == -1;
    }

    private void PlayJumpAnimation()
    {
        if (inputController.isParedNear) return;
        if (controller == null) return;
        controller.SetTrigger("OnJump");
    }

    private void PlayPunchJumpAnimation()
    {
        if (inputController.isParedNear) return;
        if (controller == null) return;
        controller.SetTrigger("OnCBPunchImpulse");
    }

    private void PlaySpinAnimation(bool value)
    {
        if (controller == null) return;
        controller.SetBool("IsSpining", value);
    }

    private void PlayCallAnimation()
    {
        if (controller == null) return;
        controller.SetTrigger("IsCalled");
    }

    private void PlayHitAnimation()
    {
        if (controller == null) return;
        controller.SetTrigger("OnHit");
    }
}
