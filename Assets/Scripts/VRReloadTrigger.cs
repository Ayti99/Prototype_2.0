using UnityEngine;
using UnityEngine.InputSystem;

public class VRReloadTrigger : MonoBehaviour
{
    public WeaponCtrl weaponCtrl;
    public InputActionProperty reloadAction; 

    void OnEnable()
    {
        if (reloadAction.action != null)
            reloadAction.action.Enable();
    }

    void OnDisable()
    {
        if (reloadAction.action != null)
            reloadAction.action.Disable();
    }

    void Update()
    {
        if (weaponCtrl == null || reloadAction.action == null) return;

        if (reloadAction.action.WasPressedThisFrame())
        {
            weaponCtrl.Recargar();
        }
    }
}