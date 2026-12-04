using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LaserPointer : MonoBehaviour
{
    [Header("Configuración del Láser")]
    public Transform laserStartPoint;   
    public float laserMaxLength = 50f;
    private LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
    }

    void Update()
    {
        if (laserStartPoint == null) return;

        Vector3 startPos = laserStartPoint.position;
        Vector3 dir = laserStartPoint.forward; 
        Vector3 endPoint = startPos + (dir * laserMaxLength);

        if (Physics.Raycast(startPos, dir, out RaycastHit hit, laserMaxLength))
        {
            endPoint = hit.point;
        }

        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPoint);
    }
}