
using UnityEngine;

public class ZonaMorta : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.root.CompareTag("Player"))
        {
            if (GameManager.gm != null)
            {
                GameManager.gm.GameOver();
            }
            else
            {
                Debug.LogError("GameManager não encontrado na cena!");
            }
        }
    }
}