using UnityEngine;
using UnityEngine.SceneManagement;

public class Phase1PuzzleBtn : Interactable
{
    public static int count = 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCount()
    {
        count = 0;
    }

    public override void Interact()
    {
        if (count == 0)
        {
            count = 1;
            SceneManager.LoadScene("Phase1Puzzle");
        }
        else if (count == 1)
        {
            SceneManager.LoadScene("Phase2Obstacle");
        }
    }
}