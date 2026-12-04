using UnityEngine;

public class LinternaVR : MonoBehaviour
{
    [Header("Luz y efectos")]
    [SerializeField] private Light luzLinterna;
    [SerializeField] private bool encendidaAlIniciar = false;
    [SerializeField] private bool alternarAlActivar = false;

    [Header("Audio opcional")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clipEncender;
    [SerializeField] private AudioClip clipApagar;

    private bool estaEncendida;

    private void Awake()
    {
        if (luzLinterna == null)
        {
            luzLinterna = GetComponentInChildren<Light>(true);
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        estaEncendida = encendidaAlIniciar;
        AplicarEstadoLuz(reproducirSonido: false);
    }

    // Conectar a EventosAgarre -> Al Activar
    public void ActivarLinterna()
    {
        if (alternarAlActivar)
        {
            estaEncendida = !estaEncendida;
        }
        else
        {
            estaEncendida = true;
        }

        AplicarEstadoLuz(reproducirSonido: true);
    }

    // Conectar a EventosAgarre -> Al Desactivar
    public void DesactivarLinterna()
    {
        if (alternarAlActivar) return;

        estaEncendida = false;
        AplicarEstadoLuz(reproducirSonido: true);
    }

    private void AplicarEstadoLuz(bool reproducirSonido)
    {
        if (luzLinterna != null)
        {
            luzLinterna.enabled = estaEncendida;
        }

        if (!reproducirSonido || audioSource == null) return;

        AudioClip clip = estaEncendida ? clipEncender : clipApagar;
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}