using UnityEngine;

public class PlayerMagenta : MonoBehaviour
{
    [Header("Cores")]
    public Color corAlbedo = new Color(0.69f, 0f, 0.69f);   // magenta escuro
    [ColorUsage(true, true)] // habilita HDR
    public Color corEmissao = new Color(1f, 0f, 1f) * 3f;   // magenta brilhante

    void Start()
    {
        Renderer rend = GetComponent<Renderer>();

        // .material cria uma cópia só desse objeto
        Material mat = rend.material;

        mat.SetColor("_Color", corAlbedo);

        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", corEmissao);
    }
}