using UnityEngine;

public class ResponsiveUI : MonoBehaviour
{
    public GameObject UI_1920x1080;
    public GameObject UI_3_4;
    public GameObject UI_21_9;

    public UIManagerHome uiManager;
    public GachaVideo gachaVideoManager;
    public ScreenManager screenManager;
    public Player player;

    private int lastWidth;
    private int lastHeight;

    void Start()
    {

        UpdateUI();

        lastWidth = Screen.width;
        lastHeight = Screen.height;
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            lastWidth = Screen.width;
            lastHeight = Screen.height;

            UpdateUI();
        }
    }

    public void Set16_9()
    {
        Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);
        UnpauseUI();
    }

    public void Set3_4()
    {
        Screen.SetResolution(720, 960, FullScreenMode.Windowed);
        UnpauseUI();
    }

    public void Set21_9()
    {
        Screen.SetResolution(1920, 823, FullScreenMode.Windowed);
        UnpauseUI();
    }

    private void UnpauseUI()
    {
        if (uiManager != null)
        {
            uiManager.pause = false;
        }

        if (screenManager != null)
        {
            screenManager.pause = false;
        }
    }

    void UpdateUI()
    {
        float ratio = (float)Screen.width / Screen.height;

        GameObject selectedUI;

        if (ratio < 1f)
        {
            selectedUI = UI_3_4;
        }
        else if (ratio > 2f)
        {
            selectedUI = UI_21_9;
        }
        else
        {
            selectedUI = UI_1920x1080;
        }

        UI_1920x1080.SetActive(selectedUI == UI_1920x1080);
        UI_3_4.SetActive(selectedUI == UI_3_4);
        UI_21_9.SetActive(selectedUI == UI_21_9);

        HomeUIReferences homeReferences = selectedUI.GetComponent<HomeUIReferences>();

        if (homeReferences != null)
        {
            if (uiManager != null)
            {
                uiManager.SetUI(homeReferences);
            }

            if (gachaVideoManager != null)
            {
                gachaVideoManager.SetUI(homeReferences);
            }

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.SetUI(homeReferences);
            }
        }

        LevelUIReferences levelReferences = selectedUI.GetComponent<LevelUIReferences>();

        if (levelReferences != null)
        {
            if (screenManager != null)
            {
                screenManager.SetUI(levelReferences);
            }

            if (player != null)
            {
                player.SetUI(levelReferences);
            }

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.SetLevelUI(levelReferences);
            }
        }
    }

}
