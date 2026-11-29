using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;


public class PuzzleButton : Interactable
{
    public static int count = 0;
    public override void Interact()
    {
        if (count == 0)
        {
            SceneManager.LoadScene("Phase1Puzzle");
            count++;
        }
        else
        {
            //UI for telling that the puzzle is already solved
        }
    }
}
