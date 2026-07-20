using UnityEngine;

public class FocoBromelia : MonoBehaviour
{
    [Header("Referências")]
    public Transform objetoAgua; 
    public Material materialAguaTratada; 
    public ControladorSeminarioPlantas controladorSeminario; 

    private bool jaTratado = false;

    public void AplicarComposto()
    {
        if (jaTratado) return;

        MeshRenderer renderer = objetoAgua.GetComponent<MeshRenderer>();
        if (renderer != null && materialAguaTratada != null) renderer.material = materialAguaTratada;

        SphereCollider col = objetoAgua.GetComponent<SphereCollider>();
        if (col != null) col.enabled = false;

        jaTratado = true;
        
        if (controladorSeminario != null) controladorSeminario.ConcluirFocoBromelia();
    }
}