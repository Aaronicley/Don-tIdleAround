using UnityEngine;

public class Goblin : MonoBehaviour
{
    [SerializeField] public int _MaxHealth = 10 ; 
    [SerializeField] int _Gold = 1;
    [SerializeField] public PlyerGold _playergold;
    [SerializeField] public GameHudController _UIController;

    [HideInInspector] public EnemyManager spawner;

    private float _CurrentHealth;

    void Start()
    {
        _CurrentHealth = _MaxHealth;
    }

    public void TakeDamage(float damageAmount)
    {
        _CurrentHealth -= damageAmount;
        Debug.Log(gameObject.name + "took " + damageAmount + " Damage! Remaining Hp: " + _CurrentHealth);

        if (_CurrentHealth <= 0)
        {
            Die();
        }
        _UIController.SetHealth(_CurrentHealth);
    }
    void Die()
    {
        if (_playergold != null)
        {
            _playergold.addGold(_Gold);
            _playergold.AddKill(1);
        }

        Debug.Log(gameObject.name + "died");

        if(spawner != null)
        {
            spawner.OnEnemyIsDead();
        }
        Destroy(gameObject);
    }
}
