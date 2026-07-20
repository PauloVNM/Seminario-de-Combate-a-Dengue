using UnityEngine;

public class EscoamentoAgua : MonoBehaviour
{
    [Header("Referências de Nível")]
    public Transform objetoAgua;
    public Transform marcadorAguaAlta;
    public Transform marcadorAguaBaixa;
    
    [Header("Configurações")]
    public float anguloEscoamento = 60f;
    public float velocidadeQueda = 0.005f; 
    public bool esvaziamentoInstantaneo = false; 

    [HideInInspector] public bool esvaziado = false;

    void Start()
    {
        if (objetoAgua != null)
        {
            // Garante que a água esteja visível no início
            objetoAgua.gameObject.SetActive(true);

            // Reseta para a posição do marcador alto
            if (marcadorAguaAlta != null)
            {
                objetoAgua.localPosition = marcadorAguaAlta.localPosition;
            }
        }
    }

    void Update()
    {
        if (esvaziado || objetoAgua == null || marcadorAguaBaixa == null) return;

        // Como o modelo tem rotação X em -90, o eixo que aponta pro teto é o Z (forward)
        float inclinacao = Vector3.Angle(Vector3.up, transform.forward);

        if (inclinacao > anguloEscoamento)
        {
            if (esvaziamentoInstantaneo)
            {
                Esvaziar();
            }
            else
            {
                // Movimenta no Eixo Z
                Vector3 posAtual = objetoAgua.localPosition;
                float destinoZ = marcadorAguaBaixa.localPosition.z;

                // Move em direção ao valor Z do marcador baixo
                posAtual.z = Mathf.MoveTowards(posAtual.z, destinoZ, velocidadeQueda * Time.deltaTime);
                objetoAgua.localPosition = posAtual;

                // Checa se atingiu ou passou do fundo
                if (posAtual.z <= destinoZ)
                {
                    Esvaziar();
                }
            }
        }
    }

    private void Esvaziar()
    {
        esvaziado = true;
        if (objetoAgua != null)
        {
            objetoAgua.gameObject.SetActive(false);
        }
        Debug.Log(gameObject.name + " esvaziado com sucesso.");
    }
}