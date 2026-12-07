
using UnityEngine;

public class ClocksiniesterAnimatorController : MonoBehaviour
{
    public Animator controller;
    [SerializeField] private ClocksiniesterInputController inputController;
    private void Update()
    {
        controller.SetBool("IsParedNear", inputController.isParedNear);
    }

    private void OnEnable()
    {
        ClocksiniesterInputController.OnGround += SetGroundAnimation;
        InputClocksiniesterController.OnWalkUpsidedown += PlayMoveAnimation;
        InputClocksiniesterController.OnCSShortJump += PlayJumpAnimation;
        InputClocksiniesterController.OnPunchImpulse += PlayPunchImpulseAnimation;
        ClocksiniesterInputController.OnCSSpin += PlaySpinAnimation;
        InputClocksiniesterController.OnAttack += PlayAttackAnimation;
        SpeedGearManager.OnSpeedGearCambiado += PlaySpeedGearAnimation;
        ClocksiniesterInputController.OnCSHit += PlayHitAnimation;
    }

    private void OnDisable()
    {
        ClocksiniesterInputController.OnGround -= SetGroundAnimation;
        InputClocksiniesterController.OnWalkUpsidedown -= PlayMoveAnimation;
        InputClocksiniesterController.OnCSShortJump -= PlayJumpAnimation;
        InputClocksiniesterController.OnPunchImpulse -= PlayPunchImpulseAnimation;
        ClocksiniesterInputController.OnCSSpin -= PlaySpinAnimation;
        InputClocksiniesterController.OnAttack -= PlayAttackAnimation;
        SpeedGearManager.OnSpeedGearCambiado -= PlaySpeedGearAnimation;
        ClocksiniesterInputController.OnCSHit -= PlayHitAnimation;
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
            controller.SetBool("IsCSMoving", false);
            return;
        }

        if (controller == null) return;

        controller.SetBool("IsCSMoving", moveInput.x != 0);

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();

        if (sprite != null)
        {
            sprite.flipX = moveInput.x == -1;
        }
    }

    private void PlayJumpAnimation()
    {
        if (inputController.isParedNear) return;
        if (controller == null) return;

        controller.SetTrigger("OnJump");
    }

    private void PlayPunchImpulseAnimation()
    {
        if (inputController.isParedNear) return;
        if (controller == null) return;

        controller.SetTrigger("OnCSPunchImpulse");
    }

    private void PlaySpinAnimation(bool value)
    {
        if (controller == null) return;

        controller.SetBool("IsSpining", value);
    }

    private void PlayAttackAnimation()
    {
        if (controller == null) return;

        controller.SetTrigger("OnAttack");
    }

    private void PlaySpeedGearAnimation(bool estaActivo)
    {
        if (controller == null || !estaActivo) return;

        controller.SetTrigger("OnSpeedGear");
    }

    private void PlayHitAnimation()
    {
        if (controller == null) return;

        controller.SetTrigger("OnCSHit");
    }
}
