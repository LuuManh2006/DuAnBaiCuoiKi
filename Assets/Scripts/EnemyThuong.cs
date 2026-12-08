using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
public class EnemyThuong : MonoBehaviour
{
    private Transform target;
    private Animator enemyAnim;
    private AudioSource enemySound;

    public EnemyType enemyType;

    private bool duoi = true;
    private bool canMove = false;
    private bool dachet = false;
    private bool wasPaused = false;

    private static Transform playerTarget;
    private static float nextPlayerSearchTime;
    private const float targetSearchInterval = 0.3f;

    [Header("Chi so")]
    public Transform attackPoint;
    public float ATKenemy = 10f;
    public float HPenemy = 100;
    public float speed = 2f;
    public float khoangcachduoi = 20f;
    public float khoangcachtancong = 1f;
    public float goldReward = 0;
    public float diamondReward = 0;

    [Header("Sound")]
    public AudioClip attackSound;
    public AudioClip impactSound;
    public AudioClip deadSound;
    public AudioClip dropGold;

    [Header("Effect + Item")]
    public GameObject HealthItem;
    public GameObject DiamondItem;
    public GameObject damageTextPrefab;
    public GameObject effectAttack1;
    public GameObject effectAttack2;

    [Header("Enemy HP Bar")]
    public Slider hpSlider;
    public TextMeshProUGUI hpText;

    private float maxHPValue;
    private Transform hpBarCanvas;
    private Vector3 hpBarOriginalScale;

    private readonly Collider2D[] hitBuffer = new Collider2D[16];
    private ContactFilter2D attackFilter;

    private static readonly Dictionary<GameObject, float> diamondRewards = new Dictionary<GameObject, float>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        diamondRewards.Clear();
        playerTarget = null;
        nextPlayerSearchTime = 0f;
    }

    private void Start()
    {
        enemyAnim = GetComponent<Animator>();
        enemySound = GetComponent<AudioSource>();

        nextPlayerSearchTime = Time.time + Random.Range(0f, targetSearchInterval);

        attackFilter = new ContactFilter2D();
        attackFilter.useTriggers = true;

        maxHPValue = HPenemy;
        if (hpSlider != null)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = maxHPValue;
            hpSlider.value = HPenemy;

            Canvas canvas = hpSlider.GetComponentInParent<Canvas>();

            if (canvas != null)
            {
                hpBarCanvas = canvas.transform;
                hpBarOriginalScale = hpBarCanvas.localScale;
            }
        }
        UpdateHPBar();
    }

    private void Update()
    {
        if (dachet) return;

        bool isPaused = ScreenManager.Instance != null && ScreenManager.Instance.pause;

        if (isPaused)
        {
            if (!wasPaused)
            {
                if (enemyAnim != null)
                {
                    enemyAnim.SetBool("Duoi", false);
                    enemyAnim.SetBool("Attack", false);
                    enemyAnim.Play("IDE");
                }
                wasPaused = true;
            }

            return;
        }

        wasPaused = false;

        if (target == null)
        {
            FindTarget();
        }

        if (target == null) return;

        Vector2 difference = (Vector2)target.position - (Vector2)transform.position;

        float distanceSqr = difference.sqrMagnitude;

        float chaseDistanceSqr = khoangcachduoi * khoangcachduoi;

        float attackDistanceSqr = khoangcachtancong * khoangcachtancong;

        if (Mathf.Abs(difference.x) > 0.001f)
        {
            Vector3 scale = transform.localScale;
            float direction = difference.x > 0 ? 1f : -1f;

            if (Mathf.Sign(scale.x) != direction)
            {
                scale.x = Mathf.Abs(scale.x) * direction;
                transform.localScale = scale;
            }
        }

        if (!canMove)
        {
            if (distanceSqr < chaseDistanceSqr && duoi)
            {
                if (enemyAnim != null)
                {
                    enemyAnim.SetBool("Duoi", true);
                }
            }

            return;
        }

        if (distanceSqr < chaseDistanceSqr && duoi)
        {
            Vector3 targetPosition = new Vector3(target.position.x, target.position.y, transform.position.z);

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            if (enemyAnim != null)
            {
                enemyAnim.SetBool("Duoi", true);
            }
        }
        else if (distanceSqr >= chaseDistanceSqr)
        {
            if (enemyAnim != null)
            {
                enemyAnim.SetBool("Duoi", false);
            }
            canMove = false;
        }

        if (distanceSqr < attackDistanceSqr)
        {
            duoi = false;

            if (enemyAnim != null)
            {
                enemyAnim.SetBool("Attack", true);
                enemyAnim.SetBool("Duoi", false);
            }
        }
        else
        {
            duoi = true;

            if (enemyAnim != null)
            {
                enemyAnim.SetBool("Attack", false);
            }
        }
    }
    public void EndTransform()
    {
        canMove = true;
    }

    public void TakeDamage(float damage, bool isCritical)
    {
        if (dachet) return;
        if (damage <= 0) return;

        if (damageTextPrefab != null)
        {
            GameObject popup = Instantiate(damageTextPrefab, transform.position + new Vector3(0, 1.0f, -9.5f), Quaternion.identity);
            DamageText damageText = popup.GetComponent<DamageText>();

            if (damageText != null)
            {
                damageText.Setup(damage, isCritical);
            }
        }

        HPenemy = Mathf.Max(0f, HPenemy - damage);
        UpdateHPBar();

        if (HPenemy <= 0)
        {
            dachet = true;

            if (HealthItem != null && Random.value <= 0.2f)
            {
                Instantiate(HealthItem, transform.position, Quaternion.identity);
            }

            if (DiamondItem != null && Random.value <= 0.4f)
            {
                GameObject diamond = Instantiate(DiamondItem, transform.position, Quaternion.identity);

                diamondRewards[diamond] = diamondReward;
            }

            if (ScreenManager.Instance != null)
            {
                ScreenManager.Instance.ShowGoldReward(goldReward, transform.position);
                ScreenManager.Instance.count++;
                ScreenManager.Instance.goldMining += goldReward;
            }

            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.addGold(goldReward);
            }

            if (enemySound != null)
            {
                if (deadSound != null)
                {
                    enemySound.PlayOneShot(deadSound, 1f);
                }

                if (dropGold != null)
                {
                    enemySound.PlayOneShot(dropGold, 1f);
                }
            }

            if (enemyAnim != null)
            {
                enemyAnim.SetBool("Death", true);
            }

            Destroy(gameObject, 2f);
        }
    }

    public static void RegisterDiamondReward(GameObject item, float amount)
    {
        if (item != null)
        {
            diamondRewards[item] = amount;
        }
    }

    public static float GetDiamondReward(GameObject item)
    {
        if (item == null) return 0;

        if (diamondRewards.TryGetValue(item, out float amount))
        {
            diamondRewards.Remove(item);
            return amount;
        }

        return 0;
    }

    private void AttackPlayer()
    {
        if (attackPoint == null) return;

        int hitCount = Physics2D.OverlapCircle(attackPoint.position, khoangcachtancong, attackFilter, hitBuffer);

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D c = hitBuffer[i];

            if (c == null) continue;

            Player player = c.GetComponentInParent<Player>();

            if (player == null) continue;

            player.TakeDamage(ATKenemy);

            if (enemySound != null)
            {
                if (attackSound != null)
                {
                    enemySound.PlayOneShot(attackSound, 0.5f);
                }

                if (impactSound != null)
                {
                    enemySound.PlayOneShot(impactSound, 0.25f);
                }
            }

            if (effectAttack1 != null)
            {
                GameObject attack1 = Instantiate(effectAttack1, player.transform.position, attackPoint.rotation);
                Destroy(attack1, 1f);
            }

            if (effectAttack2 != null)
            {
                GameObject attack2 = Instantiate(effectAttack2, player.transform.position, attackPoint.rotation);
                Destroy(attack2, 1f);
            }
            break;
        }
    }

    private void FindTarget()
    {
        if (playerTarget == null && Time.time >= nextPlayerSearchTime)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                playerTarget = player.transform;
            }
            nextPlayerSearchTime = Time.time + targetSearchInterval;
        }
        target = playerTarget;
    }

    void UpdateHPBar()
    {
        float currentHP = Mathf.Clamp(HPenemy, 0f, maxHPValue);

        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHPValue;
            hpSlider.value = currentHP;
        }

        if (hpText != null)
        {
            hpText.text = Mathf.CeilToInt(currentHP) + "/" + Mathf.CeilToInt(maxHPValue);
        }
    }

    private void LateUpdate()
    {
        if (hpBarCanvas == null) return;

        Vector3 scale = hpBarOriginalScale;

        if (transform.lossyScale.x < 0)
        {
            scale.x = -Mathf.Abs(scale.x);
        }
        else
        {
            scale.x = Mathf.Abs(scale.x);
        }
        hpBarCanvas.localScale = scale;
    }
}
