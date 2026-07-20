using UnityEngine;

public class FerramentaPa : MonoBehaviour
{
    private FocoPrato pratoEmFoco = null;

    private void OnTriggerEnter(Collider other)
    {
        FocoPrato prato = other.GetComponentInParent<FocoPrato>();
        if (prato != null) pratoEmFoco = prato;
    }

    private void OnTriggerExit(Collider other)
    {
        FocoPrato prato = other.GetComponentInParent<FocoPrato>();
        if (prato != null && prato == pratoEmFoco) pratoEmFoco = null;
    }

    private void Update()
    {
        if (pratoEmFoco != null && Input.GetMouseButtonDown(0))
        {
            pratoEmFoco.AplicarAreia();
            pratoEmFoco = null; 
        }
    }
}