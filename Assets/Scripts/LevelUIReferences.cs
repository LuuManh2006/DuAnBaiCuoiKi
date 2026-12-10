using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LevelUIReferences : MonoBehaviour
{
    [Header("Win / Lose")]
    public GameObject[] winScreen;
    public GameObject[] loseScreen;

    [Header("Panels")]
    public GameObject setting;
    public GameObject chiSo;

    public Button backHomeButton;
    public Button restartButton;
    public Button settingButton;
    public Button chiSoButton;
    public Button outSettingButton;
    public Button outChiSoButton;

    [Header("Text")]
    public TextMeshProUGUI kill;
    public TextMeshProUGUI chisoHP;
    public TextMeshProUGUI chisoATK;
    public TextMeshProUGUI goldInLevel;
    public TextMeshProUGUI diamondInLevel;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI chiSoText;
    public TextMeshProUGUI winTimeText;

    [Header("Skill E")]
    public Image cooldownOverlay;
    public TextMeshProUGUI cooldownText;

    [Header("Skill Q")]
    public Image cooldownOverlay1;
    public TextMeshProUGUI cooldownText1;

    [Header("Sound Settings")]
    public Toggle soundToggle;
    public Slider masterVolumeSlider;
    public Slider backgroundSlider;
    public Slider sfxSlider;
    public Slider gameplaySlider;
}