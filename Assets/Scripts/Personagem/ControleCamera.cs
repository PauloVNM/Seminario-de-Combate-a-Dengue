using UnityEngine;

public class ControleCamera : MonoBehaviour
{
    public Transform corpoPersonagem;
    public float sensibilidade = 15f; 

    private float rotacaoX = 0f;

    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // TRAVA: Se o botão direito (1) estiver sendo pressionado, a câmera ignora o mouse
        // Isso permite usar o mouse exclusivamente para manipular objetos nesse momento.
        if (Input.GetMouseButton(1)) return;

        float mouseX = Input.GetAxis("Mouse X") * sensibilidade;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidade;

        rotacaoX -= mouseY;
        rotacaoX = Mathf.Clamp(rotacaoX, -90f, 90f); 
        transform.localRotation = Quaternion.Euler(rotacaoX, 0f, 0f);

        corpoPersonagem.Rotate(Vector3.up * mouseX);
    }
}