using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    public Transform spawnPositon;

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");

        player.transform.position=spawnPositon.position;
        player.transform.rotation=spawnPositon.rotation;
    }
}
