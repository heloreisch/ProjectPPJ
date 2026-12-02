
using UnityEngine;

public class EsteiraLateral : MonoBehaviour
{
    public enum Direcao
    {
        Esquerda,
        Direita
    }

    [Header("Configuração")]
    public Direcao direcao = Direcao.Esquerda;

    [Header("Força da esteira")]
    public float forca = 15f;
    public float velocidadeMaxima = 5f;

    private void OnTriggerStay(Collider other)
    {
        if (!other.transform.root.CompareTag("Player"))
            return;

        Rigidbody rb = other.GetComponentInParent<Rigidbody>();

        if (rb == null)
            return;

        Vector3 lado = transform.right;

        if (direcao == Direcao.Esquerda)
            lado = -lado;

        float velocidadeLateral = Vector3.Dot(rb.velocity, lado);

        if (velocidadeLateral < velocidadeMaxima)
        {
            rb.AddForce(lado * forca, ForceMode.Acceleration);
        }
    }
}
