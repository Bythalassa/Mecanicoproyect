using UnityEngine;
using TMPro;

public class HUDMunicionPlayer : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private TMP_Text textoAMMO;

    private void OnEnable()
    {
        DisparoBasico2D.OnMunicionCambiada += ActualizarAMMO;
    }

    private void OnDisable()
    {
        DisparoBasico2D.OnMunicionCambiada -= ActualizarAMMO;
    }

    private void ActualizarAMMO(int municionActual, int municionMaxima)
    {
        if (textoAMMO != null)
        {
            textoAMMO.text =
                "AMMO: " + municionActual + "/" + municionMaxima;
        }
    }
}