using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CriadorHUD : EditorWindow
{
    [MenuItem("Ferramentas/Criar HUD Basica")]
    public static void CriarHUD()
    {
        // 1. Garante que o EventSystem existe (necessário para UI)
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
            Undo.RegisterCreatedObjectUndo(eventSystem, "Criar EventSystem");
        }

        // 2. Criar o Canvas principal
        GameObject canvasObj = new GameObject("HUD_Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10; // Garante que fica por cima de tudo

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObj.AddComponent<GraphicRaycaster>();
        Undo.RegisterCreatedObjectUndo(canvasObj, "Criar HUD");

        // 3. Criar o Ponto Branco (Retícula)
        GameObject reticulaObj = new GameObject("PontoBranco");
        reticulaObj.transform.SetParent(canvasObj.transform, false);
        Image img = reticulaObj.AddComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0.8f); // Branco com leve transparência
        img.raycastTarget = false; // Ignora cliques para não bugar o Raycast do jogador

        RectTransform rectRet = reticulaObj.GetComponent<RectTransform>();
        rectRet.sizeDelta = new Vector2(6, 6); // Tamanho pequeno (6x6 pixels)
        rectRet.anchoredPosition = Vector2.zero; // Exatamente no centro

        Selection.activeGameObject = canvasObj;
        Debug.Log("HUD criada apenas com o ponto de mira.");
    }
}