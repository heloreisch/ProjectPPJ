
using UnityEngine;

public class PlayAgain : MonoBehaviour
{
    void OnCollisionEnter(Collision newCollision)
    {
        if (newCollision.gameObject.CompareTag("Projetil"))
        {
            if (ShooterGameManager.gm != null)
            {
                ShooterGameManager.gm.RestartGame();
            }
        }
    }
}
