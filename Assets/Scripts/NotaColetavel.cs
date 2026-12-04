using UnityEngine;

public class NotaColetavel : MonoBehaviour
{
    [Tooltip("0 = Fase 1 (Azul), 1 = Fase 2 (Vermelha), 2 = Fase 3 (Roxa)")]
    public int indiceDaFase = 0;

    void Start()
    {
        // Se o jogador já coletou essa nota antes, ela não aparece de novo na fase
        if (PlayerPrefs.GetInt("NotaFase_" + indiceDaFase, 0) == 1)
        {
            gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Verifique se a sua bola tem a Tag "Player"
        if (other.CompareTag("Player"))
        {
            GerenciadorNotasUI ui = FindFirstObjectByType<GerenciadorNotasUI>();
            if (ui != null)
            {
                ui.ColetarNotaDaFase(indiceDaFase);
            }

            // Aqui você pode tocar um som de coleta antes de destruir
            Destroy(gameObject);
        }
    }
}