using UnityEngine;
using UnityEngine.UIElements;

public class GameHudController : MonoBehaviour
{
    [SerializeField] private EnemyManager _Manager;
    private UIDocument _UIDocument;
    private VisualElement _visualelemnt;
    private Button _retryBossButton;


    private void Awake()
    {
        _UIDocument = GetComponent<UIDocument>();

        _visualelemnt = _UIDocument.rootVisualElement
            .Q("Container");

        _retryBossButton = _visualelemnt
            .Q("retryBossButton") as Button;
    }

    private void Start()
    {
        DisableButton();   
    }

    public void DisableButton()
    {
        _retryBossButton.style.display = DisplayStyle.None;
    }

    public void EnableButton()
    {
        _retryBossButton.style.display = DisplayStyle.Flex;
    }

    private void OnEnable()
    {
        _retryBossButton.RegisterCallback<ClickEvent>(RetryBossClick);
    }

    private void OnDisable()
    {
        _retryBossButton.UnregisterCallback<ClickEvent>(RetryBossClick);
    }

    private void RetryBossClick(ClickEvent evt)
    {
        _Manager.RetryBoss();
    }
}
