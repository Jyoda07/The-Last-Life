using UnityEditor.ShaderGraph.Internal;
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
        Destroy(gameObject);  
    }
}
