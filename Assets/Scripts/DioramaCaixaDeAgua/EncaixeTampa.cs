using UnityEngine;

public class EncaixeTampa : MonoBehaviour
{
    public ControladorSeminarioCaixa controlador;
    private bool jaEncaixou = false;

    private void OnTriggerStay(Collider other)
    {
        if (jaEncaixou) return;

        // Verifica se é o objeto com a Tag "Tampa"
        if (other.CompareTag("Tampa"))
        {
            Rigidbody rbTampa = other.attachedRigidbody;
            
            // O segredo está aqui: o SistemaPegarObjetos seta isKinematic como false ao soltar.
            // Quando isso acontece, nós assumimos o controle.
            if (rbTampa != null && !rbTampa.isKinematic)
            {
                jaEncaixou = true;

                // 1. FORÇA O ENCAIXE PERFEITO
                // Removemos o parentesco caso ele ainda exista
                other.transform.SetParent(null); 
                
                // Teleporta exatamente para a posição e rotação do marcador (TampaLocalizacao)
                other.transform.position = transform.position;
                other.transform.rotation = transform.rotation;

                // 2. CONGELA A FÍSICA
                // Ativamos o isKinematic para que ela não caia ou balance mais
                rbTampa.isKinematic = true;
                rbTampa.velocity = Vector3.zero;
                rbTampa.angularVelocity = Vector3.zero;

                // 3. FINALIZAÇÃO VISUAL
                // Desligamos o colisor do marcador para não interferir mais
                GetComponent<Collider>().enabled = false;

                Debug.Log("Snap concluído: Tampa posicionada perfeitamente.");

                if (controlador != null) controlador.ConcluirFocoTampa();
            }
        }
    }
}