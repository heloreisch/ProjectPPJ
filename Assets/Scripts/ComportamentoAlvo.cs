
using UnityEngine;

public class ComportamentoAlvo : MonoBehaviour
{
    [Header("Pontuação")]
    public int pontuacao = 0;
    public float tempoExtra = 0.0f;

    [Header("Efeito de explosão")]
    public GameObject prefabExplosao;

    void OnCollisionEnter(Collision newCollision)
    {
        if (ShooterGameManager.gm != null)
        {
            if (ShooterGameManager.gm.gameIsOver)
                return;
        }

        if (newCollision.gameObject.CompareTag("Projetil"))
        {
            if (prefabExplosao != null)
            {
                Instantiate(
                    prefabExplosao,
                    transform.position,
                    transform.rotation
                );
            }

            if (ShooterGameManager.gm != null)
            {
                ShooterGameManager.gm.targetHit(pontuacao, tempoExtra);
            }

            Destroy(newCollision.gameObject);
            Destroy(gameObject);
        }
    }
}
