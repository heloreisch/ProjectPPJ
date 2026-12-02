
using UnityEngine;

public class BolaRolante : MonoBehaviour
{
    public Transform destino;
    public Transform plataforma;

    public float forca = 12f;
    public float velocidadeMaxima = 8f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (rb == null || destino == null || plataforma == null)
            return;

        Vector3 direcao = Vector3.ProjectOnPlane(
            destino.position - transform.position,
            plataforma.up
        ).normalized;

        rb.AddForce(direcao * forca, ForceMode.Acceleration);

        float velocidade = Vector3.Dot(rb.velocity, direcao);

        if (velocidade > velocidadeMaxima)
        {
            rb.velocity -= direcao *
                (velocidade - velocidadeMaxima);
        }

        float distancia = Vector3.ProjectOnPlane(
            destino.position - transform.position,
            plataforma.up
        ).magnitude;

        if (distancia < 0.6f)
        {
            Destroy(gameObject);
        }
    }
}
