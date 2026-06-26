using UnityEngine;
using UnityEngine.Events;

public class CharacterHealth : MonoBehaviour
{
    [SerializeField] private int _hp = 5;

    public UnityEvent DeathEvent;

    public int HP
    {
        get
        {
            return _hp;
        }
        set
        {
            if (value <= 0)
            {
                _hp = value;
                DeathEvent.Invoke();
            }
            _hp = value;
        }
    }

    public void ReceiveDamage(int damage)
    {
        HP -= Mathf.Abs(damage);
    }
}
