using System.Collections.Generic;
using System.IO;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DemoMenuUI : MonoBehaviour
{
    [SerializeField] private string sceneStartName = "MainScene";
    [SerializeField] private Button playButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button guideButton;
    [SerializeField] private Button steamButton;
    [SerializeField] private Button loadOldSave;
    [SerializeField] private Button discordBtn;
    [SerializeField] private Button XBtn;
    [SerializeField] private Button englishBtn;
    [SerializeField] private Button polishBtn;
    [SerializeField] private Button russianBtn;
    [SerializeField] private Button italianBtn;
    [SerializeField] private Image englishImg;
    [SerializeField] private Image polishImg;
    [SerializeField] private Image russianImg;
    [SerializeField] private Image italianImg;
    [SerializeField] private Sprite englishActiveSprite;
    [SerializeField] private Sprite polishActiveSprite;
    [SerializeField] private Sprite russianActiveSprite;
    [SerializeField] private Sprite italianActiveSprite;
    [SerializeField] private Sprite englishDeactiveSprite;
    [SerializeField] private Sprite polishDeactiveSprite;
    [SerializeField] private Sprite russianDeactiveSprite;
    [SerializeField] private Sprite italianDeactiveSprite;
    [SerializeField] private int indexTheme = 0;
    [SerializeField] private bool inDemo = false;
    [SerializeField] private string guideURL = "https://drive.google.com/file/d/1cEXWEQmxcKytIYpjPMdWPtfHDkKfMPUp/view?usp=sharing";
    [SerializeField] private string steamURL = "https://store.steampowered.com/app/4546490/Arkansas_2125/";
    [SerializeField] private string discordURL = "https://discord.gg/XESvTrz76q";
    [SerializeField] private string XURL = "https://x.com/Arkansas2125Fan";
    [SerializeField] private string messageQuit;
    [SerializeField] private BookProfile book;
    [SerializeField] private TextMeshProUGUI newGameText;
    [SerializeField] private TextMeshProUGUI loadText;
    [SerializeField] private TextMeshProUGUI settingsText;
    [SerializeField] private TextMeshProUGUI creditsText;
    [SerializeField] private TextMeshProUGUI quitText;
    [SerializeField] private TextMeshProUGUI joinText;
    [SerializeField] private List<SlotItem> startInv = new List<SlotItem>();
    private MainInputSystem inputActions;
    private StatsPanelMenu statsPanelMenu;
    private LocalizationCollector loc;

    private void Awake()
    {
        inputActions = new MainInputSystem();
        inputActions.Player.Pause.performed += OnEscClick;
        inputActions.Enable();
        
    }

    private void OnEnable()
    {
        inputActions.Player.Pause.performed += OnEscClick;
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Pause.performed -= OnEscClick;
        inputActions.Disable();
    }

    void Start()
    {
        loc = new LocalizationCollector();
        statsPanelMenu = FindFirstObjectByType<StatsPanelMenu>();
        MusicManager.instance.SetMaxVolume(GameParam.instance.maxVolumeTheme);
        MusicManager.instance.SetTheme(indexTheme);
        playButton.onClick.AddListener(OnClickPlay);
        loadButton.onClick.AddListener(OnClickLoad);
        creditsButton.onClick.AddListener(OnClickCredits);
        settingsButton.onClick.AddListener(OnClickSettings);
        quitButton.onClick.AddListener(OnClickQuit);
        guideButton.onClick.AddListener(OnClickGuide);
        loadOldSave.onClick.AddListener(OnClickLoadOld);
        discordBtn.onClick.AddListener(OnClickDiscord);
        XBtn.onClick.AddListener(OnClickX);
        englishBtn.onClick.AddListener(OnClickEnglish);
        polishBtn.onClick.AddListener(OnClickPolish);
        russianBtn.onClick.AddListener(OnClickRussian);
        italianBtn.onClick.AddListener(OnClickItalian);
        GameParam.instance.mainMusicVolume = PlayerPrefs.GetFloat("mainMusicVolume", 1f);
        GameParam.instance.sfxVolume = PlayerPrefs.GetFloat("sfxVolume", 1f);
        steamButton.onClick.AddListener(OnClickSteam);
        if (SteamManager.Initialized)
        {
            string name = SteamFriends.GetPersonaName();
            Debug.Log(name);
        }
        HideLoadOldSave();
        int language = PlayerPrefs.GetInt("Language", 0);
        if(language == 0)
            OnClickEnglish();
        else if(language == 1)
            OnClickPolish();
        else if(language == 2)
            OnClickRussian();
        else if(language == 3)
            OnClickItalian();
    }

    public void SetLocText()
    {
        string newGameT = "NEW GAME";
        string loadT = "LOAD";
        string settingsT = "SETTINGS";
        string creditsT = "CREDITS";
        string quitT = "QUIT";
        string joinT = "Join";
        newGameText.text = loc.LoadTranslate(newGameT);
        loadText.text = loc.LoadTranslate(loadT);
        settingsText.text = loc.LoadTranslate(settingsT);
        creditsText.text = loc.LoadTranslate(creditsT);
        quitText.text = loc.LoadTranslate(quitT);
        joinText.text = loc.LoadTranslate(joinT);
    }

    private void OnClickPlay()
    {
        statsPanelMenu.Open();
    }

    public void LoadNewGame()
    {
        GameParam.instance.SetStartParam();
        GameParam.instance.inDemo = inDemo;
        if (Inventory.instance != null)
        {
            Inventory.instance.Clear();
            foreach(SlotItem item in startInv)
            {
                Inventory.instance.AddItem(item);
            }
        }
        //PickUpObjList.instance.CopyList();
        PickUpObjList.instance.Clear();
        KilledEnemiesList.instance.ClearList();
        NPCObjList.instance.ClearList();
        ListCabinet.instance.CopyList();
        ListOffers.instance.CopyList();
        QuestController.instance.ClearList();
        SceneManager.LoadScene(sceneStartName);
    }

    private void OnClickLoad()
    {
        if(inDemo)
            return;
        LoadPanelUI.instance.Show();
    }

    private void OnClickLoadOld()
    {
        SaveManager.instance.LoadOld();
    }

    private void OnClickCredits()
    {
        BookReader.instance.Show(book);
    }

    private void OnClickSettings()
    {
        SettingsUI.instance.Show();
    }

    private void OnClickQuit()
    {
        MessagePanel.instance.Open(messageQuit, Quit);
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Exit");
    }

    public void OnEscClick(InputAction.CallbackContext ctx)
    {
        if (SettingsUI.instance.GetActive())
        {
            SettingsUI.instance.Close();
            return;
        }

        if (LoadPanelUI.instance.GetActive())
        {
            LoadPanelUI.instance.Close();
            return;
        }
    }

    public void OnClickGuide()
    {
        Application.OpenURL(guideURL);
    }

    public void OnClickSteam()
    {
        Application.OpenURL(steamURL);
    }

    public void OnClickDiscord()
    {
        Application.OpenURL(discordURL);
    }

    public void OnClickX()
    {
        Application.OpenURL(XURL);
    }

    public void OnClickEnglish()
    {
        englishImg.overrideSprite = englishActiveSprite;
        polishImg.overrideSprite = polishDeactiveSprite;
        russianImg.overrideSprite = russianDeactiveSprite;
        italianImg.overrideSprite = italianDeactiveSprite;
        PlayerPrefs.SetInt("Language", 0);
        PlayerPrefs.Save();
        SetLocText();
    }

    public void OnClickPolish()
    {
        polishImg.overrideSprite = polishActiveSprite;
        englishImg.overrideSprite = englishDeactiveSprite;
        russianImg.overrideSprite = russianDeactiveSprite;
        italianImg.overrideSprite = italianDeactiveSprite;
        PlayerPrefs.SetInt("Language", 1);
        PlayerPrefs.Save();
        SetLocText();
    }

    public void OnClickRussian()
    {
        russianImg.overrideSprite = russianActiveSprite;
        englishImg.overrideSprite = englishDeactiveSprite;
        polishImg.overrideSprite = polishDeactiveSprite;
        italianImg.overrideSprite = italianDeactiveSprite;
        PlayerPrefs.SetInt("Language", 2);
        PlayerPrefs.Save();
        SetLocText();
    }

    public void OnClickItalian()
    {
        russianImg.overrideSprite = russianDeactiveSprite;
        englishImg.overrideSprite = englishDeactiveSprite;
        polishImg.overrideSprite = polishDeactiveSprite;
        italianImg.overrideSprite = italianActiveSprite;
        PlayerPrefs.SetInt("Language", 3);
        PlayerPrefs.Save();
        SetLocText();
    }

    public void HideLoadOldSave()
    {
        string folderPath = Application.persistentDataPath + "/Save";
        if (!Directory.Exists(folderPath))
        {
            Destroy(loadOldSave.gameObject);
        }
    }

}
