using UnityEngine;

public class EnemyTargetSpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyTargetPrefab;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] BarrierMove movingObject;

    public int currentTarget = 0;

    private void Start()
    {
        spawnTarget();
    }

    public void spawnTarget()
    {
        if(currentTarget>=spawnPoints.Length)
        {
            return;
        }

        GameObject targetObject=Instantiate(enemyTargetPrefab, spawnPoints[currentTarget].position, spawnPoints[currentTarget].rotation);
        EnemyTarget target = targetObject.GetComponent<EnemyTarget>();
        target.SetSpawner(this);

        currentTarget++;
    }

    public void TargetDestroyed()
    {
        if (currentTarget >= spawnPoints.Length)
        {
            movingObject.moveDown = true;
            return;
        }

        spawnTarget();
    }
}
