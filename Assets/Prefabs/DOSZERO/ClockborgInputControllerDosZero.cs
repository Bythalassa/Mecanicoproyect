/*
    - [ ] y.Y
*/
using System;
using UnityEngine;

public class ClockborgInputControllerDosZero : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 8f;
    public float normaljumpForce = 5f;
    public float PunchjumpForce = 9f;

    [Header("Ground Check")]
    public bool IsOnLand;
    public float MoveInput;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Jump Cut")]
    [SerializeField] private float jumpCutMultiplier = 0.1f;

    [Header("Spin")]
    [SerializeField] private int SpinForce = 20;
    private bool airPunchUsed;
    private bool canSpin;

    [Header("Pared Check")]
    [SerializeField] private Transform headCollisiomPared;
    [SerializeField] private float ParedCheckRadius = 2f;

    [SerializeField] private LayerMask paredRodarLayer;
    public bool isParedNear;
    private bool canPunchImpulse = true;

    [Header("BreakWall")]
    [SerializeField] private LayerMask destructible = ~0;
    [SerializeField] private float ImpactRadious = 1.75f;
    [SerializeField] private Vector2 offsetImpacto = Vector2.zero;
    [SerializeField] private bool escalarConTransform = false;
    private bool canBreak;

    private Vector2 CentroImpacto => (Vector2)transform.position + offsetImpacto;
    //  lossyScale es la escala final del objeto en el mundo, contando también la escala de todos sus padres.
    private float RadioReal => escalarConTransform
    ? ImpactRadious * (transform.lossyScale.x < 0 ? -transform.lossyScale.x : transform.lossyScale.x)
    : ImpactRadious;

    private Rigidbody2D rb;

    public static event Action<bool> OnLand;
    public static event Action<bool> OnSpin;
    public static event Action OnHit;
    public static event Action OnCallBirdbot;
    // public static event Action OnDeath;

  //  ClockborgAnimatorControllerDosZero ClockborgAnimatorController;

    private void OnEnable()
    {
        InputClockborgController.OnMovement += Move;
        InputClockborgController.OnCBShortJump += Jump;
        InputClockborgController.OnCBPunchImpulse += PunchImpulse;
        InputClockborgController.OnCBPunchImpulseFinish += StopPunchImpulse;
        InputClockborgController.OnCBSpin += Spin;
        InputClockborgController.OnCallBirdbot += Call;
        InputClockborgController.OnCBSpinFinish += StopSpinAnimation;


        MoveInput = InputClockborgController.GetActualWalkDir().x;
    }


    private void OnDisable()
    {
        InputClockborgController.OnMovement -= Move;
        InputClockborgController.OnCBShortJump -= Jump;
        InputClockborgController.OnCBPunchImpulse -= PunchImpulse;
        InputClockborgController.OnCBPunchImpulseFinish -= StopPunchImpulse;
        InputClockborgController.OnCBSpin -= Spin;
        InputClockborgController.OnCallBirdbot -= Call;
        InputClockborgController.OnCBSpinFinish -= StopSpinAnimation;

        MoveInput = InputClockborgController.GetActualWalkDir().x;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
       // ClockborgAnimatorController = GetComponent<ClockborgAnimatorController>();

    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(MoveInput * speed, rb.linearVelocity.y);

        if (canSpin)
            rb.AddForce(new Vector2(MoveInput * SpinForce, 0f), ForceMode2D.Force);

        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        /*Collider2D Physics2D.OverlapCircle(Vector2 punto, float radio, LayerMask capas);*/

        Collider2D hitPared = Physics2D.OverlapCircle(headCollisiomPared.position, ParedCheckRadius, paredRodarLayer);
        bool Parednear = hitPared != null;

        if (grounded != IsOnLand)
        {
            IsOnLand = grounded;

            if (grounded)
                airPunchUsed = false;

            OnLand?.Invoke(grounded);
        }

        if (Parednear != isParedNear)
        {
            isParedNear = Parednear;
            canPunchImpulse = !isParedNear;
            //canPunchImpulse es true si !isParedNear
        }

        if (canBreak)
        {
            RomperMuro();
        }
    }

    private void Move(Vector2 input)
    {
        MoveInput = input.x;
    }

    private void Jump()
    {
        if (!IsOnLand) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(Vector2.up * normaljumpForce, ForceMode2D.Impulse);

        if (rb.linearVelocity.y <= 0 || !IsOnLand)
        {
            rb.AddForce(Vector2.down * rb.linearVelocity.y * (1 - jumpCutMultiplier), ForceMode2D.Impulse);
        }
    }

    private void PunchImpulse()
    {
        if (!canPunchImpulse) return;
        if (!IsOnLand && airPunchUsed) return;
        if (!IsOnLand) airPunchUsed = true;
        canBreak = true;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(Vector2.up * PunchjumpForce, ForceMode2D.Impulse);

    }

    private void StopPunchImpulse()
    {               
        canBreak = false; 
    }


    private void Spin()
    {
        Debug.Log("SPIN ON");
        canSpin = true;
        OnSpin?.Invoke(true);
    }

    private void StopSpinAnimation()
    {
        Debug.Log("SPIN OFF");
        canSpin = false;
        OnSpin?.Invoke(false);
    }

    private void Call()
    {
        OnCallBirdbot?.Invoke();
    }

    private void RomperMuro()
    {
        foreach (Collider2D coll in Physics2D.OverlapCircleAll(CentroImpacto, RadioReal, destructible))
        {
            IBreakWall muro = coll.GetComponentInParent<IBreakWall>();
            if (muro != null) muro.AttackWall();
        }

        /*
        Collider2D[] Coll = Physics2D.OverlapCircleAll(CentroImpacto, RadioReal, destructible);

        foreach (Collider2D coll in Coll)
        {
            if (coll.gameObject.GetComponent<IBreakWall>() != null)
            {
                coll.gameObject.GetComponent<IBreakWall>().AttackWall();
            }
        }*/

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<IDamageable>() != null) 
        {
            //->b
            //->c
            OnHit?.Invoke();
            //onhit2 (ondestroy) okay.-.
        }
    }

}


