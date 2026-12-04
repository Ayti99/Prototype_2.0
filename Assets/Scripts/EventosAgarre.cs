using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
public class EventosAgarre : MonoBehaviour
{
    [Header("Resaltado en Hover")]
    [SerializeField] private List<Renderer> renderersResaltar = new List<Renderer>();
    [SerializeField] private Color colorEmisionHover = new Color(0.2f, 0.7f, 1f, 1f);
    [SerializeField] private float intensidadEmision = 1.5f;

    [Header("Regreso automático al soltar")]
    [SerializeField] private bool regresarAutomaticamente = true;
    [SerializeField, Min(0.1f)] private float tiempoEsperaRegreso = 3f;

    [Header("Eventos personalizados")]
    [SerializeField] private UnityEvent alEntrarHover;
    [SerializeField] private UnityEvent alSalirHover;
    [SerializeField] private UnityEvent alTomar;
    [SerializeField] private UnityEvent alSoltar;
    [SerializeField] private UnityEvent alActivar;
    [SerializeField] private UnityEvent alDesactivar;

    private XRGrabInteractable grab;
    private Rigidbody rb;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private Coroutine rutinaRegreso;
    private bool entroEnSocket;

    private readonly Dictionary<Material, Color> emisionesOriginales = new Dictionary<Material, Color>();
    private static readonly int EmissionColorProp = Shader.PropertyToID("_EmissionColor");

    private void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;

        if (renderersResaltar.Count == 0)
        {
            Renderer r = GetComponentInChildren<Renderer>();
            if (r != null)
            {
                renderersResaltar.Add(r);
            }
        }

        foreach (Renderer rend in renderersResaltar)
        {
            if (rend == null) continue;

            foreach (Material mat in rend.materials)
            {
                if (mat != null && mat.HasProperty(EmissionColorProp) && !emisionesOriginales.ContainsKey(mat))
                {
                    emisionesOriginales[mat] = mat.GetColor(EmissionColorProp);
                }
            }
        }
    }

    private void OnEnable()
    {
        grab.hoverEntered.AddListener(OnHoverEntered);
        grab.hoverExited.AddListener(OnHoverExited);
        grab.selectEntered.AddListener(OnSelectEntered);
        grab.selectExited.AddListener(OnSelectExited);
        grab.activated.AddListener(OnActivated);
        grab.deactivated.AddListener(OnDeactivated);
    }

    private void OnDisable()
    {
        grab.hoverEntered.RemoveListener(OnHoverEntered);
        grab.hoverExited.RemoveListener(OnHoverExited);
        grab.selectEntered.RemoveListener(OnSelectEntered);
        grab.selectExited.RemoveListener(OnSelectExited);
        grab.activated.RemoveListener(OnActivated);
        grab.deactivated.RemoveListener(OnDeactivated);

        DetenerRutinaRegreso();
        EstablecerResaltado(false);
    }

    private void OnHoverEntered(HoverEnterEventArgs args)
    {
        EstablecerResaltado(true);
        alEntrarHover?.Invoke();
    }

    private void OnHoverExited(HoverExitEventArgs args)
    {
        EstablecerResaltado(false);
        alSalirHover?.Invoke();
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        DetenerRutinaRegreso();
        entroEnSocket = args.interactorObject is XRSocketInteractor;
        alTomar?.Invoke();
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        alSoltar?.Invoke();

        bool quedoEnSocket = entroEnSocket || (args.interactorObject is XRSocketInteractor);
        entroEnSocket = false;

        if (regresarAutomaticamente && !quedoEnSocket && gameObject.activeInHierarchy)
        {
            DetenerRutinaRegreso();
            rutinaRegreso = StartCoroutine(RutinaRegresoPosicion());
        }
    }

    private void OnActivated(ActivateEventArgs args)
    {
        alActivar?.Invoke();
    }

    private void OnDeactivated(DeactivateEventArgs args)
    {
        alDesactivar?.Invoke();
    }

    private IEnumerator RutinaRegresoPosicion()
    {
        yield return new WaitForSeconds(tiempoEsperaRegreso);

        if (grab.isSelected || grab.interactorsSelecting.Count > 0)
        {
            Debug.Log("Grab Selected");
            yield break;
        }

        foreach (IXRSelectInteractor interactor in grab.interactorsSelecting)
        {
            if (interactor is XRSocketInteractor)
            {
                Debug.Log("XR Socket");
                yield break;
            }
        }

        if (rb != null && !rb.isKinematic)
        {
            Debug.Log("Rigidbody");
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        transform.SetPositionAndRotation(posicionInicial, rotacionInicial);
        rutinaRegreso = null;
    }

    private void DetenerRutinaRegreso()
    {
        if (rutinaRegreso != null)
        {
            StopCoroutine(rutinaRegreso);
            rutinaRegreso = null;
        }
    }

    private void EstablecerResaltado(bool activo)
    {
        foreach (KeyValuePair<Material, Color> entry in emisionesOriginales)
        {
            Material mat = entry.Key;
            if (mat == null) continue;

            if (activo)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor(EmissionColorProp, colorEmisionHover * intensidadEmision);
            }
            else
            {
                mat.SetColor(EmissionColorProp, entry.Value);
            }
        }
    }
}
