using UnityEngine;

public class BulletImpactDamage : MonoBehaviour
{
    [SerializeField] private int _damage = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<CharacterHealth>(out var health))
        {
            health.ReceiveDamage(_damage);
        }

        Destroy(gameObject);
    }
}
