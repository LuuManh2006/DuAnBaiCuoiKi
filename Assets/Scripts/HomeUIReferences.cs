using UnityEngine.Video;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HomeUIReferences : MonoBehaviour
{
    [Header("Panels")]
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

    [Header("Texts")]
    public TextMeshProUGUI ATKtext;
    public TextMeshProUGUI HPText;
    public TextMeshProUGUI Gold;
    public TextMeshProUGUI Diamond;
    public TextMeshProUGUI chiSo;

    [Header("Gacha Video")]
    public VideoPlayer videoPlayer;
    public GameObject gachaVideo;

    [Header("Gacha Reward UI")]
    public GameObject rewardPanel;
    public Transform rewardGrid;

    [Header("Level Selection")]
    public Button[] levelButtons;

    [Header("Sound Settings")]
    public Toggle soundToggle;
    public Slider masterVolumeSlider;
    public Slider backgroundSlider;
    public Slider sfxSlider;
    public Slider gameplaySlider;
}
