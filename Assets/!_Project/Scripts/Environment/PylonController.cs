using UnityEngine;
using UnityEngine.Events;

public class PylonController : MonoBehaviour
{
    public UnityEvent OnPylonDestroyedEvent;

    private void Start()
    {
        OnPylonDestroyedEvent.AddListener(() => MapLocator.Instance.RemovePylon(gameObject));
    }

    public void Die()
    {
        OnPylonDestroyedEvent.Invoke();
        Destroy(gameObject);
    }
}
