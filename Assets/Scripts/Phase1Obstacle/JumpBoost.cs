using UnityEngine;

public class JumpBoost : MonoBehaviour
{
    public PlayerMovement move;

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        move=player.GetComponent<PlayerMovement>();

        move.jumpForce = 8;
                
    }
}
