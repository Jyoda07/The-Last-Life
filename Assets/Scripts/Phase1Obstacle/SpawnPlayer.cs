using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    public Transform spawnPositon;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            PlayerMovement player = playerObject.GetComponent<PlayerMovement>();

            player.respawnPosition = transform.position;
            player.respawnRotation = transform.rotation;
        }
    }


}
