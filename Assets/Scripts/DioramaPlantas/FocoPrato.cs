using UnityEngine;

public class FocoPrato : MonoBehaviour
{
    [Header("Referências")]
    public Transform objetoConteudo; 
    public Material materialAreia;   
    public ControladorSeminarioPlantas controladorSeminario; 

    public float novaPosicaoZ = 0.00132f; 
    private bool jaTratado = false;

    public void AplicarAreia()
    {
        if (jaTratado) return;

        MeshRenderer renderer = objetoConteudo.GetComponent<MeshRenderer>();
        if (renderer != null) renderer.material = materialAreia;

        Vector3 posAtual = objetoConteudo.localPosition;
        posAtual.z = novaPosicaoZ;
        objetoConteudo.localPosition = posAtual;

        objetoConteudo.gameObject.SetActive(true);

        SphereCollider col = objetoConteudo.GetComponent<SphereCollider>();
        if (col != null) col.enabled = false;

        jaTratado = true;
        
        if (controladorSeminario != null) controladorSeminario.ConcluirFocoPrato();
    }
}