using UnityEngine;
using UnityEngine.SceneManagement;

public class Phase1PuzzleBtn : Interactable
{
    public override void Interact()
    {
        SceneManager.LoadScene("Phase1Puzzle");
    }
}
