using UnityEngine;
using UnityEngine.Events;

public class ContactDamage : MonoBehaviour
{
    public UnityEvent ExplodedEvent;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PylonController>(out var pylon))
        {
            pylon.Die();
            ExplodedEvent.Invoke();
        }
    }
}
