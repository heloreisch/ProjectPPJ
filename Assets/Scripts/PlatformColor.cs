
using UnityEngine;
using UnityEngine.Rendering;

public class PlatformColor : MonoBehaviour
{
    public Material touchMaterial;

    [Range(0f, 1f)]
    public float transparencia = 0.5f;

    private Renderer platformRenderer;

    public bool foiTocada = false;

    void Start()
    {
        platformRenderer = GetComponent<Renderer>();

        if (platformRenderer == null)
            platformRenderer = GetComponentInChildren<Renderer>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (touchMaterial == null || foiTocada)
                return;

            // Cria uma cópia do material
            Material novoMaterial = new Material(touchMaterial);

            // Configura transparência no URP
            novoMaterial.SetFloat("_Surface", 1);
            novoMaterial.SetFloat("_Blend", 0);

            novoMaterial.SetOverrideTag("RenderType", "Transparent");

            novoMaterial.SetInt(
                "_SrcBlend",
                (int)BlendMode.SrcAlpha
            );

            novoMaterial.SetInt(
                "_DstBlend",
                (int)BlendMode.OneMinusSrcAlpha
            );

            novoMaterial.SetInt("_ZWrite", 0);

            novoMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            novoMaterial.DisableKeyword("_SURFACE_TYPE_OPAQUE");

            novoMaterial.renderQueue = 3000;

            // Mantém a cor original do material
            Color cor = novoMaterial.HasProperty("_BaseColor")
                ? novoMaterial.GetColor("_BaseColor")
                : novoMaterial.color;

            cor.a = transparencia;

            if (novoMaterial.HasProperty("_BaseColor"))
                novoMaterial.SetColor("_BaseColor", cor);
            else
                novoMaterial.color = cor;

            // Troca a cor da plataforma
            platformRenderer.material = novoMaterial;

            // Informa ao outro script que houve contato
            foiTocada = true;
        }
    }
}
