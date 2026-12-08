using UnityEngine;

public class PlyerGold : MonoBehaviour
{
    [SerializeField] public int _gold = 0;
    [SerializeField] public int _kills = 0;
    [SerializeField] int _bigKills = 0;
    [SerializeField] GameHudController  _gameHud;

    private void Start()
    {
        _gold = GameData._Instance.TotalGold;
        _gameHud.SetGold();
    }
    public void addGold(int reward)
    {
        _gold += reward;
        GameData._Instance.TotalGold += reward;
    }
    public void AddKill(int amount)
    {
        _kills += amount;
    }

    public void AddBigKill(int amount)
    {
        _bigKills += amount;
    }
}
