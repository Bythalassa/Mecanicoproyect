
using UnityEngine;

public class AudioEnemigos : MonoBehaviour
{
    [Header("Sonidos de muerte")]
    [SerializeField] private AudioClip sonidoMiniBot;
    [SerializeField] private AudioClip sonidoToxicBot;

    [Header("Sonidos de ataque")]
    [SerializeField] private AudioClip sonidoLaser;
    [SerializeField] private AudioClip sonidoElectrico;

    private AudioSource reproductorAudio;

    private void Awake()
    {
        reproductorAudio = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        BaseEnemy.OnEnemyKilled += ReproducirSonidoMuerte;
        BaseEnemy.OnEnemyAttacked += ReproducirSonidoAtaque;
    }

    private void OnDisable()
    {
        BaseEnemy.OnEnemyKilled -= ReproducirSonidoMuerte;
        BaseEnemy.OnEnemyAttacked -= ReproducirSonidoAtaque;
    }

    // SONIDOS DE MUERTE
    private void ReproducirSonidoMuerte(BaseEnemy enemigo)
    {
        if (reproductorAudio == null || enemigo == null)
            return;

        if (enemigo is MiniBot)
        {
            if (sonidoMiniBot != null)
            {
                reproductorAudio.PlayOneShot(sonidoMiniBot);
            }
        }
        else if (enemigo is ToxicBot)
        {
            if (sonidoToxicBot != null)
            {
                reproductorAudio.PlayOneShot(sonidoToxicBot);
            }
        }
    }

    // SONIDOS DE ATAQUE
    private void ReproducirSonidoAtaque(BaseEnemy enemigo)
    {
        if (reproductorAudio == null || enemigo == null)
            return;

        if (enemigo is ToxicBot)
        {
            if (sonidoLaser != null)
            {
                reproductorAudio.PlayOneShot(sonidoLaser);
            }
        }
        else if (enemigo is MiniBot)
        {
            if (sonidoElectrico != null)
            {
                reproductorAudio.PlayOneShot(sonidoElectrico);
            }
        }
    }
}
