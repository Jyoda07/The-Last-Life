using UnityEngine;
using UnityEngine.SceneManagement;


public class PuzzleButton : Interactable
{
    public override void Interact()
    {
        SceneManager.LoadScene("Phase1Puzzle");
    }
}
