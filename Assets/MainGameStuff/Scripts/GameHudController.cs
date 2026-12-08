using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class GameHudController : MonoBehaviour
{
    [SerializeField] private EnemyManager _Manager;
    [SerializeField] private Shop _Shop;
    [SerializeField] private Kight _kight;
    [SerializeField] private PlyerGold _Wallet;
    [SerializeField] private string _MainMenu;
    [SerializeField] public AudioSource _track;
    private UIDocument _UIDocument;
    private VisualElement _visualelemnt;
    private Button _retryBossButton;
    private Button _upgrade;
    private Label _Cost;
    private Label _Health;
    private Label _Dmage;
    private Label _Gold;
    private Label _BossTimeLeft;
    private Label _killCounter;
    private Button _MenuButton;
    

    private void Awake()
    {
        _UIDocument = GetComponent<UIDocument>();

        _visualelemnt = _UIDocument.rootVisualElement
            .Q("Container");

        _retryBossButton = _visualelemnt
            .Q("retryBossButton") as Button;

        _upgrade = _visualelemnt
            .Q("UpGrade") as Button;

        _Cost = _visualelemnt.
            Q("Cost") as Label;

        _Health = _visualelemnt
            .Q("EnemyHealth") as Label;

        _Dmage = _visualelemnt
            .Q("Damage") as Label;

        _Gold = _visualelemnt
            .Q("Gold") as Label;

        _BossTimeLeft = _visualelemnt
            .Q("BossTimeLeft") as Label;
        
        _killCounter = _visualelemnt
            .Q("Kiils") as Label;

        _MenuButton = _visualelemnt
            .Q("ToMainMenu") as Button;

        _track.GetComponent<AudioSource>();
    }

    private void Start()
    {
        DisableButton();
        DisableLabel();
        SetCost();
        SetDmage();
        SetGold();

    }

    private void Update()
    {
        if (_track == null) return;
        else
        {
            if (_track.volume <= 0.35)
            {
                StartMusic();
            }
        }
    }

    public void DisableButton()
    {
        _retryBossButton.style.display = DisplayStyle.None;
    }
    public void DisableLabel()
    {
        _BossTimeLeft.style.display = DisplayStyle.None;
    }

    public void EnableButton()
    {
        _retryBossButton.style.display = DisplayStyle.Flex;
    }

    public void EnableLabel()
    {
        _BossTimeLeft.style.display = DisplayStyle.Flex;
    }

    private void OnEnable()
    {
        _retryBossButton.RegisterCallback<ClickEvent>(RetryBossClick);

        _upgrade.RegisterCallback<ClickEvent>(Upgrade);

        _MenuButton.RegisterCallback<ClickEvent>(toMenu);
    }

    private void OnDisable()
    {
        _retryBossButton.UnregisterCallback<ClickEvent>(RetryBossClick);

        _upgrade.UnregisterCallback<ClickEvent>(Upgrade);

        _MenuButton.UnregisterCallback<ClickEvent>(toMenu);
    }

    private void RetryBossClick(ClickEvent evt)
    {
        _Manager.RetryBoss();
    }

    private void Upgrade(ClickEvent evt)
    {
        if (_Wallet._gold >= _Shop.costKnight)
        {
            _Shop.UpgradeKnight();
            SetCost();
            SetGold();
            SetDmage();
        }
        else
        {
            Debug.Log("not enough Gold!");
        }
    }
    public void SetCost()
    {
        _Cost.text = _Shop.costKnight.ToString();
    }
    public void SetDmage()
    {
        _Dmage.text = _kight._damage.ToString();
    }
    public void SetGold()
    {
        _Gold.text = _Wallet._gold.ToString();
    }
    public void SetHealth(float Health)
    {
        _Health.text = Health.ToString();
    }

    public void SetBossTime()
    {
        _BossTimeLeft.text = _Manager._bossTimer.ToString();
    }
    public void Setkills()
    {
        _killCounter.text = _Wallet._kills.ToString();
    }
    public void toMenu(ClickEvent evt)
    {
        SceneManager.LoadScene(_MainMenu);
    }

    public void StartMusic()
    {
        _track.volume += 0.001f;
    }
}
