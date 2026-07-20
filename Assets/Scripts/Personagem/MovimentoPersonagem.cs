using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovimentoPersonagem : MonoBehaviour
{
    public float velocidade = 5f;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Lê o input usando o sistema clássico (Input Manager)
        float inputX = Input.GetAxis("Horizontal");
        float inputY = Input.GetAxis("Vertical");

        // Aplica o movimento baseado nas direções locais do corpo
        Vector3 movimento = (transform.right * inputX + transform.forward * inputY) * velocidade;
        
        // No Unity 2019, a propriedade usa a nomenclatura 'velocity'
        rb.velocity = new Vector3(movimento.x, rb.velocity.y, movimento.z);
    }
}