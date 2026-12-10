using UnityEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ScreenManager : MonoBehaviour
{
    private bool resultShown = false;

    public int count = 0;
    public float goldMining = 0;
    public float diamondMining = 0;
    public bool pause = false;
    public int maxCount = 0;

    public static ScreenManager Instance;

    public GameObject[] winScreen;
    public GameObject[] loseScreen;
    public GameObject setting;
    public GameObject chiSo;
    public GameObject showGoldReward;
    public GameObject showDiamondReward;

    public Button backHomeButton;
    public Button restartButton;
    public Button settingButton;
    public Button chiSoButton;
    public Button outSettingButton;
    public Button outChiSoButton;

    public TextMeshProUGUI kill;
    public TextMeshProUGUI chisoHP;
    public TextMeshProUGUI chisoATK;
    public TextMeshProUGUI goldInLevel;
    public TextMeshProUGUI diamondInLevel;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI chiSoText;
    public TextMeshProUGUI winTimeText;

    private float timeElapsed;

    private Player player;
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        player = FindFirstObjectByType<Player>();
    }

    public void SetUI(LevelUIReferences ui)
    {
        if (ui == null) return;

        if (settingButton != null)
            settingButton.onClick.RemoveListener(Setting);

        if (chiSoButton != null)
            chiSoButton.onClick.RemoveListener(Chiso);

        if (outSettingButton != null)
            outSettingButton.onClick.RemoveListener(OffSetting);

        if (outChiSoButton != null)
            outChiSoButton.onClick.RemoveListener(OffChiso);

        if (backHomeButton != null)
            backHomeButton.onClick.RemoveListener(BackHome);

        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartLevel);

        winScreen = ui.winScreen;
        loseScreen = ui.loseScreen;

        setting = ui.setting;
        chiSo = ui.chiSo;

        backHomeButton = ui.backHomeButton;
        restartButton = ui.restartButton;
        settingButton = ui.settingButton;
        chiSoButton = ui.chiSoButton;
        outSettingButton = ui.outSettingButton;
        outChiSoButton = ui.outChiSoButton;

        kill = ui.kill;
        chisoHP = ui.chisoHP;
        chisoATK = ui.chisoATK;
        goldInLevel = ui.goldInLevel;
        diamondInLevel = ui.diamondInLevel;
        timerText = ui.timerText;
        chiSoText = ui.chiSoText;
        winTimeText = ui.winTimeText;

        if (settingButton != null)
            settingButton.onClick.AddListener(Setting);

        if (chiSoButton != null)
            chiSoButton.onClick.AddListener(Chiso);

        if (outSettingButton != null)
            outSettingButton.onClick.AddListener(OffSetting);

        if (outChiSoButton != null)
            outChiSoButton.onClick.AddListener(OffChiso);

        if (backHomeButton != null)
            backHomeButton.onClick.AddListener(BackHome);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartLevel);
    }

    void Update()
    {
        kill.text = count.ToString() + "/" + maxCount.ToString();
        chisoHP.text = "HP: " + Mathf.RoundToInt(player.HPplayerInLevel);
        chisoATK.text = "ATK: " + player.ATKplayer.ToString();
        goldInLevel.text = "+ " + goldMining.ToString();
        diamondInLevel.text = "+ " + diamondMining.ToString();
        chiSoText.text = "HP: " + Mathf.RoundToInt(player.HPplayer) + "\n"
            + "ATK: " + player.ATKplayer.ToString() + "\n"
            + "DEF: " + player.DEFplayer.ToString() + "\n"
            + "Crit rate: " + player.critRateplayer.ToString() + "%";

        if (!pause && !resultShown)
        {
            timeElapsed += Time.deltaTime;
        }

        timerText.text = FormatTime(timeElapsed);

        if (count >= maxCount && !resultShown)
        {
            resultShown = true;
            pause = true;

            string finishTime = FormatTime(timeElapsed);

            timerText.text = finishTime;

            if (winTimeText != null)
            {
                winTimeText.text = finishTime;
            }

            UnlockNextLevel();

            for (int i = 0; i < winScreen.Length; i++)
            {
                winScreen[i].SetActive(true);
            }

        }
        else if (player != null && player.HPplayerInLevel <= 0 && !resultShown)
        {
            resultShown = true;
            chisoHP.text = "HP: 0";
            pause = true;

            string finishTime = FormatTime(timeElapsed);
            timerText.text = finishTime;
            if (winTimeText != null)
            {
                winTimeText.text = finishTime;
            }
            for (int i = 0; i < loseScreen.Length; i++)
            {
                loseScreen[i].SetActive(true);
            }
        }
    }

    private string FormatTime(float time)
    {
        int totalSeconds = Mathf.FloorToInt(time);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void BackHome()
    {
        goldMining = 0;
        SceneManager.LoadScene("Home");
    }

    public void Setting()
    {
        setting.SetActive(true);
        backHomeButton.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);
        pause = true;
    }

    public void OffSetting()
    {
        setting.SetActive(false);
        backHomeButton.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        pause = false;
    }
    public void Chiso()
    {
        chiSo.SetActive(true);
        pause = true;
    }

    public void OffChiso()
    {
        chiSo.SetActive(false);
        pause = false;
    }

    private void UnlockNextLevel()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (!sceneName.StartsWith("Lv ")) return;

        string levelText = sceneName.Substring(3).Trim();

        if (!int.TryParse(levelText, out int currentLevel)) return;

        int maxUnlockedLevel = PlayerPrefs.GetInt("MaxUnlockedLevel", 1);

        int nextLevel = Mathf.Min(currentLevel + 1, 20);

        if (nextLevel > maxUnlockedLevel)
        {
            PlayerPrefs.SetInt("MaxUnlockedLevel", nextLevel);
            PlayerPrefs.Save();
        }
    }

    public void ShowGoldReward(float gold, Vector3 position)
    {
        GameObject showgold = Instantiate(showGoldReward);
        showgold.transform.position = position;
        TextMeshPro goldReward = showgold.GetComponentInChildren<TextMeshPro>();
        goldReward.text = gold.ToString();
        showgold.transform.Translate(new Vector3(0, 1, 0)*1.5f*Time.deltaTime);
        StartCoroutine(MoveGoldUp(showgold));
        Destroy(showgold, 1f);
    }
    public void ShowDiamondReward(float diamond, Vector3 position)
    {
        GameObject showdiamond = Instantiate(showDiamondReward);
        showdiamond.transform.position = position;
        TextMeshPro diamondReward = showdiamond.GetComponentInChildren<TextMeshPro>();
        diamondReward.text = diamond.ToString();
        showdiamond.transform.Translate(new Vector3(0, 1, 0)*1.5f*Time.deltaTime);
        StartCoroutine(MoveGoldUp(showdiamond));
        Destroy(showdiamond, 1f);
    }

    IEnumerator MoveGoldUp(GameObject obj)
    {
        float time = 0f;
        float duration = 1f;
        float speed = 1.5f;

        while (time < duration)
        {
            if (obj == null) yield break;

            obj.transform.position += Vector3.up * speed * Time.deltaTime;

            time += Time.deltaTime;

            yield return null;
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        pause = false;

        Scene currentScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene(currentScene.name);
    }
}
