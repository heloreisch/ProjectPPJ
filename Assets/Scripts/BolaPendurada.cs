
using UnityEngine;

public class BolaPendurada : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 2f;
    public float angulo = 45f;

    [Header("Direção inicial")]
    public bool comecarPeloOutroLado = false;

    public Vector3 eixo = Vector3.forward;

    private Quaternion rotacaoInicial;

    void Start()
    {
        rotacaoInicial = transform.localRotation;
    }

    void Update()
    {
        float fase = comecarPeloOutroLado ? 180f : 0f;

        float movimento = Mathf.Sin(
            Time.time * velocidade + fase * Mathf.Deg2Rad
        ) * angulo;

        transform.localRotation = rotacaoInicial *
            Quaternion.AngleAxis(movimento, eixo);
    }
}
