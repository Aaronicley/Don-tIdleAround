using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData _Instance;

    public int TotalGold = 0;
    public int knightDamage = 1;
    public int knightCost = 3;

    private void Awake()
    {
        if(_Instance != null && _Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
