using UnityEngine;
using TMPro;

public class ControladorSeminarioPlantas : MonoBehaviour
{
    public enum FaseSeminario { IntroPrato, AcaoPrato, IntroBromelia, AcaoBromelia, Conclusao }
    private FaseSeminario faseAtual = FaseSeminario.IntroPrato;

    [Header("Ferramentas (No Player)")]
    public GameObject ferramentaPa;
    public GameObject ferramentaComposto;

    [Header("UI")]
    public TextMeshProUGUI textoQuadro;

    [Header("Textos - Foco 1 (Prato)")]
    [TextArea(5, 10)] 
    public string textoIntroPrato = "FOCO 1: PRATOS DE VASOS\n\nOs pratinhos são criadouros perigosos. O Aedes aegypti deposita os ovos nas bordas secas do recipiente, e não na água. Os ovos podem resistir por mais de um ano no seco, eclodindo em poucos minutos assim que entram em contato com a água da rega.\n\n[ENTER] para avançar.";
    
    [TextArea(5, 10)] 
    public string textoAcaoPrato = "TRATAMENTO E PREVENÇÃO\n\nA solução ideal é preencher o prato com areia até a borda. Isso elimina o acúmulo de água parada, impedindo que a fêmea encontre local para a postura. A areia mantém a umidade para a planta, mas bloqueia o ciclo de vida do mosquito.\n\nUse a PÁ para cobrir o prato com areia.";

    [Header("Textos - Foco 2 (Bromélia)")]
    [TextArea(5, 10)] 
    public string textoIntroBromelia = "FOCO 2: BROMÉLIAS\n\nEmbora não sejam o habitat preferencial, em áreas de alta infestação as fêmeas utilizam a água acumulada nas folhas como alternativa. Por serem criadouros naturais, o tratamento deve ser biológico para não agredir a planta.\n\n[ENTER] para avançar.";
    
    [TextArea(5, 10)] 
    public string textoAcaoBromelia = "TRATAMENTO BIOLÓGICO\n\nUtilizamos HÚMUS DE MINHOCA para tornar a água hostil ao mosquito. O composto orgânico reduz o pH da água e aumenta sua turbidez, dificultando a proliferação das larvas enquanto nutre a bromélia.\n\nAplique o COMPOSTO no centro da bromélia.";

    [Header("Finalização")]
    [TextArea(5, 10)] 
    public string textoFinal = "DIORAMA NEUTRALIZADO\n\nVocê tratou criadouros artificiais e naturais. Lembre-se: cerca de 80% dos focos estão dentro das residências. A inspeção semanal é fundamental para interromper o ciclo do mosquito, que leva de 7 a 10 dias.\n\nVigilância semanal é a melhor prevenção.";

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

    private void AtivarFerramenta(GameObject ferramenta)
    {
        DesativarTodasFerramentas(); 
        if (ferramenta != null) ferramenta.SetActive(true);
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