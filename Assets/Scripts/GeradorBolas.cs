
using UnityEngine;

public class GeradorDeBolas : MonoBehaviour
{
    [Header("Bolas")]
    public GameObject bolaPrefab;
    public Transform pontoInicial;
    public Transform pontoFinal;

    [Header("Configuração")]
    public float intervalo = 2f;
    public float forca = 12f;
    public float velocidadeMaxima = 8f;

    void Start()
    {
        InvokeRepeating(nameof(CriarBola), 1f, intervalo);
    }

    void CriarBola()
    {
        GameObject bola = Instantiate(
            bolaPrefab,
            pontoInicial.position,
            Quaternion.identity
        );

        BolaRolante movimento = bola.GetComponent<BolaRolante>();

        if (movimento != null)
        {
            movimento.destino = pontoFinal;
            movimento.plataforma = transform;
            movimento.forca = forca;
            movimento.velocidadeMaxima = velocidadeMaxima;
        }
    }
}
