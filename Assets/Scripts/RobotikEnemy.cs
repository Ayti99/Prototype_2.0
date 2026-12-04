using UnityEngine;

public class RobotikEnemy : MonoBehaviour
{
    [Header("Objetivo")]
    [Tooltip("Se busca automáticamente por tag 'Player' si queda vacío")]
    public Transform objetivoJugador;
    [Tooltip("Si es true, apunta hacia la cámara/cabeza del jugador en VR cuando esté disponible")]
    public bool apuntarACabezaVR = true;

    [Header("Giro Superior y Puntería")]
    [Tooltip("Parte superior o caja del robot que gira sobre su eje")]
    public Transform pivoteSuperior;
    [Tooltip("Velocidad de giro de la parte superior (grados por segundo)")]
    public float velocidadGiro = 180f;
    [Tooltip("Si es true, solo gira en el eje horizontal (Y) para evitar inclinaciones raras")]
    public bool soloGiroHorizontal = true;
    [Tooltip("Ángulo máximo en grados para considerar que las torretas ya apuntan bien antes de disparar")]
    public float anguloMinimoDisparo = 14f;

    [Header("Proyectil y Puntos de Disparo")]
    [Tooltip("Mismo Prefab de bala que usa la pistola o su duplicado")]
    public GameObject prefabBala;
    [Tooltip("Asigna aquí los 6 puntos de disparo (3 por cada torreta)")]
    public Transform[] puntosDisparo;
    public float velocidadBala = 750f;
    public float tiempoVidaBala = 3.5f;

    [Header("Ataque Estático")]
    public float rangoAtaque = 18.0f;
    public float cadenciaAtaque = 1.5f;
    [Tooltip("Recuerda que si disparan 6 puntos a la vez, este daño es por cada bala que impacte")]
    public int danioAlJugador = 4;
    public bool requiereLineaDeVision = false;
    public LayerMask capasObstaculos;

    [Header("Inmunidad / Sin muerte por disparos")]
    public bool esInmortal = true;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip fireClip;
    [Tooltip("Déjalo activado si BulletCtrl ya no tiene sonido de disparo")]
    public bool reproducirSonidoDesdeRobot = true;

    [Header("Efecto Visual de Disparo")]
    public GameObject efectoDestelloPrefab;
    public float duracionDestello = 0.25f;

    private float temporizadorAtaque;

    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (pivoteSuperior == null)
        {
            pivoteSuperior = transform;
        }

        if (objetivoJugador == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                objetivoJugador = playerObj.transform;
            }
        }
    }

    private void Update()
    {
        Transform puntoObjetivo = ObtenerPuntoObjetivo();
        if (puntoObjetivo == null) return;

        float distancia = Vector3.Distance(pivoteSuperior.position, puntoObjetivo.position);
        temporizadorAtaque -= Time.deltaTime;

        if (distancia <= rangoAtaque)
        {
            Transform referenciaGiro = ObtenerOrigenReferencia();
            GirarHaciaObjetivo(referenciaGiro, puntoObjetivo);

            bool bienApuntado = EstaApuntandoBien(referenciaGiro, puntoObjetivo);

            if (bienApuntado && temporizadorAtaque <= 0f)
            {
                if (!requiereLineaDeVision || TieneLineaDeVision(referenciaGiro, puntoObjetivo))
                {
                    DispararRafaga(puntoObjetivo);
                    temporizadorAtaque = cadenciaAtaque;
                }
            }
        }
    }

    private Transform ObtenerPuntoObjetivo()
    {
        if (apuntarACabezaVR && Camera.main != null)
            return Camera.main.transform;

        return objetivoJugador;
    }

    private Transform ObtenerOrigenReferencia()
    {
        if (puntosDisparo != null && puntosDisparo.Length > 0)
        {
            for (int i = 0; i < puntosDisparo.Length; i++)
            {
                if (puntosDisparo[i] != null)
                    return puntosDisparo[i];
            }
        }

        return pivoteSuperior;
    }

    private void GirarHaciaObjetivo(Transform origen, Transform puntoObjetivo)
    {
        Vector3 puntoRef = origen != null ? origen.position : pivoteSuperior.position;
        Vector3 direccionDeseada = puntoObjetivo.position - puntoRef;

        if (soloGiroHorizontal)
        {
            direccionDeseada.y = 0f;
        }

        if (direccionDeseada.sqrMagnitude <= 0.0001f) return;

        Quaternion rotacionDeseada = Quaternion.LookRotation(direccionDeseada.normalized);

        if (origen != null && origen != pivoteSuperior)
        {
            Quaternion offsetLocal = Quaternion.Inverse(pivoteSuperior.rotation) * origen.rotation;
            rotacionDeseada = rotacionDeseada * Quaternion.Inverse(offsetLocal);
        }

        pivoteSuperior.rotation = Quaternion.RotateTowards(
            pivoteSuperior.rotation,
            rotacionDeseada,
            velocidadGiro * Time.deltaTime
        );
    }

    private bool EstaApuntandoBien(Transform origen, Transform puntoObjetivo)
    {
        Vector3 puntoSalida = origen != null ? origen.position : pivoteSuperior.position;
        Vector3 dirHaciaJugador = puntoObjetivo.position - puntoSalida;
        Vector3 dirActual = origen != null ? origen.forward : pivoteSuperior.forward;

        if (soloGiroHorizontal)
        {
            dirHaciaJugador.y = 0f;
            dirActual.y = 0f;
        }

        if (dirHaciaJugador.sqrMagnitude <= 0.0001f) return true;

        float angulo = Vector3.Angle(dirActual.normalized, dirHaciaJugador.normalized);
        return angulo <= anguloMinimoDisparo;
    }

    private bool TieneLineaDeVision(Transform origen, Transform puntoObjetivo)
    {
        Vector3 inicio = origen != null ? origen.position : pivoteSuperior.position + Vector3.up * 1.2f;
        Vector3 dir = puntoObjetivo.position - inicio;
        float dist = dir.magnitude;

        if (dist <= 0.01f) return true;
        return !Physics.Raycast(inicio, dir.normalized, dist, capasObstaculos);
    }

    private void DispararRafaga(Transform puntoObjetivo)
    {
        if (prefabBala == null) return;

        if (puntosDisparo == null || puntosDisparo.Length == 0)
        {
            DispararDesdePunto(pivoteSuperior, puntoObjetivo);
        }
        else
        {
            foreach (Transform origen in puntosDisparo)
            {
                if (origen == null) continue;
                DispararDesdePunto(origen, puntoObjetivo);
            }
        }

        Vector3 puntoAudio = ObtenerOrigenReferencia().position;
        if (reproducirSonidoDesdeRobot && fireClip != null)
        {
            if (audioSource != null)
            {
                audioSource.PlayOneShot(fireClip);
            }
            else
            {
                AudioSource.PlayClipAtPoint(fireClip, puntoAudio);
            }
        }
    }

    private void DispararDesdePunto(Transform origen, Transform puntoObjetivo)
    {
        Vector3 direccion = (puntoObjetivo.position - origen.position).normalized;
        Quaternion rotacionDisparo = Quaternion.LookRotation(direccion);

        if (efectoDestelloPrefab != null)
        {
            GameObject destello = Instantiate(efectoDestelloPrefab, origen.position, origen.rotation, origen);
            Destroy(destello, duracionDestello);
        }

        GameObject balaInstancia = Instantiate(prefabBala, origen.position, rotacionDisparo);

        BulletCtrl ctrl = balaInstancia.GetComponent<BulletCtrl>();
        if (ctrl != null)
        {
            ctrl.ConfigurarProyectil(true, danioAlJugador, velocidadBala);
        }

        if (tiempoVidaBala > 0f)
        {
            Destroy(balaInstancia, tiempoVidaBala);
        }
    }

    // No muere ni recibe daño cuando el jugador le dispara
    public void RecibirDanio(int cantidad)
    {
        if (esInmortal) return;
    }
}