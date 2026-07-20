using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class CriadorEstruturaMenu : EditorWindow
{
    [MenuItem("Ferramentas/Criar Estrutura de Menu")]
    public static void GerarMenu()
    {
        // 1. Garantir EventSystem
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
            Undo.RegisterCreatedObjectUndo(es, "Criar EventSystem");
        }

        // 2. Criar Câmera do Menu (Visão de Cima)
        GameObject camMenuObj = new GameObject("CameraMenu");
        Camera cam = camMenuObj.AddComponent<Camera>();
        camMenuObj.transform.position = new Vector3(0, 10, 0); // Posição alta
        camMenuObj.transform.rotation = Quaternion.Euler(90, 0, 0); // Olhando direto para baixo
        Undo.RegisterCreatedObjectUndo(camMenuObj, "Criar Camera Menu");

        // 3. Criar Canvas do Menu
        GameObject canvasObj = new GameObject("Canvas_MenuInicial");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.AddComponent<GraphicRaycaster>();
        Undo.RegisterCreatedObjectUndo(canvasObj, "Criar Canvas Menu");

        // 4. Criar Fundo Escuro (Opcional, para dar contraste)
        GameObject painel = new GameObject("FundoPreto");
        painel.transform.SetParent(canvasObj.transform, false);
        Image imgFundo = painel.AddComponent<Image>();
        imgFundo.color = new Color(0, 0, 0, 0.4f);
        RectTransform rtFundo = painel.GetComponent<RectTransform>();
        rtFundo.anchorMin = Vector2.zero;
        rtFundo.anchorMax = Vector2.one;
        rtFundo.sizeDelta = Vector2.zero;

        // 5. Criar Título
        GameObject tituloObj = new GameObject("Titulo");
        tituloObj.transform.SetParent(canvasObj.transform, false);
        TextMeshProUGUI txtTitulo = tituloObj.AddComponent<TextMeshProUGUI>();
        txtTitulo.text = "SEMINÁRIO DE FOCOS 2026";
        txtTitulo.fontSize = 72;
        txtTitulo.alignment = TextAlignmentOptions.Center;
        txtTitulo.color = Color.white;
        RectTransform rtTitulo = tituloObj.GetComponent<RectTransform>();
        rtTitulo.anchoredPosition = new Vector2(0, 100);
        rtTitulo.sizeDelta = new Vector2(1000, 200);

        // 6. Criar Botão Jogar
        GameObject btnObj = new GameObject("BotaoJogar");
        btnObj.transform.SetParent(canvasObj.transform, false);
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.6f, 0.2f); // Verde
        Button btn = btnObj.AddComponent<Button>();
        RectTransform rtBtn = btnObj.GetComponent<RectTransform>();
        rtBtn.anchoredPosition = new Vector2(0, -100);
        rtBtn.sizeDelta = new Vector2(300, 80);

        // Texto do Botão
        GameObject btnTxtObj = new GameObject("Text");
        btnTxtObj.transform.SetParent(btnObj.transform, false);
        TextMeshProUGUI btnTxt = btnTxtObj.AddComponent<TextMeshProUGUI>();
        btnTxt.text = "INICIAR INSPEÇÃO";
        btnTxt.fontSize = 24;
        btnTxt.alignment = TextAlignmentOptions.Center;
        btnTxt.color = Color.white;
        ((RectTransform)btnTxtObj.transform).sizeDelta = rtBtn.sizeDelta;

        // 7. Criar o Objeto Gerenciador e Vincular Tudo
        GameObject gerenciador = new GameObject("GerenciadorMenu");
        MenuControlador scriptMenu = gerenciador.AddComponent<MenuControlador>();
        Undo.RegisterCreatedObjectUndo(gerenciador, "Criar Gerenciador");

        // Atribui as referências automáticas
        scriptMenu.cameraMenu = camMenuObj;
        scriptMenu.canvasMenu = canvasObj;
        scriptMenu.botaoJogar = btn;

        // Tenta achar o jogador e a HUD na cena
        scriptMenu.jogadorFPS = GameObject.Find("Jogador"); // Ajuste o nome se for diferente
        GameObject hud = GameObject.Find("HUD_Canvas");
        if (hud != null) scriptMenu.hudPontoBranco = hud;

        Selection.activeGameObject = gerenciador;
        Debug.Log("Estrutura de Menu montada. Verifique se o objeto 'Jogador' foi encontrado.");
    }
}