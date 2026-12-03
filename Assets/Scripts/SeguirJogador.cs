
using UnityEngine;

public class SeguirJogador : MonoBehaviour
{
    public Transform jogador;
    public Vector3 distancia = new Vector3(0, 2, 0);

    void LateUpdate()
    {
        transform.position = jogador.position + distancia;
    }
}
