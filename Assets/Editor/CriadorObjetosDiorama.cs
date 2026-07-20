using UnityEngine;
using UnityEditor;

public class CriadorObjetosDiorama : EditorWindow
{
    [MenuItem("Ferramentas/Criar Tanque Completo")]
    public static void CriarTanque()
    {
        // 1. Criar o objeto raiz
        GameObject tanquePai = new GameObject("Tanque_Novo");
        Undo.RegisterCreatedObjectUndo(tanquePai, "Criar Tanque");

        // Configurar Tag e Layer (Layer 2 = Ignore Raycast)
        tanquePai.tag = "Tanque";
        tanquePai.layer = 2;

        // 2. Adicionar Componentes de Física
        Rigidbody rb = tanquePai.AddComponent<Rigidbody>();
        rb.mass = 5;
        rb.isKinematic = true;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // Adiciona um MeshCollider básico (você precisará arrastar o mesh depois)
        MeshCollider col = tanquePai.AddComponent<MeshCollider>();
        col.convex = true;

        // 3. Criar a Hierarquia de Filhos
        GameObject objetoAgua = new GameObject("Agua");
        objetoAgua.transform.SetParent(tanquePai.transform);
        objetoAgua.transform.localPosition = Vector3.zero;

        GameObject marcadorAlta = new GameObject("Agua Alta");
        marcadorAlta.transform.SetParent(tanquePai.transform);
        marcadorAlta.transform.localPosition = new Vector3(0, 0.1f, 0); // Altura padrão aproximada

        GameObject marcadorBaixa = new GameObject("Agua Baixa");
        marcadorBaixa.transform.SetParent(tanquePai.transform);
        marcadorBaixa.transform.localPosition = new Vector3(0, -0.05f, 0); // Fundo padrão aproximado

        // 4. Adicionar e Configurar Scripts
        LimpezaTanque scriptLimpeza = tanquePai.AddComponent<LimpezaTanque>();
        EscoamentoAgua scriptEscoamento = tanquePai.AddComponent<EscoamentoAgua>();

        // Tentar encontrar o controlador na cena automaticamente
        ControladorSeminarioConstrucao ctrl = Object.FindObjectOfType<ControladorSeminarioConstrucao>();
        if (ctrl != null)
        {
            scriptLimpeza.controlador = ctrl;
            // Opcional: Se quiser que ele já preencha o slot do Tanque no controlador
            // ctrl.tanqueFisico = tanquePai; 
        }

        // Configurar referências do Escoamento
        scriptEscoamento.objetoAgua = objetoAgua.transform;
        scriptEscoamento.marcadorAguaAlta = marcadorAlta.transform;
        scriptEscoamento.marcadorAguaBaixa = marcadorBaixa.transform;
        scriptEscoamento.anguloEscoamento = 60f;
        scriptEscoamento.velocidadeQueda = 0.05f;

        // 5. Finalização
        Selection.activeGameObject = tanquePai;
        Debug.Log("Estrutura do Tanque criada com sucesso! Não esqueça de adicionar os Meshes.");
    }
}