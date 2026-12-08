using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [Header("Enemies")]
    public List<GameObject> _enemyPrefabs = new List<GameObject>();
    public List<GameObject> _BossPrefabs = new List<GameObject>();
    public bool spawnRandomly = true;

    [Header("Boss Stats")]

    public int _WaveInterval = 10;
    public float _BossTimeTotal = 30f;
    public float _HealthMultiplier = 3;
    public bool MultiplyBossTime = true;

    [Header("References")]
    [SerializeField]public Transform _SpawnPoint;

    [SerializeField]public List<Kight> _Heros = new List<Kight>();

    [SerializeField]public PlyerGold _ToGoToGold;

    [SerializeField] public GameHudController _UIController;

    [SerializeField] public AudioSource _deathSound;

    [SerializeField] public AudioSource _bossescapesound;
        

    private Goblin _CurrentActiveEnemy; 

    private int wave = 1;
    private int area = 1;

    private int currentIndex = 0;

    private bool _isBossWave = false;
    public float _bossTimer = 999f;
    private int _BossesTimeMult = 1;
    private bool _farmingModeActive = false;

    private bool _bossTimerUp = false;
    void Start()
    {
        SpawnEnemy();
        
    }

    void Update()
    {
        if(_isBossWave && _CurrentActiveEnemy != null)
        {
            _bossTimer -= Time.deltaTime;
            if (_bossTimerUp == true)
            {
                _UIController.SetBossTime();
            }

            if (_bossTimer <= 0f)
            {
                OnBossTimeOut();
            }
        }
    }
    public void SpawnEnemy()
    {
        _isBossWave = (wave % _WaveInterval == 0) && _BossPrefabs.Count > 0;

        GameObject EnemyToSpawn;

        if (_isBossWave)
        {
            int bossIndex = Random.Range(0, _BossPrefabs.Count);
            EnemyToSpawn = _BossPrefabs[bossIndex];
            if (MultiplyBossTime)
            {
                _bossTimer = _BossTimeTotal * _BossesTimeMult;
            }
            else
            {
                _bossTimer = _BossTimeTotal;
            }
            Debug.Log("Boss Wave " + wave + "Time Left" + _bossTimer);
            _UIController.EnableLabel();
            _bossTimerUp = true;
        }
        else
        {
            if (_enemyPrefabs.Count == 0) return;

            if (spawnRandomly)
            {
                int randomIndex = Random.Range(0, _enemyPrefabs.Count);
                EnemyToSpawn = _enemyPrefabs[randomIndex];
            }
            else
            {
                EnemyToSpawn = _enemyPrefabs[currentIndex];
                currentIndex = (currentIndex + 1) % _enemyPrefabs.Count;
            }
            Debug.Log("wave " + wave);
        }

        GameObject newEnemyObj = Instantiate(EnemyToSpawn, _SpawnPoint.position, Quaternion.identity);
        _CurrentActiveEnemy = newEnemyObj.GetComponent<Goblin>();

        float waveMultipliar = wave * (_isBossWave ? _HealthMultiplier : 1f);
        _CurrentActiveEnemy._MaxHealth += 3 + (2 * wave);
        _CurrentActiveEnemy.spawner = this;
        _CurrentActiveEnemy._UIController = _UIController;

        _CurrentActiveEnemy._playergold = _ToGoToGold;
        _UIController.SetHealth(_CurrentActiveEnemy._MaxHealth);

        foreach (Kight Hero in _Heros)
        {
            if (Hero != null)
            {
                Hero._currentTarget = _CurrentActiveEnemy;
            }
        }
    }

    public void OnEnemyIsDead()
    {
        if (!_farmingModeActive)
        {
            wave++;
        }
        SpawnEnemy();
        _UIController.SetGold();
        _UIController.Setkills();
        if (_bossTimerUp == true)
        {
            _UIController.DisableLabel();
            _bossTimerUp = false;
        }
        _deathSound.Play();
    }
    private void OnBossTimeOut()
    {
        Debug.Log("Boss Escaped. starting wave" + (wave - 1));

        Destroy(_CurrentActiveEnemy.gameObject);

        wave = Mathf.Max(1, wave - 1);
        _farmingModeActive = true;
        

        SpawnEnemy();
        _UIController.EnableButton();
        _UIController.DisableLabel();

        _bossescapesound.Play();
    }

    public void RetryBoss()
    {
        if (!_farmingModeActive) return;

        _farmingModeActive = false;
        

        if(_CurrentActiveEnemy != null)
        {
            Destroy(_CurrentActiveEnemy.gameObject);
        }
        wave++;
        SpawnEnemy();
        _UIController.DisableButton();
                
    }

    public void NewHero(Kight NewHero)
    {
        if (!_Heros.Contains(NewHero))
        {
            _Heros.Add(NewHero);
            NewHero._currentTarget = _CurrentActiveEnemy;
        }
    }
}
