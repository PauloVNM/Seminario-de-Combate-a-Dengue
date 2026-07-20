using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.UI;

public class GeradorDioramaPlantas
{
    [MenuItem("Ferramentas/Gerar Diorama (Plantas)")]
    public static void Criar()
    {
        // ==========================================
        // 1. RAIZ DO DIORAMA (O Cérebro e a Área)
        // ==========================================
        GameObject root = new GameObject("DiogramaVasoDePlanta");
        root.transform.localPosition = new Vector3(-10f, 1.35f, 10f);
        root.transform.localRotation = Quaternion.Euler(-90f, 0f, -208.433f);
        root.transform.localScale = new Vector3(40f, 40f, 40f);

        SphereCollider colArea = root.AddComponent<SphereCollider>();
        colArea.isTrigger = true;
        colArea.radius = 0.13f;

        ControladorSeminarioPlantas controlador = root.AddComponent<ControladorSeminarioPlantas>();

        // ==========================================
        // 2. CONTAINER DE OBJETOS VISUAIS
        // ==========================================
        GameObject container = new GameObject("ObjetosDeMecanica");
        Undo.SetTransformParent(container.transform, root.transform, "Parent Container");
        container.transform.localPosition = new Vector3(0.014201221f, -0.010133204f, -0.024772195f);
        container.transform.localRotation = new Quaternion(-0.17365684f, 0.6854512f, 0.6854512f, -0.17365684f);
        container.transform.localScale = new Vector3(0.025f, 0.025f, 0.025f);

        // ==========================================
        // 3. O QUADRO E A UI
        // ==========================================
        GameObject quadro = CriarObjetoMesh("Quadro", container.transform, 
            new Vector3(1.3504641f, 0.6238874f, 2.697751f), 
            new Quaternion(0f, -0.76494545f, -0.000000007450579f, -0.644095f), 
            new Vector3(100f, 100f, 100f), 
            "764bd62ed56acdd4e9a277e0ff929aa8", "63b51c9e9d717434c813be3c04fd399e");
        
        MeshCollider quadroCol = quadro.AddComponent<MeshCollider>();
        quadroCol.convex = true;

        GameObject canvasGO = new GameObject("Canvas_Instrucao");
        Undo.SetTransformParent(canvasGO.transform, quadro.transform, "Parent Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        
        RectTransform rectCanvas = canvasGO.GetComponent<RectTransform>();
        rectCanvas.localPosition = Vector3.zero;
        rectCanvas.localRotation = new Quaternion(0, 1, 0, 0); // 180 Y
        rectCanvas.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        rectCanvas.sizeDelta = new Vector2(1.4695449f, 1.1248908f);

        GameObject textoGO = new GameObject("Texto_TMP");
        Undo.SetTransformParent(textoGO.transform, canvasGO.transform, "Parent Texto");
        TextMeshProUGUI textoTMP = textoGO.AddComponent<TextMeshProUGUI>();
        textoTMP.text = "OBJETIVO:\n\nUse a areia para eliminar a água parada.";
        textoTMP.fontSize = 6f;
        textoTMP.color = Color.black;
        textoTMP.alignment = (TextAlignmentOptions)257;
        textoTMP.margin = new Vector4(-15.620805f, -0.34809497f, -14.029504f, 0);

        RectTransform rectTexto = textoGO.GetComponent<RectTransform>();
        rectTexto.localPosition = new Vector3(0, 0, -0.125f);
        rectTexto.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        rectTexto.sizeDelta = new Vector2(100f, 100f);

        controlador.textoQuadro = textoTMP; // Amarra o Quadro no Controlador

        // ==========================================
        // 4. FOCO 1: PRATO COM ÁGUA
        // ==========================================
        GameObject prato = CriarObjetoMesh("Prato com agua", container.transform,
            new Vector3(0.46174473f, 0.68968785f, 0.61496073f),
            new Quaternion(0.17365684f, -0.6854512f, -0.6854512f, -0.17365684f),
            new Vector3(30f, 30f, 30f),
            "bc2cd4f552720cb409675660201732e7", "ea929b2ae6f3e90629bedb4c50bc4dc8");

        FocoPrato scriptPrato = prato.AddComponent<FocoPrato>();
        scriptPrato.controladorSeminario = controlador;
        scriptPrato.novaPosicaoZ = 0.00132f;

        // Filho: Agua (Prato)
        GameObject aguaPrato = CriarAguaEsfera("Agua", prato.transform,
            new Vector3(0f, 0f, 0.00053333055f), Quaternion.identity,
            new Vector3(0.018333334f, 0.018333333f, 0.0003333333f),
            "da8ce63783a155147bc85d4e2a02152a");

        scriptPrato.objetoConteudo = aguaPrato.transform;
        
        // Puxa o material da areia já conhecido
        string matAreia = AssetDatabase.GUIDToAssetPath("2818c738906c1c23c81acc8d3aa9e4be");
        if (!string.IsNullOrEmpty(matAreia)) scriptPrato.materialAreia = AssetDatabase.LoadAssetAtPath<Material>(matAreia);

        // ==========================================
        // 5. FOCO 2: BROMÉLIA
        // ==========================================
        GameObject bromelia = CriarObjetoMesh("Bromélia", container.transform,
            new Vector3(1.6056533f, 0.4388883f, -0.46188384f),
            new Quaternion(-0.70710677f, 0f, 0f, 0.70710677f),
            new Vector3(100f, 100f, 100f),
            "60ff296c99b37a348b9b026da78eb419", "d87f2fb2b7a6bd04c8cb02eb9cae4439");

        FocoBromelia scriptBromelia = bromelia.AddComponent<FocoBromelia>();
        scriptBromelia.controladorSeminario = controlador;

        // Filho: Agua (Bromélia)
        GameObject aguaBromelia = CriarAguaEsfera("Agua (1)", bromelia.transform,
            new Vector3(-0.00002f, -0.00007f, 0.00387f),
            new Quaternion(0f, 0f, -0.96937436f, -0.24558784f),
            new Vector3(0.002f, 0.002f, 0.0001f),
            "da8ce63783a155147bc85d4e2a02152a");

        scriptBromelia.objetoAgua = aguaBromelia.transform;

        // ==========================================
        // 6. FINALIZAÇÃO
        // ==========================================
        Undo.RegisterCreatedObjectUndo(root, "Gerar Diorama Plantas Completo");
        Selection.activeGameObject = root;
        Debug.Log("Diorama Plantas gerado e amarrado à Máquina de Estados com sucesso!");
    }

    // --- FUNÇÕES UTILITÁRIAS PARA MANTER O CÓDIGO LIMPO ---

    private static GameObject CriarObjetoMesh(string nome, Transform pai, Vector3 pos, Quaternion rot, Vector3 scale, string meshGuid, string matGuid)
    {
        GameObject obj = new GameObject(nome);
        Undo.SetTransformParent(obj.transform, pai, "Parent " + nome);
        obj.transform.localPosition = pos;
        obj.transform.localRotation = rot;
        obj.transform.localScale = scale;

        MeshFilter mf = obj.AddComponent<MeshFilter>();
        string mPath = AssetDatabase.GUIDToAssetPath(meshGuid);
        if (!string.IsNullOrEmpty(mPath)) mf.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(mPath);

        MeshRenderer mr = obj.AddComponent<MeshRenderer>();
        string matPath = AssetDatabase.GUIDToAssetPath(matGuid);
        if (!string.IsNullOrEmpty(matPath)) mr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(matPath);

        return obj;
    }

    private static GameObject CriarAguaEsfera(string nome, Transform pai, Vector3 pos, Quaternion rot, Vector3 scale, string matGuid)
    {
        GameObject agua = new GameObject(nome);
        Undo.SetTransformParent(agua.transform, pai, "Parent Agua");
        agua.transform.localPosition = pos;
        agua.transform.localRotation = rot;
        agua.transform.localScale = scale;

        MeshFilter mf = agua.AddComponent<MeshFilter>();
        GameObject tempSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mf.sharedMesh = tempSphere.GetComponent<MeshFilter>().sharedMesh;
        GameObject.DestroyImmediate(tempSphere);

        MeshRenderer mr = agua.AddComponent<MeshRenderer>();
        string matPath = AssetDatabase.GUIDToAssetPath(matGuid);
        if (!string.IsNullOrEmpty(matPath)) mr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(matPath);

        SphereCollider col = agua.AddComponent<SphereCollider>();
        col.isTrigger = false;
        col.radius = 0.5f;

        return agua;
    }
}