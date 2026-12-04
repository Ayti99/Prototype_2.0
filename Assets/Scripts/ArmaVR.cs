using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
public class ArmaVR : MonoBehaviour
{
    [Header("Referencia a la lógica del FPS")]
    [SerializeField] private WeaponCtrl weaponCtrl;

    [Header("Vibración al disparar")]
    [SerializeField, Range(0f, 1f)] private float amplitudDisparo = 0.35f;
    [SerializeField] private float duracionDisparo = 0.10f;

    [Header("Recarga con Input System")]
    [SerializeField] private InputActionReference accionRecargar;

    private XRGrabInteractable grab;
    private IXRSelectInteractor interactorActual;

    private void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        if (weaponCtrl == null)
        {
            weaponCtrl = GetComponent<WeaponCtrl>();
        }
    }

    private void OnEnable()
    {
        grab.selectEntered.AddListener(AlTomarArma);
        grab.selectExited.AddListener(AlSoltarArma);
        grab.activated.AddListener(AlActivarGatillo);

        if (accionRecargar != null)
        {
            accionRecargar.action.Enable();
            accionRecargar.action.performed += AlPresionarRecargar;
        }
    }

    private void OnDisable()
    {
        grab.selectEntered.RemoveListener(AlTomarArma);
        grab.selectExited.RemoveListener(AlSoltarArma);
        grab.activated.RemoveListener(AlActivarGatillo);

        if (accionRecargar != null)
        {
            accionRecargar.action.performed -= AlPresionarRecargar;
            accionRecargar.action.Disable();
        }
    }

    private void AlTomarArma(SelectEnterEventArgs args)
    {
        interactorActual = args.interactorObject;
    }

    private void AlSoltarArma(SelectExitEventArgs args)
    {
        if (interactorActual == args.interactorObject)
        {
            interactorActual = null;
        }
    }

    private void AlActivarGatillo(ActivateEventArgs args)
    {
        if (weaponCtrl != null)
        {
            weaponCtrl.IntentarDisparar();
        }

        IXRInteractor interactorObjetivo = (args.interactorObject as IXRInteractor) ?? (interactorActual as IXRInteractor);
        EnviarVibracion(interactorObjetivo);
    }

    private void AlPresionarRecargar(InputAction.CallbackContext context)
    {
        if (!grab.isSelected) return;

        if (weaponCtrl != null)
        {
            weaponCtrl.Recargar();
        }
    }

    private void EnviarVibracion(IXRInteractor interactor)
    {
        if (interactor == null) return;

        Component interactorMono = interactor as Component;
        if (interactorMono == null) return;

        Component[] padres = interactorMono.GetComponentsInParent<Component>(true);
        foreach (Component comp in padres)
        {
            if (comp != null && IntentarInvocarHaptica(comp)) return;
        }

        Component[] hijos = interactorMono.GetComponentsInChildren<Component>(true);
        foreach (Component comp in hijos)
        {
            if (comp != null && IntentarInvocarHaptica(comp)) return;
        }
    }

    private bool IntentarInvocarHaptica(Component objetivo)
    {
        MethodInfo metodo = objetivo.GetType().GetMethod(
            "SendHapticImpulse",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null,
            new[] { typeof(float), typeof(float) },
            null
        );

        if (metodo == null) return false;

        metodo.Invoke(objetivo, new object[] { amplitudDisparo, duracionDisparo });
        return true;
    }
}