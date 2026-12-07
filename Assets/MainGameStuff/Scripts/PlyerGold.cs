using UnityEngine;

public class PlyerGold : MonoBehaviour
{
    [SerializeField]  public int _gold = 0;
    [SerializeField] int _kills = 0;
    [SerializeField] int _bigKills = 0;

    public void addGold(int reward)
    {
        _gold += reward;
        Debug.Log("new gold :" + _gold);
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
