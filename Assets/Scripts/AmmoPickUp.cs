using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [Header("Configuración de Munición")]
    public int cantidadMunicion = 10;
    public AudioClip ammo;

    private bool _collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (_collected) return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            WeaponCtrl contador = other.GetComponent<WeaponCtrl>()
                ?? other.GetComponentInParent<WeaponCtrl>()
                ?? other.GetComponentInChildren<WeaponCtrl>()
                ?? FindFirstObjectByType<WeaponCtrl>();

            if (contador != null)
            {
                _collected = true;
                contador.AgregarMunicion(cantidadMunicion);

                if (ammo != null)
                {
                    AudioSource.PlayClipAtPoint(ammo, transform.position);
                }

                Destroy(gameObject);
            }
        }
    }
}