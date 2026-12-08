using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject player;
    public Vector3 offset;

    [Header("UI 3:4")]
    public float LeftX_3_4 = -46.821f;
    public float RightX_3_4 = -34.698f;

    [Header("UI 16:9")]
    public float LeftX_16_9 = -46.821f;
    public float RightX_16_9 = -34.698f;

    [Header("UI 21:9")]
    public float LeftX_21_9 = -46.821f;
    public float RightX_21_9 = -34.698f;

    void LateUpdate()
    {
        if (player == null) return;

        float ratio = (float)Screen.width / Screen.height;

        float leftX;
        float rightX;

        if (ratio < 1f)
        {
            leftX = LeftX_3_4;
            rightX = RightX_3_4;
        }
        else if (ratio > 2f)
        {
            leftX = LeftX_21_9;
            rightX = RightX_21_9;
        }
        else
        {
            leftX = LeftX_16_9;
            rightX = RightX_16_9;
        }

        Vector3 targetPos = player.transform.position + offset;

        targetPos.x = Mathf.Clamp(targetPos.x, leftX, rightX);

        transform.position = targetPos;
    }
}
