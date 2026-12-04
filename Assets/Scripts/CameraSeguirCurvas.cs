using UnityEngine;

public class CameraSeguirCurvas : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform player;
    [Tooltip("Pontos no centro da pista, em ordem: do início até o fim.")]
    [SerializeField] private Transform[] pontosDoCaminho;

    [Header("Suavização")]
    [Tooltip("Quanto maior, mais lenta e suave é a rotação.")]
    [SerializeField] private float tempoSuavizacao = 0.6f;
    [Tooltip("Distância ao próximo ponto em que a câmera já começa a girar para o trecho seguinte.")]
    [SerializeField] private float distanciaDeTroca = 2f;
    [Tooltip("0 = câmera nunca gira, 1 = acompanha a pista por completo.")]
    [SerializeField, Range(0f, 1f)] private float intensidade = 1f;

    private Vector3 deslocamento;
    private Quaternion rotacaoInicial;
    private float yawBase;
    private float giroAtual;
    private float velocidadeGiro;
    private int indice;
    private bool pronto;

    private void Start()
    {
        if (player == null)
        {
            Debug.LogWarning("CameraSeguirCurvas: campo Player não preenchido.");
            return;
        }

        deslocamento = transform.position - player.position;
        rotacaoInicial = transform.rotation;

        if (pontosDoCaminho == null || pontosDoCaminho.Length < 2)
        {
            Debug.LogWarning("CameraSeguirCurvas: coloque pelo menos 2 pontos no caminho. A câmera vai apenas seguir a bolinha.");
            return;
        }

        yawBase = YawDoTrecho(0);
        indice = 0;
        pronto = true;
    }

    private void LateUpdate()
    {
        if (player == null) return;

        // Sem pontos configurados: comporta-se como o CameraFollow original.
        if (!pronto)
        {
            transform.position = player.position + deslocamento;
            transform.rotation = rotacaoInicial;
            return;
        }

        AtualizarTrechoAtual();

        float yawAlvo = YawDoTrecho(indice);
        float giroAlvo = Mathf.DeltaAngle(yawBase, yawAlvo) * intensidade;

        giroAtual = Mathf.SmoothDampAngle(giroAtual, giroAlvo, ref velocidadeGiro, tempoSuavizacao);

        Quaternion giro = Quaternion.Euler(0f, giroAtual, 0f);
        transform.position = player.position + giro * deslocamento;
        transform.rotation = giro * rotacaoInicial;
    }

    private void AtualizarTrechoAtual()
    {
        while (indice < pontosDoCaminho.Length - 2)
        {
            Vector3 fim = pontosDoCaminho[indice + 1].position;
            Vector3 direcao = fim - pontosDoCaminho[indice].position;
            direcao.y = 0f;

            Vector3 paraJogador = player.position - fim;
            paraJogador.y = 0f;

            bool jaPassou = Vector3.Dot(paraJogador, direcao) > 0f;
            bool estaPerto = paraJogador.magnitude < distanciaDeTroca;

            if (jaPassou || estaPerto) indice++;
            else break;
        }
    }

    private float YawDoTrecho(int i)
    {
        Vector3 d = pontosDoCaminho[i + 1].position - pontosDoCaminho[i].position;
        d.y = 0f;
        return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
    }

    private void OnDrawGizmos()
    {
        if (pontosDoCaminho == null) return;

        Gizmos.color = Color.magenta;
        for (int i = 0; i < pontosDoCaminho.Length; i++)
        {
            if (pontosDoCaminho[i] == null) continue;
            Gizmos.DrawSphere(pontosDoCaminho[i].position, 0.3f);

            if (i < pontosDoCaminho.Length - 1 && pontosDoCaminho[i + 1] != null)
                Gizmos.DrawLine(pontosDoCaminho[i].position, pontosDoCaminho[i + 1].position);
        }
    }
}