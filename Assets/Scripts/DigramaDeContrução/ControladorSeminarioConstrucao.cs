using UnityEngine;
using TMPro;

public class ControladorSeminarioConstrucao : MonoBehaviour
{
    public enum Fase { 
        IntroTanque, EscovarTanque, EsvaziarTanque, GuardarTanque, 
        IntroBalde, EsvaziarBalde, GuardarBalde, 
        IntroPneu, EsvaziarPneu, GuardarPneu, 
        Conclusao 
    }
    public Fase faseAtual = Fase.IntroTanque;

    [Header("Referências")]
    public GameObject ferramentaEscova;
    public TextMeshProUGUI textoQuadro;

    [Header("Objetos Físicos")]
    public GameObject tanqueFisico;
    public GameObject baldeFisico;
    public GameObject pneuFisico;

    [Header("Textos - Foco 1 (Tanque)")]
    [TextArea(5, 10)]
    public string txtIntroTanque = "FOCO 1: CANTEIRO DE OBRAS\n\nÁreas de construção são críticas. Materiais mal armazenados e ferramentas expostas acumulam água da chuva, criando o ambiente perfeito para a reprodução do Aedes aegypti.\n\n[ENTER] para iniciar a inspeção.";
    
    [TextArea(5, 10)]
    public string txtAcaoTanque = "PASSO 1: LIMPEZA MECÂNICA\n\nOvos do mosquito podem resistir a longos períodos de seca grudados nas paredes dos recipientes. \n\nUse a ESCOVA para descolar os ovos das paredes do tanque antes de qualquer outra ação.";

    [TextArea(5, 10)]
    public string txtEsvaziarTanque = "PASSO 2: DESCARTE\n\nCom os ovos soltos na água, o próximo passo é a eliminação do criadouro.\n\nPegue o tanque e VIRE-O completamente para escoar a água em local seguro.";

    [TextArea(5, 10)]
    public string txtGuardarTanque = "PASSO 3: ARMAZENAMENTO CORRETO\n\nTanques vazios ao relento voltam a encher na próxima chuva.\n\nGuarde o tanque no ABRIGO COBERTO. Manter objetos protegidos da chuva é a única forma de evitar que o ciclo recomece.";

    [Header("Textos - Foco 2 (Balde)")]
    [TextArea(5, 10)]
    public string txtIntroBalde = "FOCO 2: RECIPIENTES MENORES\n\nBaldes e latas de tinta são os criadouros mais comuns em obras. Por serem leves, são esquecidos em cantos onde a água acumula silenciosamente.\n\n[ENTER] para tratar este foco.";

    [TextArea(5, 10)]
    public string txtEsvaziarBalde = "AÇÃO IMEDIATA\n\nNão permita que o balde se torne um berçário de mosquitos.\n\nPegue o balde e ESVAZIE toda a água parada.";

    [TextArea(5, 10)]
    public string txtGuardarBalde = "VEDAÇÃO NATURAL\n\nObjetos côncavos devem ser armazenados de forma que não acumulem líquidos.\n\nGuarde o balde no abrigo VIRADO PARA BAIXO.";

    [Header("Textos - Foco 3 (Pneu)")]
    [TextArea(5, 10)]
    public string txtIntroPneu = "FOCO 3: O DESAFIO DO PNEU\n\nPneus são um dos focos mais difíceis de controlar. O formato circular interno retém água mesmo quando o pneu é movido, e o material mantém o calor, acelerando a eclosão dos ovos.\n\n[ENTER] para avançar.";

    [TextArea(5, 10)]
    public string txtEsvaziarPneu = "MANOBRA DE ESCOAMENTO\n\nDevido à borda interna, é necessário virar o pneu em vários ângulos para garantir que não reste nenhuma gota.\n\nVIRE O PNEU até que ele esteja totalmente seco.";

    [TextArea(5, 10)]
    public string txtGuardarPneu = "DESTINAÇÃO FINAL\n\nPneus devem ser mantidos em locais secos e cobertos, ou destinados à reciclagem.\n\nEncaixe o pneu no SUPORTE para finalizar a organização do canteiro.";

    [Header("Conclusão")]
    [TextArea(5, 10)]
    public string txtFinal = "DIORAMA CONCLUÍDO\n\nParabéns! Você neutralizou os principais focos deste cenário. \n\nA conscientização no ambiente de trabalho e a inspeção semanal são nossas melhores armas contra a Dengue, Zika e Chikungunya.\n\nSeminário encerrado.";

    private bool jogadorNaArea = false; 

    void Start()
    {
        if (ferramentaEscova != null) ferramentaEscova.SetActive(false);
        
        TravarObjeto(tanqueFisico);
        TravarObjeto(baldeFisico);
        TravarObjeto(pneuFisico);

        AtualizarQuadro(txtIntroTanque);
    }

    void Update()
    {
        if (!jogadorNaArea) return; 

        CheckEsvaziamento(tanqueFisico, Fase.EsvaziarTanque, Fase.GuardarTanque, txtGuardarTanque);
        CheckEsvaziamento(baldeFisico, Fase.EsvaziarBalde, Fase.GuardarBalde, txtGuardarBalde);
        CheckEsvaziamento(pneuFisico, Fase.EsvaziarPneu, Fase.GuardarPneu, txtGuardarPneu);

        if (Input.GetKeyDown(KeyCode.Return))
        {
            AvancarFaseIntro();
        }
    }

    private void AvancarFaseIntro()
    {
        if (faseAtual == Fase.IntroTanque)
        {
            faseAtual = Fase.EscovarTanque;
            if (ferramentaEscova != null) ferramentaEscova.SetActive(true);
            AtualizarQuadro(txtAcaoTanque);
        }
        else if (faseAtual == Fase.IntroBalde)
        {
            faseAtual = Fase.EsvaziarBalde;
            LiberarObjeto(baldeFisico);
            AtualizarQuadro(txtEsvaziarBalde);
        }
        else if (faseAtual == Fase.IntroPneu)
        {
            faseAtual = Fase.EsvaziarPneu;
            LiberarObjeto(pneuFisico);
            AtualizarQuadro(txtEsvaziarPneu);
        }
    }

    private void CheckEsvaziamento(GameObject obj, Fase faseDeEsvaziar, Fase faseSeguinte, string proximoTexto)
    {
        if (faseAtual == faseDeEsvaziar)
        {
            EscoamentoAgua esc = obj.GetComponent<EscoamentoAgua>();
            if (esc != null && esc.esvaziado)
            {
                faseAtual = faseSeguinte;
                AtualizarQuadro(proximoTexto);
            }
        }
    }

    public void ConcluirLimpezaTanque()
    {
        if (ferramentaEscova != null) ferramentaEscova.SetActive(false);
        faseAtual = Fase.EsvaziarTanque;
        LiberarObjeto(tanqueFisico);
        AtualizarQuadro(txtEsvaziarTanque);
    }

    public bool PodeGuardar(string tag)
    {
        if (tag == "Tanque") return faseAtual == Fase.GuardarTanque;
        if (tag == "Balde") return faseAtual == Fase.GuardarBalde;
        if (tag == "Pneu") return faseAtual == Fase.GuardarPneu;
        return false;
    }

    public void ItemGuardado(string tag)
    {
        if (tag == "Tanque" && faseAtual == Fase.GuardarTanque)
        {
            faseAtual = Fase.IntroBalde;
            AtualizarQuadro(txtIntroBalde);
        }
        else if (tag == "Balde" && faseAtual == Fase.GuardarBalde)
        {
            faseAtual = Fase.IntroPneu;
            AtualizarQuadro(txtIntroPneu);
        }
        else if (tag == "Pneu" && faseAtual == Fase.GuardarPneu)
        {
            faseAtual = Fase.Conclusao;
            AtualizarQuadro(txtFinal);
        }
    }

    private void TravarObjeto(GameObject obj)
    {
        if (obj == null) return;
        if (obj.GetComponent<Rigidbody>()) obj.GetComponent<Rigidbody>().isKinematic = true;
        obj.layer = 2; 
    }

    private void LiberarObjeto(GameObject obj)
    {
        if (obj == null) return;
        if (obj.GetComponent<Rigidbody>()) obj.GetComponent<Rigidbody>().isKinematic = false;
        obj.layer = 0; 
    }

    private void AtualizarQuadro(string t) { if (textoQuadro != null) textoQuadro.text = t; }
    private void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) jogadorNaArea = true; }
    private void OnTriggerExit(Collider other) { if (other.CompareTag("Player")) jogadorNaArea = false; }
}