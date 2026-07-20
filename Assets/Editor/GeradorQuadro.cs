using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.UI;

public class GeradorQuadro
{
    [MenuItem("Ferramentas/Gerar Quadro de Instrução")]
    public static void Criar()
    {
        // 1. Criar o objeto raiz 'Quadro'
        GameObject quadro = new GameObject("Quadro");
        
        // Transform do Quadro (Posição e Rotação exatas do YAML)
        quadro.transform.localPosition = new Vector3(0f, 1f, 0f);
        quadro.transform.localRotation = Quaternion.Euler(0, -51.763004f, 0);
        quadro.transform.localScale = new Vector3(100f, 100f, 100f);

        // Associar o Mesh exato via GUID
        MeshFilter meshFilter = quadro.AddComponent<MeshFilter>();
        string meshPath = AssetDatabase.GUIDToAssetPath("764bd62ed56acdd4e9a277e0ff929aa8");
        if (!string.IsNullOrEmpty(meshPath))
        {
            meshFilter.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        }
        else
        {
            Debug.LogWarning("Mesh do Quadro não encontrado. Verifique se o GUID está correto no projeto.");
        }

        // Associar o Material exato via GUID
        MeshRenderer meshRenderer = quadro.AddComponent<MeshRenderer>();
        string matPath = AssetDatabase.GUIDToAssetPath("63b51c9e9d717434c813be3c04fd399e");
        if (!string.IsNullOrEmpty(matPath))
        {
            meshRenderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        }
        else
        {
            Debug.LogWarning("Material do Quadro não encontrado.");
        }

        // 2. Criar o Canvas_Instrucao (Filho do Quadro)
        GameObject objCanvas = new GameObject("Canvas_Instrucao");
        Undo.SetTransformParent(objCanvas.transform, quadro.transform, "Parent Canvas");

        Canvas canvas = objCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        objCanvas.AddComponent<CanvasScaler>();
        objCanvas.AddComponent<GraphicRaycaster>();

        // RectTransform do Canvas
        RectTransform canvasRect = objCanvas.GetComponent<RectTransform>();
        canvasRect.localPosition = Vector3.zero;
        canvasRect.localRotation = new Quaternion(0, 1, 0, 0); // 180 graus Y
        canvasRect.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        canvasRect.anchoredPosition = new Vector2(0, 0.003493f);
        canvasRect.sizeDelta = new Vector2(1.4695449f, 1.1248908f);

        // 3. Criar o Texto_TMP (Filho do Canvas)
        GameObject objTexto = new GameObject("Texto_TMP");
        Undo.SetTransformParent(objTexto.transform, objCanvas.transform, "Parent Texto");

        objTexto.AddComponent<CanvasRenderer>();
        TextMeshProUGUI texto = objTexto.AddComponent<TextMeshProUGUI>();

        texto.text = "OBJETIVO:\n\nUse a areia para eliminar a água parada.";
        texto.fontSize = 6f;
        texto.color = Color.black;
        texto.alignment = (TextAlignmentOptions)257; // Valor exato do YAML
        
        // Inserindo a margem específica que faltou
        texto.margin = new Vector4(-15.620805f, -0.34809497f, -14.029504f, 0);

        // RectTransform do Texto
        RectTransform textRect = objTexto.GetComponent<RectTransform>();
        textRect.localPosition = new Vector3(0, 0, -0.125f);
        textRect.localRotation = Quaternion.identity;
        textRect.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        textRect.anchoredPosition = new Vector2(0, 0.029f);
        textRect.sizeDelta = new Vector2(100f, 100f);

        // 4. Finalizar
        Undo.RegisterCreatedObjectUndo(quadro, "Gerar Quadro Automatizado");
        Selection.activeGameObject = quadro;
    }
}