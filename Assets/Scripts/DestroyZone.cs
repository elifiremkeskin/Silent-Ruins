using UnityEngine;

public class DestroyZone : MonoBehaviour
{
    public Transform checkPoint0;
    private void OnTriggerEnter(Collider other)
    {
        CharController player = other.GetComponentInParent<CharController>();

        if (player != null)
        {
            if(player.checkPoint == null)
            {
                player.checkPoint = checkPoint0;
            }
            if (player.playerPrefab != null && player.checkPoint != null)
            {
                Instantiate(
                    player.playerPrefab,
                    player.checkPoint.position,
                    player.checkPoint.rotation
                );
            }

            Destroy(player.gameObject);
            return;
        }

        Destroy(other.gameObject);
    }
}