using System.Collections;
using UnityEngine;
using TMPro;

public class WeaponCtrl : MonoBehaviour
{
    [Header("Munición")]
    public int capacidadCargador = 10;
    public int municionActual = 10;
    public int municionReserva = 20;

    [Header("UI de Munición")]
    public TextMeshProUGUI textoMunicion;

    [Header("Disparo")]
    public GameObject bulletPrefab;
    public Transform spawnPoint;
    public float fireRate = 0.35f;
    private float _nextFireTime;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip fireClip;
    public AudioClip reloadClip;
    public AudioClip noAmmoClip;
    public AudioClip needAmmoClip;
    public AudioClip newAmmoClip;

    [Header("Emergencia de Munición (0 / 0)")]
    public GameObject emergencyAmmoPrefab;
    public TextMeshProUGUI emergencyWarningText;
    public Transform playerTransform;
    public float distanciaEmergencia = 1.6f;
    public float alturaEmergencia = 1.0f;
    private bool _emergencyActive = false;

    [Header("Efecto Visual de Disparo")]
    public GameObject efectoDestelloPrefab;
    public float duracionDestello = 0.1f;

    [Header("Animación Sutil de Recarga")]
    [Tooltip("Deja vacío para usar este mismo objeto o asigna el hijo con la malla")]
    public Transform objetivoVisual;
    public Vector3 offsetPosicionRecarga = new Vector3(0f, -0.02f, -0.03f);
    public Vector3 offsetRotacionRecarga = new Vector3(-12f, 0f, 0f);
    public float duracionIdaRecarga = 0.11f;
    public float duracionVueltaRecarga = 0.13f;

    private Vector3 _posInicialVisual;
    private Quaternion _rotInicialVisual;
    private Coroutine _rutinaRecarga;

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (playerTransform == null && Camera.main != null)
        {
            playerTransform = Camera.main.transform;
        }

        Transform objetivo = objetivoVisual != null ? objetivoVisual : transform;
        _posInicialVisual = objetivo.localPosition;
        _rotInicialVisual = objetivo.localRotation;

        municionActual = Mathf.Clamp(municionActual, 0, capacidadCargador);
        ActualizarTextoMunicion();

        if (emergencyWarningText != null)
        {
            emergencyWarningText.text = "";
            emergencyWarningText.gameObject.SetActive(true);
        }

        _nextFireTime = Time.time;
    }

    void Update()
    {
        if (municionActual > 0 || municionReserva > 0)
        {
            _emergencyActive = false;
            if (emergencyWarningText != null && emergencyWarningText.text != "")
            {
                emergencyWarningText.text = "";
            }
        }
    }

    public void IntentarDisparar()
    {
        if (Time.time < _nextFireTime) return;

        Transform origen = spawnPoint != null ? spawnPoint : transform;

        if (municionActual > 0)
        {
            if (efectoDestelloPrefab != null)
            {
                GameObject destello = Instantiate(efectoDestelloPrefab, origen.position, origen.rotation, origen);
                Destroy(destello, duracionDestello);
            }

            if (bulletPrefab != null)
            {
                Instantiate(bulletPrefab, origen.position, origen.rotation);
            }

            municionActual--;
            ActualizarTextoMunicion();

            if (audioSource != null && fireClip != null)
            {
                audioSource.PlayOneShot(fireClip);
            }
        }
        else
        {
            if (audioSource != null && noAmmoClip != null)
            {
                audioSource.PlayOneShot(noAmmoClip);
            }

            if (municionActual <= 0 && municionReserva <= 0 && !_emergencyActive)
            {
                TriggerAmmoEmergency();
            }
        }

        _nextFireTime = Time.time + fireRate;
    }

    public void Recargar()
    {
        if (municionActual < capacidadCargador && municionReserva > 0)
        {
            int balasNecesarias = capacidadCargador - municionActual;
            int balasAInsertar = Mathf.Min(balasNecesarias, municionReserva);

            municionActual += balasAInsertar;
            municionReserva -= balasAInsertar;

            if (audioSource != null && reloadClip != null)
            {
                audioSource.PlayOneShot(reloadClip);
            }

            if (_rutinaRecarga != null)
            {
                StopCoroutine(_rutinaRecarga);
            }
            _rutinaRecarga = StartCoroutine(AnimarRecargaSutil());

            ActualizarTextoMunicion();
        }
        else if (municionReserva <= 0)
        {
            if (audioSource != null && needAmmoClip != null)
            {
                audioSource.PlayOneShot(needAmmoClip);
            }
            Debug.Log("Need more ammo");
        }
    }

    private IEnumerator AnimarRecargaSutil()
    {
        Transform objetivo = objetivoVisual != null ? objetivoVisual : transform;
        Vector3 destinoPos = _posInicialVisual + offsetPosicionRecarga;
        Quaternion destinoRot = _rotInicialVisual * Quaternion.Euler(offsetRotacionRecarga);

        float tiempo = 0f;
        while (tiempo < duracionIdaRecarga)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tiempo / duracionIdaRecarga));
            objetivo.localPosition = Vector3.Lerp(_posInicialVisual, destinoPos, t);
            objetivo.localRotation = Quaternion.Slerp(_rotInicialVisual, destinoRot, t);
            yield return null;
        }

        tiempo = 0f;
        while (tiempo < duracionVueltaRecarga)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tiempo / duracionVueltaRecarga));
            objetivo.localPosition = Vector3.Lerp(destinoPos, _posInicialVisual, t);
            objetivo.localRotation = Quaternion.Slerp(destinoRot, _rotInicialVisual, t);
            yield return null;
        }

        objetivo.localPosition = _posInicialVisual;
        objetivo.localRotation = _rotInicialVisual;
        _rutinaRecarga = null;
    }

    public void AgregarMunicion(int cantidad)
    {
        municionReserva += cantidad;
        ActualizarTextoMunicion();
        Debug.Log("Ammo saved. New Ammo: " + municionReserva);
    }

    public void ActualizarTextoMunicion()
    {
        if (textoMunicion != null)
        {
            textoMunicion.text = $"{municionActual} / {municionReserva}";
            //textoMunicion.color = (municionActual == 0) ? colorVacio : colorNormal;
        }
    }

    private void TriggerAmmoEmergency()
    {
        _emergencyActive = true;

        if (emergencyWarningText != null)
        {
            emergencyWarningText.gameObject.SetActive(true);
            emergencyWarningText.text = "RAN OUT OF AMMO ! = NEW AMMO !";
        }

        if (emergencyAmmoPrefab != null)
        {
            Transform refTransform = Camera.main != null ? Camera.main.transform : playerTransform;
            if (refTransform != null)
            {
                Vector3 frenteHorizontal = Vector3.ProjectOnPlane(refTransform.forward, Vector3.up).normalized;
                if (frenteHorizontal.sqrMagnitude < 0.001f) frenteHorizontal = Vector3.forward;

                float baseY = playerTransform != null ? playerTransform.position.y : refTransform.position.y - 1.2f;
                Vector3 spawnPos = new Vector3(refTransform.position.x, baseY, refTransform.position.z)
                                   + (frenteHorizontal * distanciaEmergencia)
                                   + (Vector3.up * alturaEmergencia);

                Instantiate(emergencyAmmoPrefab, spawnPos, Quaternion.identity);
            }

            if (audioSource != null && newAmmoClip != null)
            {
                audioSource.PlayOneShot(newAmmoClip);
            }
        }
    }
}