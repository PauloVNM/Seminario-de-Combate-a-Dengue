using UnityEngine;

public class FerramentaComposto : MonoBehaviour
{
    private FocoBromelia bromeliaEmFoco = null;

    private void OnTriggerEnter(Collider other)
    {
        FocoBromelia bromelia = other.GetComponentInParent<FocoBromelia>();
        if (bromelia != null) bromeliaEmFoco = bromelia;
    }

    private void OnTriggerExit(Collider other)
    {
        FocoBromelia bromelia = other.GetComponentInParent<FocoBromelia>();
        if (bromelia != null && bromelia == bromeliaEmFoco) bromeliaEmFoco = null;
    }

    private void Update()
    {
        if (bromeliaEmFoco != null && Input.GetMouseButtonDown(0))
        {
            bromeliaEmFoco.AplicarComposto();
            bromeliaEmFoco = null; 
        }
    }
}