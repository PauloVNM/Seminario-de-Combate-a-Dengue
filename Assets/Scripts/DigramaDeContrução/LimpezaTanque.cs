using UnityEngine;

public class LimpezaTanque : MonoBehaviour
{
    public ControladorSeminarioConstrucao controlador;
    private bool jaLimpo = false;

    public void AplicarEscova()
    {
        if (jaLimpo) return;

        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer != null && renderer.material != null)
        {
            // _Glossiness é a propriedade padrão do Smoothness no material Standard do Unity
            renderer.material.SetFloat("_Glossiness", 0f); 
        }

        jaLimpo = true;
        Debug.Log("Tanque limpo (Smoothness zerado).");
        
        if (controlador != null) controlador.ConcluirLimpezaTanque();
    }
}