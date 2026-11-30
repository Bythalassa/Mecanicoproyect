using UnityEngine;

public class MiniBotAnimatorController : MonoBehaviour
{
    public Animator controller;
    private MiniBot miniBot;

    private void Awake()
    {
        miniBot = GetComponent<MiniBot>();
    }

    private void OnEnable()
    {
        miniBot.OnJump += Jump;
        miniBot.MiniBotIsMoving += Move;
        miniBot.OnIdle += SetIdleAnimation;
    }

    private void OnDisable()
    {
        miniBot.OnJump -= Jump;
        miniBot.MiniBotIsMoving -= Move;
        miniBot.OnIdle -= SetIdleAnimation;
    }

    private void SetIdleAnimation()
    { controller.SetTrigger("OnIdle"); }

    private void Move(Vector2 direccion)
    {
        if (direccion.x != 0)
            controller.SetBool("IsMoving", true);
        else
            controller.SetBool("IsMoving", false);

        controller.SetBool("IsMoving", direccion.x != 0 ? true : false);
        GetComponent<SpriteRenderer>().flipX = (direccion.x == -1) ? true : false;
    }

    private void Jump()
    {
        controller.SetTrigger("OnJump");
    }

}
