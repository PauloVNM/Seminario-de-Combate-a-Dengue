using UnityEngine;
using TMPro;

public class DiogramaVasoDePlanta : MonoBehaviour 
{
    // A máquina de estados define as etapas sem confusão
    public enum FaseSeminario 
    { 
        IntroPrato, 
        AcaoPrato, 
        IntroBromelia, 
        AcaoBromelia, 
        Conclusao 
    }
    
    private FaseSeminario faseAtual = FaseSeminario.IntroPrato;

    [Header("Referências - Ferramentas (No Player)")]
    public GameObject ferramentaPa;
    public GameObject ferramentaComposto;

    [Header("Referências - Cenário")]
    public TextMeshProUGUI textoQuadro;

    [Header("Textos - Foco 1 (Prato)")]
    [TextArea(3, 5)] public string textoIntroPrato = "FOCO 1: PRATO DE PLANTA\n\nA água escorre e acumula no prato, criando o ambiente perfeito para ovos.\n\n[ENTER] para avançar.";
    [TextArea(3, 5)] public string textoAcaoPrato = "TRATAMENTO\n\nCubra o prato com areia para eliminar a poça.\n\nUse a pá na água do prato.";

    [Header("Textos - Foco 2 (Bromélia)")]
    [TextArea(3, 5)] public string textoIntroBromelia = "FOCO 2: BROMÉLIA\n\nPlantas que acumulam água também são criadouros naturais. Não podemos colocar areia aqui.\n\n[ENTER] para avançar.";
    [TextArea(3, 5)] public string textoAcaoBromelia = "TRATAMENTO\n\nO correto é aplicar um composto ou lavar com jato de água.\n\nUse o composto na bromélia.";

    [Header("Finalização")]
    [TextArea(3, 5)] public string textoFinal = "DIORAMA NEUTRALIZADO\n\nTodos os focos desta área foram tratados corretamente.\n\nSeminário concluído.";

    private bool jogadorNaArea = false;

    private void Start()
    {
        DesativarTodasFerramentas();
        AtualizarQuadro(textoIntroPrato);
    }

    private void Update()
    {
        if (!jogadorNaArea) return;

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (faseAtual == FaseSeminario.IntroPrato)
            {
                faseAtual = FaseSeminario.AcaoPrato;
                AtivarFerramenta(ferramentaPa);
                AtualizarQuadro(textoAcaoPrato);
            }
            else if (faseAtual == FaseSeminario.IntroBromelia)
            {
                faseAtual = FaseSeminario.AcaoBromelia;
                AtivarFerramenta(ferramentaComposto);
                AtualizarQuadro(textoAcaoBromelia);
            }
        }
    }

    // --- ESSAS FUNÇÕES SÃO CHAMADAS PELO PRATO E PELA BROMÉLIA ---

    public void ConcluirFocoPrato()
    {
        DesativarTodasFerramentas();
        faseAtual = FaseSeminario.IntroBromelia;
        AtualizarQuadro(textoIntroBromelia);
    }

    public void ConcluirFocoBromelia()
    {
        DesativarTodasFerramentas();
        faseAtual = FaseSeminario.Conclusao;
        AtualizarQuadro(textoFinal);
    }

    // --- UTILITÁRIOS ---

    private void AtivarFerramenta(GameObject ferramentaAtiva)
    {
        DesativarTodasFerramentas(); 
        if (ferramentaAtiva != null) ferramentaAtiva.SetActive(true);
    }

    private void DesativarTodasFerramentas()
    {
        if (ferramentaPa != null) ferramentaPa.SetActive(false);
        if (ferramentaComposto != null) ferramentaComposto.SetActive(false);
    }

    private void AtualizarQuadro(string texto)
    {
        if (textoQuadro != null) textoQuadro.text = texto;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) jogadorNaArea = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) jogadorNaArea = false;
    }
}