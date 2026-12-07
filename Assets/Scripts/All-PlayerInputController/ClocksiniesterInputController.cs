
using System;
using UnityEngine;
using MoreMountains.Feedbacks;

public class ClocksiniesterInputController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 8f;
    public float jumpForce = 7f;
    public float punchForce = 19f;

    [Header("Ground Check")]
    public bool isGrounded;
    public float MoveInput;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Spin")]
    [SerializeField] private int SpinForce = 20;
    private bool canSpin2;
    private bool airPunchUsed;

    [SerializeField] private float jumpCutMultiplier = 2f;

    private Rigidbody2D rb;

    [Header("Audio Punch Impulse")]
    [SerializeField] private MMF_Player punchImpulseFeedback;

    [Header("Audio Rodar")]
    [SerializeField] private MMF_Player rollFeedback;

    public static event Action OnCSHit;
    public static event Action<bool> OnGround;
    public static Action<bool> OnCSSpin;

    [Header("Combat")]
    public Transform puntoDisparo;
    public float AttackRadius;
    [SerializeField] private GameObject balaMetalicaPrefab;

    [SerializeField] private float bulletSpeed = 10f;
    private Vector2 aimDir = Vector2.right;

    private MMF_Player mmfPlayer;

    [Header("BreakWall")]
    [SerializeField] private LayerMask destructible = ~0;
    [SerializeField] private float ImpactRadious = 1.75f;
    [SerializeField] private Vector2 offsetImpacto = Vector2.zero;
    [SerializeField] private bool escalarConTransform = false;
    private bool canBreak;

    [Header("Pared Check")]
    [SerializeField] private Transform headCollisiomPared;
    [SerializeField] private float ParedCheckRadius = 2f;

    [SerializeField] private LayerMask paredRodarLayer;
    public bool isParedNear;
    private bool canPunchImpulse = true;

    private Vector2 CentroImpacto => (Vector2)transform.position + offsetImpacto;

    private float RadioReal => escalarConTransform
    ? ImpactRadious * (transform.lossyScale.x < 0 ? -transform.lossyScale.x : transform.lossyScale.x)
    : ImpactRadious;

    private void OnEnable()
    {
        InputClocksiniesterController.OnWalkUpsidedown += Move;
        InputClocksiniesterController.OnCSShortJump += Jump;
        InputClocksiniesterController.OnPunchImpulse += PunchImpulse;
        InputClocksiniesterController.OnPunchImpulseFinish += StopPunchImpulse;
        InputClocksiniesterController.OnCSSpin += Spin;
        InputClocksiniesterController.OnAttack += Attack;
        InputClocksiniesterController.OnSpeedGear += SpeedGear;
        InputClocksiniesterController.OnCSSpinFinish += StopSpinAnimation;
        AimController.OnAim += UpdateAim;

        MoveInput = InputClocksiniesterController.GetActualWalkDir().x;
    }

    private void OnDisable()
    {
        InputClocksiniesterController.OnWalkUpsidedown -= Move;
        InputClocksiniesterController.OnCSShortJump -= Jump;
        InputClocksiniesterController.OnPunchImpulse -= PunchImpulse;
        InputClocksiniesterController.OnPunchImpulseFinish -= StopPunchImpulse;
        InputClocksiniesterController.OnCSSpin -= Spin;
        InputClocksiniesterController.OnAttack -= Attack;
        InputClocksiniesterController.OnSpeedGear -= SpeedGear;
        InputClocksiniesterController.OnCSSpinFinish -= StopSpinAnimation;
        AimController.OnAim -= UpdateAim;

        MoveInput = InputClocksiniesterController.GetActualWalkDir().x;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mmfPlayer = GetComponent<MMF_Player>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(MoveInput * speed, rb.linearVelocity.y);

        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        Collider2D hitPared = Physics2D.OverlapCircle(headCollisiomPared.position, ParedCheckRadius, paredRodarLayer);
        bool Parednear = hitPared != null;

        if (grounded != isGrounded)
        {
            isGrounded = grounded;

            if (grounded)
                airPunchUsed = false;

            OnGround?.Invoke(grounded);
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
        if (!canPunchImpulse) return;
        if (!isGrounded) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        if (rb.linearVelocity.y <= 0 || !isGrounded)
        {
            rb.AddForce(Vector2.down * rb.linearVelocity.y * (1 - jumpCutMultiplier), ForceMode2D.Impulse);
        }
    }

    private void PunchImpulse()
    {

        if (!canPunchImpulse) return;
        if (!isGrounded && airPunchUsed) return;
        if (!isGrounded) airPunchUsed = true;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(Vector2.up * punchForce, ForceMode2D.Impulse);
        canBreak = true;

        if (punchImpulseFeedback != null)
        {
            punchImpulseFeedback.PlayFeedbacks();
        }
    }

    private void StopPunchImpulse()
    {
        canBreak = false;
    }

    private void Spin()
    {
        canSpin2 = true;
        rb.AddForce(new Vector2(MoveInput * SpinForce, 5f), ForceMode2D.Force);

        if (rollFeedback != null)
        {
            rollFeedback.PlayFeedbacks();
        }

        OnCSSpin?.Invoke(true);
    }

    private void StopSpinAnimation()
    {
        canSpin2 = false;

        if (rollFeedback != null)
        {
            rollFeedback.StopFeedbacks();
        }

        OnCSSpin?.Invoke(false);
    }

    private void RomperMuro()
    {
        Collider2D[] Coll = Physics2D.OverlapCircleAll(CentroImpacto, RadioReal, destructible);

        foreach (Collider2D coll in Coll)
        {
            if (coll.gameObject.GetComponent<IBreakWall>() != null)
            {
                coll.gameObject.GetComponent<IBreakWall>().AttackWall();
            }
        }
    }

    private void UpdateAim(Vector2 dir)
    {
        aimDir = dir;
    }

    private void Attack()
    {
        Debug.Log($"puntoDisparo: {puntoDisparo.name} | pos: {puntoDisparo.transform.position} | jugador: {transform.position}", puntoDisparo);

        Collider2D[] Coll = Physics2D.OverlapCircleAll(puntoDisparo.transform.position, AttackRadius);

        GameObject bullet = Instantiate(balaMetalicaPrefab, puntoDisparo.transform.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = aimDir * bulletSpeed;

        if (mmfPlayer != null)
        {
            mmfPlayer.PlayFeedbacks();
        }

        foreach (Collider2D coll in Coll)
        {
            if (coll.gameObject.GetComponent<IDamageable>() != null)
            {
                coll.gameObject.GetComponent<IDamageable>().TakeDamage(4);
            }
        }
    }

    private void SpeedGear()
    {
        Collider2D[] Coll = Physics2D.OverlapCircleAll(transform.position, AttackRadius);

        foreach (Collider2D coll in Coll)
        {
            if (coll.gameObject.GetComponent<ISlowdownable>() != null)
            {
                coll.gameObject.GetComponent<ISlowdownable>().Slowdown();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<ProyectilEnemigoSpeedGear2D>() != null)
        {
            OnCSHit?.Invoke();
        }
    }
}
