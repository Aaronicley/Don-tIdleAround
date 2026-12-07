using UnityEngine;

public class Shop : MonoBehaviour
{
    [SerializeField] PlyerGold _PlayerGold;
    [SerializeField] EnemyManager _Manager;
    [SerializeField] Kight _knight;
    [SerializeField] Kight _archer;
    [SerializeField] Kight _wizard;

    [Header("Knight")]
    public int costKnight = 3;
    public int upgradeCostIncrease = 1;

    public int upgradeAmount = 1;
    public int upgradeMultiplier = 2;

    [Header("Archer")]
    public int UnlockArcher = 5;
    public bool archerUnlocked = false;
    public int UpgradeArcherCost = 5;
    public int upgradeCostIncreaseArcher = 5;
    public int UpgradeAmountArcher = 2;

    [Header("Wizard")]
    public int UnlockWizrad = 10;
    public bool wizardUnlocked = false;
    public int UpgradeWizardCost = 10;
    public int UpgradeCostIncreaseWizard = 10;
    public int UpgradeAmountWizard = 5;


    public void UpgradeKnight()
    {
        _PlayerGold._gold -= costKnight;
        _knight._damage += upgradeAmount;
        costKnight += upgradeCostIncrease;
    }

    public void UpgradeArcher()
    {
        _archer._damage += UpgradeAmountArcher;
        UpgradeArcherCost += upgradeCostIncreaseArcher;
    }
    public void UpgradeWizard()
    {
        _wizard._damage += UpgradeAmountWizard;
        UpgradeWizardCost += UpgradeCostIncreaseWizard;
    }
}
