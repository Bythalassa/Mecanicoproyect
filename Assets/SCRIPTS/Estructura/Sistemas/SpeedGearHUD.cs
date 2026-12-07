
using UnityEngine;
using UnityEngine.UI;

public class SpeedGearHUD : MonoBehaviour
{
    [Header("Barra de Speed Gear")]
    [SerializeField] private Image barraDuracion;

    [Header("Seguimiento del personaje")]
    [SerializeField] private Vector3 desplazamiento = new Vector3(0f, 3f, 0f);

    private ManagerInputController managerPersonajes;
    private Canvas canvasHUD;

    private void Awake()
    {
        canvasHUD = GetComponent<Canvas>();

        if (canvasHUD != null)
        {
            canvasHUD.enabled = false;
        }
    }

    private void Start()
    {
        managerPersonajes = FindFirstObjectByType<ManagerInputController>();
    }

    private void OnEnable()
    {
        SpeedGearManager.OnProgresoDuracionCambiado += ActualizarBarra;
        SpeedGearManager.OnProgresoCooldownCambiado += ActualizarBarra;

        if (barraDuracion != null)
        {
            if (SpeedGearManager.EstaEnCooldown)
            {
                barraDuracion.fillAmount = SpeedGearManager.ProgresoCooldown;
            }
            else
            {
                barraDuracion.fillAmount = SpeedGearManager.ProgresoDuracion;
            }
        }
    }

    private void OnDisable()
    {
        SpeedGearManager.OnProgresoDuracionCambiado -= ActualizarBarra;
        SpeedGearManager.OnProgresoCooldownCambiado -= ActualizarBarra;
    }

    private void LateUpdate()
    {
        bool mostrarBarra = SpeedGearManager.EstaDesbloqueado;

        if (canvasHUD != null && canvasHUD.enabled != mostrarBarra)
        {
            canvasHUD.enabled = mostrarBarra;
        }

        if (managerPersonajes == null)
            return;

        GameObject personaje = managerPersonajes.PersonajeActivo;

        if (personaje != null)
        {
            transform.position = personaje.transform.position + desplazamiento;
        }
    }

    private void ActualizarBarra(float progreso)
    {
        if (barraDuracion != null)
        {
            barraDuracion.fillAmount = progreso;
        }
    }
}
