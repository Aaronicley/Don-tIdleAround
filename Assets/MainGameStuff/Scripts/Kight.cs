using UnityEngine;
using UnityEngine.UI;
public class Kight : MonoBehaviour
{
    [SerializeField] public int _damage = 1;
    [SerializeField] float _attackInterval = 1.1f;

    public Goblin _currentTarget;
    private float _attackTimer = 0.1f;
    [SerializeField] public Slider progressBar;
    void Update()
    {
        if (_currentTarget == null) return;

        _attackTimer += Time.deltaTime;

        UpdateBar(_attackTimer,_attackInterval);
        
        if (_attackTimer >= _attackInterval)
        {
            Attack();
            _attackTimer = 0.1f;
        }
    }
    
    void Attack()
    {
        _currentTarget.TakeDamage(_damage);
    }
    private void UpdateBar(float currentValue,float MaxValue)
    {
        if (progressBar == null) return;
        progressBar.value = currentValue / MaxValue;
    }
}
