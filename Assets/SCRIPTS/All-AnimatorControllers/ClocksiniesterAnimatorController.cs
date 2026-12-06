
using UnityEngine;

public class ClocksiniesterAnimatorController : MonoBehaviour
{
    public Animator controller;
    [SerializeField] private ClocksiniesterInputController inputController;


    void Start()
    {
        ClocksiniesterInputController.OnGround += SetGroundAnimation;
        InputClocksiniesterController.OnWalkUpsidedown += PlayMoveAnimation;
        InputClocksiniesterController.OnCSShortJump += PlayJumpAnimation;
        InputClocksiniesterController.OnPunchImpulse += PlayPunchImpulseAnimation;
        ClocksiniesterInputController.OnCSSpin += PlaySpinAnimation;
        InputClocksiniesterController.OnAttack += PlayAttackAnimation;       //puede que el timbre lo que active script(????        
        InputClocksiniesterController.OnSpeedGear += PlaySpeedGearAnimation; //puede que el timbre lo que active script(?   ????     
        ClocksiniesterInputController.OnCSHit += PlayHitAnimation;
    }

    private void Update()
    {
        controller.SetBool("IsParedNear", inputController.isParedNear);
    }

    private void SetGroundAnimation(bool value)
    {
        controller.SetBool("OnLand", value);
    }

    private void PlayMoveAnimation(Vector2 moveInput)
    {
        if (inputController.isParedNear)
        {
            controller.SetBool("IsCSMoving", false);
            return;
        }
        
        if (moveInput.x != 0)
            controller.SetBool("IsCSMoving", true);
        else
            controller.SetBool("IsCSMoving", false);

        controller.SetBool("IsCSMoving", moveInput.x != 0 ? true : false);
        GetComponent<SpriteRenderer>().flipX = (moveInput.x == -1) ? true : false;
    }

    private void PlayJumpAnimation()
    {
        if (inputController.isParedNear) return;
        controller.SetTrigger("OnJump");
    }
    private void PlayPunchImpulseAnimation()
    {
        if (inputController.isParedNear) return;
        controller.SetTrigger("OnCSPunchImpulse");
    }

    private void PlaySpinAnimation(bool value)
    {
        controller.SetBool("IsSpining", value);
    }

    private void PlayAttackAnimation()
    {
        controller.SetTrigger("OnAttack");
    }

    private void PlaySpeedGearAnimation()
    {
        controller.SetTrigger("OnSpeedGear");
    }

    private void PlayHitAnimation()
    {
        controller.SetTrigger("OnHit");
    }

    //ON DEATH cocinandose todavia no puede morir el player


}
