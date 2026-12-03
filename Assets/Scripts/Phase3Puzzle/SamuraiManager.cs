using UnityEngine;
using UnityEngine.SceneManagement;

public class SamuraiManager : MonoBehaviour
{
    public int solveCount = 0;

    public void SamuraiSolved()
    {
        solveCount++;

        if(solveCount==4)
        {
            SceneManager.LoadScene("LastFight");
        }
    }
}
