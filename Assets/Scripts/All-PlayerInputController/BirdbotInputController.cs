
using System;
using UnityEngine;
using MoreMountains.Feedbacks;

public class BirdbotInputController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 13f;
    public float MoveInput;
    public float jumpForce = 6;

    [Header("Sonido de vuelo")]
    [SerializeField] private MMF_Player sonidoVuelo;

    private bool sonidoVueloActivo = false;

    private Rigidbody2D rb;

    public static event Action OnHit;
    public static event Action BirdAppears2;

    private void OnEnable()
    {
        InputBirdbotController.Fly += OnFly;
        InputBirdbotController.FlyAway += FinishRide;
        InputBirdbotController.Jump += OnJump;
        ManagerInputController.BirdAppears += BirdAppearsDos;
    }

    private void OnDisable()
    {
        InputBirdbotController.Fly -= OnFly;
        InputBirdbotController.FlyAway -= FinishRide;
        InputBirdbotController.Jump -= OnJump;
        ManagerInputController.BirdAppears -= BirdAppearsDos;

        if (sonidoVuelo != null)
        {
            sonidoVuelo.StopFeedbacks();
            sonidoVueloActivo = false;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(MoveInput * speed, rb.linearVelocity.y);
    }

    private void OnFly(Vector2 input)
    {
        MoveInput = input.x;
    }

    private void OnJump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        if (sonidoVuelo != null && !sonidoVueloActivo)
        {
            sonidoVuelo.PlayFeedbacks();
            sonidoVueloActivo = true;
        }
    }

    private void BirdAppearsDos()
    {
        BirdAppears2?.Invoke();
    }

    private void FinishRide()
    {
        if (sonidoVuelo != null && sonidoVueloActivo)
        {
            sonidoVuelo.StopFeedbacks();
            sonidoVueloActivo = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<ProyectilEnemigoSpeedGear2D>() != null)
        {
            OnHit?.Invoke();
        }
    }
}
