using UnityEngine;

public class DoorLight : MonoBehaviour
{
    public Light lightSource;
    public PuzzleManager manager;
    public void Update()
    {
        if(manager.puzzleSolved)
        {
            lightSource.color= Color.green;
        }
    }
}
