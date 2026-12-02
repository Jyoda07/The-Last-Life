using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeBtn_Obstacle2 : Interactable
{
    [SerializeField] Light lightSource;
    [SerializeField] BarrierMove barrier;

    private void Update()
    {
        if (barrier.moveDown)
        {
            lightSource.color = Color.green;
        }
    }

    public override void Interact()
    {
        SceneManager.LoadScene("Phase3Puzzle");
    }
}
