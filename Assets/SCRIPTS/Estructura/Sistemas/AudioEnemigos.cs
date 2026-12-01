using UnityEngine;

public class AudioEnemigos : MonoBehaviour
{
    [Header("Sonidos de muerte")]
    [SerializeField] private AudioClip sonidoMiniBot;
    [SerializeField] private AudioClip sonidoToxicBot;
    [SerializeField] private BaseEnemy enemigo;

    private AudioSource reproductorAudio;

    private void Awake()
    {
        reproductorAudio = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        BaseEnemy.OnEnemyKilled += ReproducirSonidoMuerte;
    }

    private void OnDisable()
    {
        BaseEnemy.OnEnemyKilled -= ReproducirSonidoMuerte;
    }

    private void ReproducirSonidoMuerte()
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
        /*
        else if (enemigo is ToxicBot)
        {
            if (sonidoToxicBot != null)
            {
                reproductorAudio.PlayOneShot(sonidoToxicBot);
            }
        }
        */
    }
}