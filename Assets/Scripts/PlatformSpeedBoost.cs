
using UnityEngine;

public class PlatformSpeedBoost : MonoBehaviour
{
    [Header("Configuração do Turbo")]
    public float multiplicador = 3.5f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Movimento movimento = collision.gameObject.GetComponent<Movimento>();

            if (movimento != null)
            {
                movimento.magnitude *= multiplicador;

                Debug.Log("TURBO ATIVADO! Velocidade: " + movimento.magnitude);
            }
            else
            {
                Debug.LogWarning("Movimento não encontrado na bolinha!");
            }
        }
    }
}
