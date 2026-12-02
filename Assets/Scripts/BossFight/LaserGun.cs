
using UnityEngine;

public class LaserGun : Usable
{
    [SerializeField] Transform firePoint;
    [SerializeField] GameObject laserPrefab;
    [SerializeField] float fireRate = 5f;
    [SerializeField] float range = 100f;

    private PlayerMovement player;
    [SerializeField] private float recoilForce = 3f;

    [SerializeField] private ParticleSystem muzzleFlash;

    private float nextFireTime;

    private void Awake()
    {
        player = GetComponentInParent<PlayerMovement>();
    }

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

        player.ApplyRecoil(-firePoint.forward, recoilForce);
        muzzleFlash.Stop();
        muzzleFlash.Play();

        Instantiate(laserPrefab, firePoint.position, firePoint.rotation);

        
    }
}
