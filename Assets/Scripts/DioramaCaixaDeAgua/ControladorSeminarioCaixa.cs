using UnityEngine;
using TMPro;

public class ControladorSeminarioCaixa : MonoBehaviour
{
    public enum FaseSeminario { IntroEscova, AcaoEscova, IntroTampa, AcaoTampa, Conclusao }
    private FaseSeminario faseAtual = FaseSeminario.IntroEscova;

    [Header("Ferramentas e Objetos")]
    public GameObject ferramentaEscova;
    public GameObject tampaFisica; // Arraste a TAMPA real aqui

    [Header("UI")]
    public TextMeshProUGUI textoQuadro;

    [Header("Textos - Foco 1 (Limpeza)")]
    [TextArea(5, 10)] 
    public string textoIntroEscova = "FOCO 1: PAREDES INTERNAS\n\nOs ovos do mosquito são depositados nas paredes da caixa, logo acima do nível da água. Eles possuem uma 'cola' natural e podem resistir por mais de um ano em ambiente seco até a próxima subida do nível da água.\n\n[ENTER] para avançar.";
    
    [TextArea(5, 10)] 
    public string textoAcaoEscova = "LIMPEZA MECÂNICA\n\nNão basta apenas esvaziar a caixa. É fundamental esfregar as paredes internas com uma escova ou vassoura para descolar os ovos. Apenas a água corrente não é suficiente para removê-los.\n\nUse a ESCOVA nas paredes da caixa.";

    [Header("Textos - Foco 2 (Vedação)")]
    [TextArea(5, 10)] 
    public string textoIntroTampa = "FOCO 2: VEDAÇÃO TOTAL\n\nA tampa deve estar íntegra e sem frestas. O Aedes aegypti é capaz de passar por vãos milimétricos para alcançar a água limpa e realizar a postura dos ovos.\n\n[ENTER] para avançar.";
    
    [TextArea(5, 10)] 
    public string textoAcaoTampa = "FECHAMENTO\n\nPosicione a tampa corretamente. Caso a tampa original esteja quebrada, o reservatório deve ser selado com tela milimétrica ou plástico resistente amarrado.\n\nPegue a TAMPA e sele a caixa.";

    [Header("Finalização")]
    [TextArea(5, 10)] 
    public string textoFinal = "RESERVATÓRIO PROTEGIDO\n\nCaixa limpa e vedada. Lembre-se de realizar esta inspeção semanalmente. O ciclo do ovo ao mosquito adulto é rápido, e a prevenção é a única forma de evitar surtos de Dengue, Zika e Chikungunya.\n\nSeminário concluído.";

    private bool jogadorNaArea = false;

    private void Start()
    {
        if (ferramentaEscova != null) ferramentaEscova.SetActive(false);
        AtualizarQuadro(textoIntroEscova);
        TravarTampa(); // Garante que a tampa comece travada
    }

    private void Update()
    {
        if (!jogadorNaArea) return;

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (faseAtual == FaseSeminario.IntroEscova)
            {
                faseAtual = FaseSeminario.AcaoEscova;
                if (ferramentaEscova != null) ferramentaEscova.SetActive(true);
                AtualizarQuadro(textoAcaoEscova);
            }
            else if (faseAtual == FaseSeminario.IntroTampa)
            {
                faseAtual = FaseSeminario.AcaoTampa;
                AtualizarQuadro(textoAcaoTampa);
                LiberarTampa(); // Permite que o jogador pegue a tampa agora
            }
        }
    }

    public void ConcluirFocoEscova()
    {
        if (ferramentaEscova != null) ferramentaEscova.SetActive(false);
        faseAtual = FaseSeminario.IntroTampa;
        AtualizarQuadro(textoIntroTampa);
    }

    public void ConcluirFocoTampa()
    {
        faseAtual = FaseSeminario.Conclusao;
        AtualizarQuadro(textoFinal);
        TravarTampaFinal(); // Trancamento definitivo pós-conclusão
    }

    // --- LÓGICA DE TRAVA E LIBERAÇÃO ---

    private void TravarTampa()
    {
        if (tampaFisica != null)
        {
            Rigidbody rb = tampaFisica.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            Collider col = tampaFisica.GetComponent<Collider>();
            if (col != null) col.enabled = false; // Impede o Raycast de "pescar" a tampa antes da hora
        }
    }

    private void LiberarTampa()
    {
        if (tampaFisica != null)
        {
            Rigidbody rb = tampaFisica.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = false;

            Collider col = tampaFisica.GetComponent<Collider>();
            if (col != null) col.enabled = true;
        }
    }

    private void TravarTampaFinal()
    {
        if (tampaFisica != null)
        {
            // Desativa o colisor para que o jogador não consiga mais interagir com ela
            Collider col = tampaFisica.GetComponent<Collider>();
            if (col != null) col.enabled = false;
            
            // Garante que a física está congelada
            Rigidbody rb = tampaFisica.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;
        }
    }

    private void AtualizarQuadro(string texto) { if (textoQuadro != null) textoQuadro.text = texto; }
    private void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) jogadorNaArea = true; }
    private void OnTriggerExit(Collider other) { if (other.CompareTag("Player")) jogadorNaArea = false; }
}