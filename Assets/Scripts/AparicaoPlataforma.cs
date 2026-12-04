
using UnityEngine;

public class AparicaoPlataformas : MonoBehaviour
{
    public Transform jogador;

    [Header("Distâncias")]
    public float distanciaInicio = 60f;
    public float distanciaFinal = 20f;

    private Renderer[] renderizadores;
    private MaterialPropertyBlock propriedades;

    private PlatformColor platformColor;

    void Start()
    {
        // Pega todos os objetos visuais, inclusive os filhos
        renderizadores = GetComponentsInChildren<Renderer>(true);

        propriedades = new MaterialPropertyBlock();

        platformColor = GetComponent<PlatformColor>();
    }

    void Update()
    {
        if (jogador == null) return;

        if (renderizadores.Length == 0) return;

        // Descobre o centro de todos os objetos filhos
        Bounds limites = renderizadores[0].bounds;

        foreach (Renderer rend in renderizadores)
        {
            limites.Encapsulate(rend.bounds);
        }

        float distancia = limites.center.z - jogador.position.z;

        float alpha = Mathf.InverseLerp(
            distanciaInicio,
            distanciaFinal,
            distancia
        );

        alpha = Mathf.SmoothStep(0f, 1f, alpha);

        if (platformColor != null && platformColor.foiTocada)
        {
            alpha *= platformColor.transparencia;
        }

        foreach (Renderer rend in renderizadores)
        {
            rend.enabled = alpha > 0.001f;

            for (int i = 0; i < rend.sharedMaterials.Length; i++)
            {
                Material mat = rend.sharedMaterials[i];

                if (mat == null) continue;

                rend.GetPropertyBlock(propriedades, i);

                Color cor = Color.white;

                if (mat.HasProperty("_BaseColor"))
                    cor = mat.GetColor("_BaseColor");
                else if (mat.HasProperty("_Color"))
                    cor = mat.GetColor("_Color");

                cor.a = alpha;

                propriedades.SetColor("_BaseColor", cor);
                propriedades.SetColor("_Color", cor);

                rend.SetPropertyBlock(propriedades, i);
            }
        }
    }
}
