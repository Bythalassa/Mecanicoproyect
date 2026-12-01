using UnityEngine;
using TMPro;

public class HUDSpeedGear : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private TMP_Text textoSpeedGear;

    private void OnEnable()
    {
        SpeedGearManager.OnSpeedGearCambiado += ActualizarEstado;

        ActualizarEstado(SpeedGearManager.EstaActivo);
    }

    private void OnDisable()
    {
        SpeedGearManager.OnSpeedGearCambiado -= ActualizarEstado;
    }

    private void ActualizarEstado(bool estaActivo)
    {
        if (textoSpeedGear != null)
        {
            if (estaActivo)
                textoSpeedGear.text = "SPEED GEAR: ACTIVADO";
            else
                textoSpeedGear.text = "SPEED GEAR: DESACTIVADO";
        }
    }
}