using UnityEngine;

public class ZonaArmazenamento : MonoBehaviour
{
    public string tagEsperada; 
    public ControladorSeminarioConstrucao controlador;
    
    [Header("Comportamento")]
    public bool encaixeExato = false; 

    private bool itemRecebido = false;

    private void OnTriggerStay(Collider other)
    {
        if (itemRecebido) return;

        if (other.CompareTag(tagEsperada))
        {
            // TRAVA 1: Só aceita se a fase do Controlador permitir
            if (controlador != null && !controlador.PodeGuardar(tagEsperada)) return;

            // TRAVA 2: Rejeita se o objeto ainda tiver água dentro (evita trapaça)
            EscoamentoAgua escoamento = other.GetComponent<EscoamentoAgua>();
            if (escoamento != null && !escoamento.esvaziado) return;

            Rigidbody rb = other.attachedRigidbody;
            
            // Só atua quando o jogador SOLTAR o objeto (isKinematic volta a ser falso)
            if (rb != null && !rb.isKinematic)
            {
                itemRecebido = true;
                
                if (encaixeExato)
                {
                    // Comportamento do PNEU: Congela e gruda na posição exata
                    rb.isKinematic = true;
                    other.transform.position = transform.position;
                    other.transform.rotation = transform.rotation;
                    
                    Collider col = other.GetComponent<Collider>();
                    if (col != null) col.enabled = false;
                }
                else
                {
                    // Comportamento do TANQUE e BALDE: Deixa cair no chão, mas impede de pegar de novo.
                    // A Layer 2 é a "Ignore Raycast" do Unity.
                    other.gameObject.layer = 2; 
                }

                // Desliga o trigger da área de armazenamento para não rodar mais
                GetComponent<Collider>().enabled = false;

                if (controlador != null) controlador.ItemGuardado(tagEsperada);
            }
        }
    }
}