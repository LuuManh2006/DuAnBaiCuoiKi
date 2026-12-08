using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
public class GachaVideo : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject gachaVideo;
    public GachaManager gachaManager;

    [Header("Reward UI")]
    public GameObject rewardPanel;
    public Transform rewardGrid;
    public GameObject rewardItemPrefab;

    private bool isPlaying = false;
    private bool videoFinished = false;
    private bool colseReward = false;

    public AudioSource audioSource;
    public AudioClip gachaSound;
    public AudioClip rewardSound;

    public void PlayRollOne()
    {
        if (isPlaying) return;
        if (PlayerStats.Instance == null) return;
        if (PlayerStats.Instance.diamond < 100) return;

        StartCoroutine(PlayAnimation(1));
    }
    public void PlayRollTen()
    {
        if (isPlaying) return;
        if (PlayerStats.Instance == null) return;
        if (PlayerStats.Instance.diamond < 1000) return;

        StartCoroutine(PlayAnimation(10));
    }
    IEnumerator PlayAnimation(int amount)
    {
        isPlaying = true;
        videoFinished = false;
        videoPlayer.Stop();
        videoPlayer.Prepare();

        yield return new WaitUntil(() => videoPlayer.isPrepared);
        gachaVideo.SetActive(true);
        videoPlayer.loopPointReached += VideoEnded;
        audioSource.PlayOneShot(gachaSound);
        videoPlayer.Play();
        yield return new WaitUntil(() => videoFinished);
        videoPlayer.loopPointReached -= VideoEnded;
        videoPlayer.Stop();
        gachaVideo.SetActive(false);
        if (amount == 1)
        {
            bool isNew;
            EquipmentData reward = gachaManager.RollOne(out isNew);
            
            if (reward != null)
            {
                List<EquipmentData> rewards = new List<EquipmentData>();
                List<bool> newFlags = new List<bool>();

                rewards.Add(reward);
                newFlags.Add(isNew);

                yield return StartCoroutine(ShowRewards(rewards, newFlags));
            }
        }
        else
        {
            List<bool> newFlags;
            List<EquipmentData> rewards = gachaManager.RollTen(out newFlags);

            if (rewards != null)
            {
                yield return StartCoroutine(ShowRewards(rewards, newFlags));
            }
        }
        isPlaying = false;
    }
    IEnumerator ShowRewards(List<EquipmentData> rewards, List<bool> newFlags)
    {
        if (rewards == null || newFlags == null) yield break;

        rewardPanel.SetActive(true);

        foreach (Transform child in rewardGrid)
        {
            Destroy(child.gameObject);
        }

        yield return null;

        for (int i = 0; i < rewards.Count; i++)
        {
            GameObject item = Instantiate(rewardItemPrefab, rewardGrid);
            if (!colseReward)
            {
                audioSource.PlayOneShot(rewardSound, 1.0f);
            }
            GachaRewardItemUI itemUI = item.GetComponent<GachaRewardItemUI>();

            if (itemUI != null)
            {
                itemUI.SetItem(rewards[i], newFlags[i]);
                StartCoroutine(PopUpEffect(item.transform));
            }

            yield return new WaitForSeconds(0.8f);
        }
    }
    private void VideoEnded(VideoPlayer vp)
    {
        videoFinished = true;
    }
    public void CloseRewardPanel()
    {
        colseReward = true;
        rewardPanel.SetActive(false);
        audioSource.Stop();
    }
    IEnumerator PopUpEffect(Transform item)
    {
        float duration = 0.2f;
        float time = 0f;

        Vector3 normalScale = item.localScale;
        Vector3 startScale = Vector3.zero;
        Vector3 bigScale = normalScale * 1.2f;

        item.localScale = startScale;

        while (time < duration)
        {
            time += Time.deltaTime;
            item.localScale = Vector3.Lerp(startScale, bigScale, time / duration);
            yield return null;
        }

        time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            item.localScale = Vector3.Lerp(bigScale, normalScale, time / duration);
            yield return null;
        }

        item.localScale = normalScale;
    }

    public void SetUI(HomeUIReferences ui)
    {
        videoPlayer = ui.videoPlayer;
        gachaVideo = ui.gachaVideo;
        rewardPanel = ui.rewardPanel;
        rewardGrid = ui.rewardGrid;
    }
}
