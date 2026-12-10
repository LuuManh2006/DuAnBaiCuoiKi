using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class UIManagerHome : MonoBehaviour
{
    public bool pause = false;

    public HomeUIReferences currentUI;

    public GameObject playPanel;
    public GameObject upgradePanel;
    public GameObject gachaPanel;
    public GameObject bagPanel;
    public GameObject settingPanel;
    public GameObject avatarPanel;
    public GameObject shopPanel;
    public GameObject panel;
    public GameObject QR;
    public GameObject thongTinGacha;
    public GameObject huongDan;

    public TextMeshProUGUI ATKtext;
    public TextMeshProUGUI HPText;
    public TextMeshProUGUI Gold;
    public TextMeshProUGUI Diamond;
    public TextMeshProUGUI chiSo;

    [Header("Reset Level")]
    public bool resetLevelProgress = false;
    public bool unlockAllLevels = true;

    [Header("Level Selection")]
    public Button[] levelButtons;


    private void Start()
    {
        PlayerPrefs.SetInt("MaxUnlockedLevel", 30);
        PlayerPrefs.Save();

        RefreshLevelButtons();
    }

    private void Update()
    {
        if (PlayerStats.Instance == null) return;

        ATKtext.text = "ATK: " + PlayerStats.Instance.ATK;
        HPText.text = "HP: " + PlayerStats.Instance.maxHP;
        Gold.text = PlayerStats.Instance.gold.ToString();
        Diamond.text = PlayerStats.Instance.diamond.ToString();

        chiSo.text =
            "ATK: " + PlayerStats.Instance.totalATK + "\n" +
            "HP: " + PlayerStats.Instance.totalHP + "\n" +
            "DEF: " + PlayerStats.Instance.totalDEF + "\n" +
            "Crit rate: " + PlayerStats.Instance.totalCritRate + "%";
    }

    public void SetUI(HomeUIReferences ui)
    {
        currentUI = ui;

        playPanel = ui.playPanel;
        upgradePanel = ui.upgradePanel;
        gachaPanel = ui.gachaPanel;
        bagPanel = ui.bagPanel;
        settingPanel = ui.settingPanel;
        avatarPanel = ui.avatarPanel;
        shopPanel = ui.shopPanel;
        panel = ui.panel;
        QR = ui.QR;
        thongTinGacha = ui.thongTinGacha;
        huongDan = ui.huongDan;

        ATKtext = ui.ATKtext;
        HPText = ui.HPText;
        Gold = ui.Gold;
        Diamond = ui.Diamond;
        chiSo = ui.chiSo;

        levelButtons = ui.levelButtons;

        RefreshLevelButtons();
    }
    public void openBagPanel()
    {
        bagPanel.SetActive(true);
        panel.SetActive(true);
        pause = true;
    }

    public void outBagPanel()
    {
        bagPanel.SetActive(false);
        panel.SetActive(false);
        pause = false;
    }
    public void openHuongDanPanel()
    {
        huongDan.SetActive(true);
        panel.SetActive(true);
        pause = true;
    }

    public void outHuongDanPanel()
    {
        huongDan.SetActive(false);
        panel.SetActive(false);
        pause = false;
    }
    public void openThongTinGachaPanel()
    {
        thongTinGacha.SetActive(true);
    }

    public void outThongTinGachaPanel()
    {
        thongTinGacha.SetActive(false);
    }
    public void openQR()
    {
        QR.SetActive(true);
    }

    public void outQR()
    {
        QR.SetActive(false);
    }

    public void openShopPanel()
    {
        shopPanel.SetActive(true);
        panel.SetActive(true);
        pause = true;
    }

    public void outShopPanel()
    {
        shopPanel.SetActive(false);
        panel.SetActive(false);
        pause = false;
    }
    public void openUpgradeScreen()
    {
        upgradePanel.SetActive(true);
        panel.SetActive(true);
        pause = true;
    }

    public void outUpgradeScreen()
    {
        upgradePanel.SetActive(false);
        panel.SetActive(false);
        pause = false;
    }

    public void openPlayScreen()
    {
        RefreshLevelButtons();

        playPanel.SetActive(true);
        panel.SetActive(true);
        pause = true;
    }

    public void outPlayScreen()
    {
        playPanel.SetActive(false);
        panel.SetActive(false);
        pause = false;
    }

    public void openGachaScreen()
    {
        gachaPanel.SetActive(true);
        panel.SetActive(true);
        pause = true;
    }

    public void outGachaScreen()
    {
        gachaPanel.SetActive(false);
        panel.SetActive(false);
        pause = false;
    }

    public void openSettingScreen()
    {
        settingPanel.SetActive(true);
        panel.SetActive(true);
        pause = true;
    }

    public void outSettingScreen()
    {
        settingPanel.SetActive(false);
        panel.SetActive(false);
        pause = false;
    }

    public void openAvatarScreen()
    {
        avatarPanel.SetActive(true);
        panel.SetActive(true);
        pause = true;
    }

    public void outAvatarScreen()
    {
        avatarPanel.SetActive(false);
        panel.SetActive(false);
        pause = false;
    }

    public void UpgradeATK()
    {
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.UpgradeATK();
        }
    }

    public void UpgradeHP()
    {
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.UpgradeHP();
        }
    }

    public void RefreshLevelButtons()
    {
        int maxUnlockedLevel = PlayerPrefs.GetInt("MaxUnlockedLevel", 1);

        if (levelButtons == null) return;

        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (levelButtons[i] == null) continue;

            int level = i + 1;

            bool unlocked = level <= maxUnlockedLevel;

            levelButtons[i].interactable = unlocked;

            Transform lockIcon = levelButtons[i].transform.Find("LockIcon");

            if (lockIcon != null)
            {
                lockIcon.gameObject.SetActive(!unlocked);
            }
        }
    }

    private void LoadLevel(int sceneIndex, int actualLevel)
    {
        int maxUnlockedLevel = PlayerPrefs.GetInt("MaxUnlockedLevel", 1);

        if (actualLevel > maxUnlockedLevel)
        {
            return;
        }
        PlayerPrefs.SetInt("CurrentLevel", actualLevel);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Lv " + sceneIndex);
    }

    public void Level1() { LoadLevel(1, 1); }
    public void Level2() { LoadLevel(1, 2); }
    public void Level3() { LoadLevel(1, 3); }
    public void Level4() { LoadLevel(1, 4); }
    public void Level5() { LoadLevel(1, 5); }

    public void Level6() { LoadLevel(2, 6); }
    public void Level7() { LoadLevel(2, 7); }
    public void Level8() { LoadLevel(2, 8); }
    public void Level9() { LoadLevel(2, 9); }
    public void Level10() { LoadLevel(2, 10); }

    public void Level11() { LoadLevel(3, 11); }
    public void Level12() { LoadLevel(3, 12); }
    public void Level13() { LoadLevel(3, 13); }
    public void Level14() { LoadLevel(3, 14); }
    public void Level15() { LoadLevel(3, 15); }

    public void Level16() { LoadLevel(4, 16); }
    public void Level17() { LoadLevel(4, 17); }
    public void Level18() { LoadLevel(4, 18); }
    public void Level19() { LoadLevel(4, 19); }
    public void Level20() { LoadLevel(4, 20); }

    public void Level21() { LoadLevel(5, 21); }
    public void Level22() { LoadLevel(5, 22); }
    public void Level23() { LoadLevel(5, 23); }
    public void Level24() { LoadLevel(5, 24); }
    public void Level25() { LoadLevel(5, 25); }

    public void Level26() { LoadLevel(6, 26); }
    public void Level27() { LoadLevel(6, 27); }
    public void Level28() { LoadLevel(6, 28); }
    public void Level29() { LoadLevel(6, 29); }
    public void Level30() { LoadLevel(6, 30); }
}
