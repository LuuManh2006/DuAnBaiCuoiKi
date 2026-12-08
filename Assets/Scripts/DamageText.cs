using UnityEngine;
using TMPro;

public class DamageText : MonoBehaviour
{
    public TextMeshPro damageText;

    private Vector3 startScale;
    private float timer;
    public float lifeTime = 0.8f;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        transform.position += Vector3.up * 1f * Time.deltaTime;

        transform.localScale = Vector3.Lerp(transform.localScale,Vector3.zero,5f * Time.deltaTime);
    }
    public void Setup(float damage, bool isCritical)
    {
        damageText.text = Mathf.RoundToInt(damage).ToString();

        if (isCritical)
        {
            damageText.color = Color.red;
            damageText.fontSize = 6;
        }
        else
        {
            damageText.color = Color.white;
            damageText.fontSize = 4;
        }

        Destroy(gameObject, 0.8f);
    }
}
