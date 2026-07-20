using UnityEngine;
using UnityEngine.UI;

public class MenuControlador : MonoBehaviour
{
    [Header("Câmeras")]
    public GameObject cameraMenu;
    public GameObject jogadorFPS; 

    [Header("Interface")]
    public GameObject canvasMenu; // Aqui vai o seu Canvas_MenuInicial
    public Button botaoJogar;
    public GameObject hudPontoBranco;

    [Header("Sistemas do Jogo")]
    public GameObject dioramaController; // Arraste o objeto "DigramaDeContrução" aqui

    void Start()
    {
        // Setup Inicial: Menu ligado, resto desligado
        cameraMenu.SetActive(true);
        jogadorFPS.SetActive(false);
        canvasMenu.SetActive(true);
        
        if (hudPontoBranco != null) hudPontoBranco.SetActive(false);
        if (dioramaController != null) dioramaController.SetActive(false);

        botaoJogar.onClick.AddListener(IniciarSeminario);

        // Mouse livre para clicar no botão
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void IniciarSeminario()
    {
        // 1. Troca a visão
        cameraMenu.SetActive(false);
        jogadorFPS.SetActive(true);

        // 2. Mata o Menu e liga a Mira (HUD)
        canvasMenu.SetActive(false); 
        if (hudPontoBranco != null) hudPontoBranco.SetActive(true);

        // 3. Ativa a lógica do seminário (quadro de textos, etc)
        if (dioramaController != null) dioramaController.SetActive(true);

        // 4. Trava o mouse para o controle FPS
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        Debug.Log("Seminário 2026 iniciado com sucesso.");
    }
}