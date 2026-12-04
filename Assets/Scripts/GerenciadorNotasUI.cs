using UnityEngine;
using UnityEngine.UI;

public class GerenciadorNotasUI : MonoBehaviour
{
    [Header("Imagens das 3 Notas no Canto Superior Direito")]
    public Image[] iconesNotas; // Arraste Nota1, Nota2 e Nota3 na ordem

    [Header("Cores")]
    public Color corBloqueada = new Color(0.5f, 0.5f, 0.5f, 0.4f); // Cinza translúcido
    public Color[] coresColetadas = new Color[3]
    {
        new Color(0.1f, 0.5f, 1f, 1f),   // Fase 1: Azul
        new Color(1f, 0.15f, 0.15f, 1f), // Fase 2: Vermelha
        new Color(0.65f, 0.2f, 1f, 1f)   // Fase 3: Roxa
    };

    void Start()
    {
        AtualizarInterface();
    }

    // Chame este método passando 0 (Fase 1), 1 (Fase 2) ou 2 (Fase 3)
    public void ColetarNotaDaFase(int indiceFase)
    {
        if (indiceFase < 0 || indiceFase >= iconesNotas.Length) return;

        // Salva que a nota dessa fase foi coletada (1 = coletada, 0 = não coletada)
        PlayerPrefs.SetInt("NotaFase_" + indiceFase, 1);
        PlayerPrefs.Save();

        AtualizarInterface();
    }

    public void AtualizarInterface()
    {
        for (int i = 0; i < iconesNotas.Length; i++)
        {
            bool coletada = PlayerPrefs.GetInt("NotaFase_" + i, 0) == 1;
            iconesNotas[i].color = coletada ? coresColetadas[i] : corBloqueada;
        }
    }

    // Útil para testar no Editor ou quando o jogador iniciar um "Novo Jogo"
    [ContextMenu("Resetar Notas")]
    public void ResetarProgresso()
    {
        for (int i = 0; i < iconesNotas.Length; i++)
        {
            PlayerPrefs.DeleteKey("NotaFase_" + i);
        }
        AtualizarInterface();
    }
}