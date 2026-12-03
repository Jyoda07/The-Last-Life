
using UnityEngine;

public class LaserGun : Usable
{
    [SerializeField] Transform firePoint;
    [SerializeField] GameObject laserPrefab;
    [SerializeField] float fireRate = 1f;
    [SerializeField] float range = 100f;

    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private AudioSource laserSound;

    private float nextFireTime;

    public override void Use()
    {
        Fire();
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Use();
        }
            
    }

    private void Fire()
    {
        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time + 1f / fireRate;
        muzzleFlash.Play();
        laserSound.PlayOneShot(laserSound.clip);

        Instantiate(laserPrefab, firePoint.position, firePoint.rotation);

        
    }
}
