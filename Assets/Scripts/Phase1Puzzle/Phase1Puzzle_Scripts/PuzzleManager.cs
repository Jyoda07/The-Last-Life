using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleManager : MonoBehaviour
{
    public ItemData[] correctOrder;
    public static bool puzzleSolved = false;

    private int currentIndex = 0;

    public bool IsCorrect(ItemData item)
    {
        return item == correctOrder[currentIndex];
    }

    public void Advance()
    {
        currentIndex++;

        if (currentIndex >= correctOrder.Length)
        {
            puzzleSolved = true;

            SceneManager.LoadScene("Phase1");
        }
    }
}
