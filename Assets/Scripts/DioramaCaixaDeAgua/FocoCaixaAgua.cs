using UnityEngine;

public class FocoCaixaAgua : MonoBehaviour
{
    public Material materialCaixaLimpa; 
    public ControladorSeminarioCaixa controlador;
    private bool jaLimpo = false;

    public void AplicarEscova()
    {
        if (jaLimpo) return;

        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer != null && materialCaixaLimpa != null)
        {
            renderer.material = materialCaixaLimpa;
        }

        jaLimpo = true;
        Debug.Log("Caixa escovada!");
        
        if (controlador != null) controlador.ConcluirFocoEscova();
    }
}