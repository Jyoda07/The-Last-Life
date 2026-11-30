using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : Interactable
{
    public PuzzleManager manager;
    public override void Interact()
    {
        if(manager.puzzleSolved)
        {
            SceneManager.LoadScene("Phase1Obstacle");
        }
    }
}
