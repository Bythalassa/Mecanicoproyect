
using UnityEngine;
using TMPro;

public class HUDXPPlayer : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private TMP_Text textoXP;

    private void OnEnable()
    {
        SistemaXPPlayer.OnXPChanged += ActualizarXP;
    }

    private void OnDisable()
    {
        SistemaXPPlayer.OnXPChanged -= ActualizarXP;
    }

    private void ActualizarXP(int xpActual)
    {
        if (textoXP != null)
        {
            textoXP.text = "XP: " + xpActual;
        }
    }
}
