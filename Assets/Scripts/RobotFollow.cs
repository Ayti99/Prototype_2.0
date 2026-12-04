using UnityEngine;

public class RobotFollow : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Pivote o malla de la parte superior del robot (con su pivote bien centrado)")]
    public Transform parteSuperior;

    [Tooltip("Objetivo a seguir (se busca automáticamente por tag 'Player' si queda vacío)")]
    public Transform objetivo;

    [Header("Ajustes de giro")]
    [Tooltip("Velocidad de rotación en grados por segundo")]
    public float velocidadGiro = 8f;

    [Tooltip("Si es true, gira solo en el eje Y (horizontal); si es false, también inclina arriba/abajo")]
    public bool soloEjeHorizontalY = true;

    [Tooltip("Offset opcional en grados si el frente del modelo mira hacia otro eje")]
    public float offsetYawGrados = 0f;

    private void Start()
    {
        if (parteSuperior == null)
            parteSuperior = transform;

        if (objetivo == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                // En VR suele ser mejor apuntar a la cabeza (Camera.main) o al XR Origin
                objetivo = Camera.main != null ? Camera.main.transform : playerObj.transform;
            }
        }
    }

    private void LateUpdate()
    {
        if (objetivo == null || parteSuperior == null) return;

        Vector3 direccion = objetivo.position - parteSuperior.position;

        if (soloEjeHorizontalY)
        {
            direccion.y = 0f;
        }

        if (direccion.sqrMagnitude < 0.0001f) return;

        Quaternion rotacionDeseada = Quaternion.LookRotation(direccion.normalized, Vector3.up);

        if (Mathf.Abs(offsetYawGrados) > 0.001f)
        {
            rotacionDeseada *= Quaternion.Euler(0f, offsetYawGrados, 0f);
        }

        // LateUpdate asegura que el giro se aplique después del movimiento/animación del cuerpo
        parteSuperior.rotation = Quaternion.Slerp(
            parteSuperior.rotation,
            rotacionDeseada,
            velocidadGiro * Time.deltaTime
        );
    }
}