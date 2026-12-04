using UnityEngine;

public class ZonaMorta : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("COLISÃO DETECTADA COM: " + collision.gameObject.name);

        Debug.Log("TAG DO OBJETO: " + collision.gameObject.tag);

        if (collision.gameObject.CompareTag("Player") ||
            collision.transform.root.CompareTag("Player"))
        {
            Debug.Log("PLAYER ENTROU NA ZONA MORTA!");

            if (GameManager.gm != null)
            {
                GameManager.gm.GameOver();
            }
            else
            {
                Debug.LogError("GameManager não encontrado!");
            }
        }
    }
}