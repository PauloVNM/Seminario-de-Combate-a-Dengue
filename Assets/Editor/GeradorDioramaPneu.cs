using UnityEngine;
using UnityEditor;

public class GeradorDioramaPneu
{
    [MenuItem("Ferramentas/Configurar Pneu Selecionado")]
    public static void ConfigurarPneu()
    {
        GameObject pneu = Selection.activeGameObject;
        
        if (pneu == null)
        {
            Debug.LogWarning("Selecione o objeto do Pneu na aba Hierarchy primeiro!");
            return;
        }

        // 1. Prepara a Física para o SistemaPegarObjetos
        if (pneu.GetComponent<Rigidbody>() == null)
        {
            Rigidbody rb = pneu.AddComponent<Rigidbody>();
            rb.mass = 2f;
        }

        if (pneu.GetComponent<Collider>() == null)
        {
            MeshCollider col = pneu.AddComponent<MeshCollider>();
            col.convex = true; // Necessário para Rigidbody dinâmico interagir com a mão
        }

        // 2. Cria a Água (Máscara Geométrica)
        GameObject agua = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        agua.name = "Agua_Interna";
        Undo.RegisterCreatedObjectUndo(agua, "Criar Agua do Pneu");
        Undo.SetTransformParent(agua.transform, pneu.transform, "Parent Agua");
        
        // Achatando o cilindro para virar um "espelho d'água"
        agua.transform.localPosition = new Vector3(0f, 0.05f, 0f);
        agua.transform.localScale = new Vector3(0.8f, 0.001f, 0.8f);
        
        // Remove a colisão da água para o Raycast do jogador não pescar a água em vez do pneu
        GameObject.DestroyImmediate(agua.GetComponent<Collider>());

        // 3. Associa a Mecânica
        EscoamentoAgua script = pneu.GetComponent<EscoamentoAgua>();
        if (script == null) script = pneu.AddComponent<EscoamentoAgua>();
        
        script.objetoAgua = agua.transform;

        Debug.Log("Pneu configurado! Física, colisões e escoamento aplicados.");
    }
}