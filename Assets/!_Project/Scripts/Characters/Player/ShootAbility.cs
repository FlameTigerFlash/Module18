using System.Collections;
using UnityEngine;

public class ShootAbility : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;

    [SerializeField] private Transform _shootingPoint;

    [SerializeField] private float _shootingImpulse = 10f;
    [SerializeField] private float _fireRate = 1f;

    private bool _canShoot = true;
    private bool _isShooting = false;

    private void Update()
    {
        if (_isShooting)
        {
            TryShoot();
        }
    }

    public void SetShooting(bool shooting)
    {
        _isShooting = shooting;
    }

    public void TryShoot()
    {
        if (_canShoot)
        {
            Shoot();
            _canShoot = false;
            StartCoroutine(Reload(1.0f / _fireRate));
        }
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(_bulletPrefab, _shootingPoint.position, _shootingPoint.rotation);
        Rigidbody bulletRB = bullet.GetComponent<Rigidbody>();

        bulletRB.AddForce(_shootingPoint.forward * _shootingImpulse, ForceMode.Impulse);
    }

    private IEnumerator Reload(float delay)
    {
        yield return new WaitForSeconds(delay);
        _canShoot = true;
    }
}
