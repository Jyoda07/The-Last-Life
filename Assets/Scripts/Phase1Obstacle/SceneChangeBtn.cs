using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeBtn : Interactable
{
    public override void Interact()
    {
        SceneManager.LoadScene("StartPhase");
    }
}
