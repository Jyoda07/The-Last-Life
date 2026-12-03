using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");

        player.transform.position = transform.position;
        player.transform.rotation = transform.rotation;
    }
}
