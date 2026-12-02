
using UnityEngine;

public class PlatformExplosion : MonoBehaviour
{
    public GameObject efeitoExplosao;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (efeitoExplosao != null)
            {
                ContactPoint contato = collision.contacts[0];

                Instantiate(
                    efeitoExplosao,
                    contato.point,
                    Quaternion.identity
                );
            }
        }
    }
}
