using UnityEngine;

public class LaserProjectile : MonoBehaviour
{
    public float speed = 40f;
    public float lifetime = 3f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }
    
    private void Update()
    {
        transform.position+=transform.forward* speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null)
            return;

        EnemyTarget target=other.GetComponentInParent<EnemyTarget>();

        if(target!=null)
        {
            target.TakeDamage(10f);
            Destroy(gameObject);
            return;
        }

        Destroy(gameObject);
    }
}
