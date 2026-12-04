using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class WaveManager : MonoBehaviour
{
    [System.Serializable]
    public class ConfiguracionOleada
    {
        public string nombreOleada = "Wave 1";
        [Tooltip("Prefabs de enemigos que pueden salir en esta oleada")]
        public GameObject[] prefabsEnemigos;
        [Tooltip("Cantidad total de enemigos a generar en esta oleada")]
        public int cantidadEnemigos = 4;
        [Tooltip("Tiempo en segundos entre cada aparición de enemigo")]
        public float intervaloSpawn = 1.2f;
    }

    [Header("Configuración de Oleadas (3 Rondas)")]
    public ConfiguracionOleada[] oleadas = new ConfiguracionOleada[3];
    public Transform[] puntosSpawn;
    public float tiempoEntreOleadas = 3.0f;

    [Header("Audio de Oleadas")]
    public AudioClip waveCompleted;
    public AudioClip waveVictory;
    [Range(0f, 1f)] public float volumenAudioOleadas = 1f;

    [Header("UI en Mundo VR (Opcional)")]
    public TextMeshProUGUI textoOleada;
    public TextMeshProUGUI textoEnemigosRestantes;

    [Header("Eventos al Completar las 3 Oleadas")]
    public UnityEvent alGanarTodasLasOleadas;

    private int indiceOleadaActual = 0;
    private bool generandoOleada = false;
    private bool juegoTerminado = false;
    private readonly List<GameObject> enemigosVivos = new List<GameObject>();

    private void Start()
    {
        if (oleadas == null || oleadas.Length == 0)
        {
            Debug.LogWarning("WaveManager: No hay oleadas configuradas.");
            return;
        }

        StartCoroutine(EjecutarOleada(indiceOleadaActual));
    }

    private void Update()
    {
        if (juegoTerminado) return;

        // Limpia referencias nulas cuando un enemigo es destruido al morir
        enemigosVivos.RemoveAll(enemigo => enemigo == null);
        ActualizarUI();

        if (!generandoOleada && enemigosVivos.Count == 0)
        {
            bool esUltimaOleada = (indiceOleadaActual >= oleadas.Length - 1);

            if (!esUltimaOleada)
            {
                ReproducirAudioOleada(waveCompleted);
                indiceOleadaActual++;
                StartCoroutine(EsperarYSiguienteOleada(indiceOleadaActual));
            }
            else
            {
                juegoTerminado = true;
                ReproducirAudioOleada(waveVictory);

                if (textoOleada != null)
                {
                    textoOleada.text = "VICTORY!";
                }

                alGanarTodasLasOleadas?.Invoke();
                Debug.Log("¡Todas las oleadas completadas!");
            }
        }
    }

    private void ReproducirAudioOleada(AudioClip clip)
    {
        if (clip == null) return;

        Vector3 posicion = Camera.main != null ? Camera.main.transform.position : transform.position;
        AudioSource.PlayClipAtPoint(clip, posicion, volumenAudioOleadas);
    }

    private IEnumerator EsperarYSiguienteOleada(int siguienteIndice)
    {
        generandoOleada = true;

        if (textoOleada != null)
        {
            textoOleada.text = $"Next: {oleadas[siguienteIndice].nombreOleada}...";
        }

        yield return new WaitForSeconds(tiempoEntreOleadas);
        yield return StartCoroutine(EjecutarOleada(siguienteIndice));
    }

    private IEnumerator EjecutarOleada(int indice)
    {
        generandoOleada = true;
        ConfiguracionOleada oleada = oleadas[indice];

        if (textoOleada != null)
        {
            textoOleada.text = oleada.nombreOleada;
        }

        if (puntosSpawn == null || puntosSpawn.Length == 0 || oleada.prefabsEnemigos == null || oleada.prefabsEnemigos.Length == 0)
        {
            Debug.LogError("WaveManager: Faltan puntosSpawn o prefabsEnemigos en " + oleada.nombreOleada);
            generandoOleada = false;
            yield break;
        }

        for (int i = 0; i < oleada.cantidadEnemigos; i++)
        {
            Transform punto = puntosSpawn[Random.Range(0, puntosSpawn.Length)];
            GameObject prefab = oleada.prefabsEnemigos[Random.Range(0, oleada.prefabsEnemigos.Length)];

            if (punto != null && prefab != null)
            {
                GameObject nuevoEnemigo = Instantiate(prefab, punto.position, punto.rotation);
                enemigosVivos.Add(nuevoEnemigo);
            }

            ActualizarUI();
            yield return new WaitForSeconds(oleada.intervaloSpawn);
        }

        generandoOleada = false;
    }

    private void ActualizarUI()
    {
        if (textoEnemigosRestantes != null)
        {
            textoEnemigosRestantes.text = $"Enemies: {enemigosVivos.Count}";
        }
    }
}