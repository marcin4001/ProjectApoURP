using UnityEngine;
using UnityEngine.UI;

public class StoveMenu : MonoBehaviour
{
    public static StoveMenu instance;
    [SerializeField] private RectTransform menuRect;
    [SerializeField] private GameObject background;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button meatBtn;
    [SerializeField] private Button fishBtn;
    private bool active = false;
    private PlayerController playerController;
    private Stove stoveObj;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        meatBtn.onClick.AddListener(OnClickMeat);
        fishBtn.onClick.AddListener(OnClickFish);
        background.SetActive(false);
        panel.SetActive(false);
        playerController = FindFirstObjectByType<PlayerController>();
    }

    public void Show(Stove stove)
    {
        stoveObj = stove;
        if (active)
            return;
        background.SetActive(true);
        panel.SetActive(true);
        menuRect.position = CursorController.instance.GetMousePos();
        active = true;
        playerController.SetInMenu(true);
        CameraMovement.instance.SetBlock(true);
    }

    public void Hide()
    {
        panel.SetActive(false);
        background.SetActive(false);
        active = false;
        playerController.SetInMenu(false);
        CameraMovement.instance.SetBlock(false);
        stoveObj = null;
    }

    public bool IsActive()
    {
        return active;
    }

    public void OnClickMeat()
    {
        stoveObj.SetMeatOption();
        playerController.UseStove(stoveObj);
        Hide();
    }

    public void OnClickFish()
    {
        stoveObj.SetFishOption();
        playerController.UseStove(stoveObj);
        Hide();
    }
}
