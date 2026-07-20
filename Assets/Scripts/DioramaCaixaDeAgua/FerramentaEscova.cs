using UnityEngine;

public class FerramentaEscova : MonoBehaviour
{
    // A escova agora tem "olhos" para os dois dioramas
    private FocoCaixaAgua caixaEmFoco = null;
    private LimpezaTanque tanqueEmFoco = null;

    private void OnTriggerEnter(Collider other)
    {
        // Tenta achar qualquer um dos dois componentes no objeto colidido
        caixaEmFoco = other.GetComponentInParent<FocoCaixaAgua>();
        tanqueEmFoco = other.GetComponentInParent<LimpezaTanque>();
    }

    private void OnTriggerExit(Collider other)
    {
        // Limpa o alvo se o jogador afastar a escova
        if (caixaEmFoco != null && other.GetComponentInParent<FocoCaixaAgua>() == caixaEmFoco) caixaEmFoco = null;
        if (tanqueEmFoco != null && other.GetComponentInParent<LimpezaTanque>() == tanqueEmFoco) tanqueEmFoco = null;
    }

    private void Update()
    {
        // Só aplica a ação se clicar o botão do mouse
        if (Input.GetMouseButtonDown(0))
        {
            if (caixaEmFoco != null)
            {
                caixaEmFoco.AplicarEscova();
                caixaEmFoco = null; 
            }
            else if (tanqueEmFoco != null)
            {
                tanqueEmFoco.AplicarEscova();
                tanqueEmFoco = null;
            }
        }
    }
}