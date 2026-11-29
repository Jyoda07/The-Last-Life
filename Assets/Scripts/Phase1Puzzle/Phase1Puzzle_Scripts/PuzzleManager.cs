using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public ItemData[] correctOrder;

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
            Debug.Log("Puzzle Solved!");
        }
    }
}
