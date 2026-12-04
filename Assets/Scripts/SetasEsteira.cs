
using UnityEngine;

public class SetasEsteira : MonoBehaviour
{
    public float velocidade = 1f;

    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        Vector2 offset = rend.material.mainTextureOffset;

        offset.x += velocidade * Time.deltaTime;

        rend.material.mainTextureOffset = offset;
    }
}
