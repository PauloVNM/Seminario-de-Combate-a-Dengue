using UnityEngine;

public class SistemaPegarObjetos : MonoBehaviour
{
    [Header("Configurações")]
    public float distanciaInteracao = 3f;
    public float velocidadeRotacao = 5f; // Valor drasticamente reduzido para o mouse
    public Camera cameraJogador;
    public Transform pontoDeSegurar; 

    [Header("Física")]
    public Collider colisorJogador;

    private Rigidbody objetoSegurado;
    private Collider[] colisoresObjetoSegurado;

    void Update()
    {
        // 1. Lógica de pegar e soltar (Botão esquerdo do mouse)
        if (Input.GetMouseButtonDown(0))
        {
            if (objetoSegurado == null) TentarPegarObjeto();
            else SoltarObjeto();
        }

        // 2. Lógica de rotação livre (Botão direito pressionado + Movimento do mouse)
        if (objetoSegurado != null && Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * velocidadeRotacao;
            float mouseY = Input.GetAxis("Mouse Y") * velocidadeRotacao;

            // Gira no eixo Y absoluto (Esquerda/Direita)
            // Se achar que está invertido, basta tirar o sinal de menos (-) do mouseX
            objetoSegurado.transform.Rotate(Vector3.up, -mouseX, Space.World);

            // Gira no eixo X local da CÂMERA (Cima/Baixo)
            // Se achar que está invertido, adicione um sinal de menos (-) no mouseY
            objetoSegurado.transform.Rotate(cameraJogador.transform.right, mouseY, Space.World);
        }
    }

    void TentarPegarObjeto()
    {
        Ray raio = new Ray(cameraJogador.transform.position, cameraJogador.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(raio, out hit, distanciaInteracao))
        {
            Rigidbody rb = hit.collider.attachedRigidbody;
            
            if (rb != null)
            {
                objetoSegurado = rb;
                
                if (colisorJogador != null)
                {
                    colisoresObjetoSegurado = objetoSegurado.GetComponentsInChildren<Collider>();
                    foreach (Collider col in colisoresObjetoSegurado)
                    {
                        Physics.IgnoreCollision(colisorJogador, col, true);
                    }
                }

                objetoSegurado.isKinematic = true; 
                objetoSegurado.interpolation = RigidbodyInterpolation.None;
                
                objetoSegurado.transform.position = pontoDeSegurar.position;
                objetoSegurado.transform.parent = pontoDeSegurar;
            }
        }
    }

    void SoltarObjeto()
    {
        objetoSegurado.transform.parent = null;
        objetoSegurado.isKinematic = false;
        objetoSegurado.interpolation = RigidbodyInterpolation.Interpolate;
        
        if (colisorJogador != null && colisoresObjetoSegurado != null)
        {
            foreach (Collider col in colisoresObjetoSegurado)
            {
                Physics.IgnoreCollision(colisorJogador, col, false);
            }
        }

        objetoSegurado = null;
        colisoresObjetoSegurado = null;
    }
}