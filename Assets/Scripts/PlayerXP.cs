using UnityEngine;
using TMPro;

public class PlayerXP : MonoBehaviour
{
    [Header("Configuración de Experiencia")]
    public int currentXP = 0;

    [Header("Interfaz de Usuario (UI)")]
    public TextMeshProUGUI xpText; 

    void Start()
    {
        ActualizarTextoXP();
    }

    public void AddXP(int amount)
    {
        currentXP += amount;
        ActualizarTextoXP();
    }

    public void ActualizarTextoXP()
    {
        if (xpText != null)
        {
            xpText.text = "XP: " + currentXP;
        }
    }
}