using UnityEngine;

public class Kight : MonoBehaviour
{
    [SerializeField] public int _damage = 1;
    [SerializeField] float _attackInterval = 1.0f;

    public Goblin _currentTarget;
    private float _attackTimer;

    void Update()
    {
        if (_currentTarget == null) return;

        _attackTimer += Time.deltaTime;
        
        if (_attackTimer >= _attackInterval)
        {
            Attack();
            _attackTimer = 0f;
        }
    }

    void Attack()
    {
        _currentTarget.TakeDamage(_damage);
    }
}
