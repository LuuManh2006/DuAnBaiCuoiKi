using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class EnemyBoss : MonoBehaviour
{
    private Transform target;
    private Animator enemyAnim;
    private AudioSource enemySound;

    private bool dachet = false;
    private bool isJumping = false;
    private bool wasPaused = false;
    private bool leapDamageApplied = false;

    private float originalAnimatorSpeed;
    private float attackCooldownRemaining;
    private float nextTargetSearchTime;

    private const float targetSearchInterval = 0.3f;

    [Header("Chi so Boss")]
    public Transform attackPoint;
    public float ATKenemy = 30f;
    public float HPenemy = 1000f;
    public float speed = 3f;
    public float khoangcachduoi = 25f;

    [Header("Boss HP Bar")]
    public Slider hpSlider;
    public TextMeshProUGUI hpText;

    private float maxHPValue;

    private Transform hpBarCanvas;
    private Vector3 hpBarOriginalScale;
    private float initialParentScaleSign;

    [Header("Huong Sprite")]
    public bool spriteFacesRight = false;

    [Header("Tan cong nhay")]
    public float attackInterval = 5f;
    public float leapRange = 6f;
    public float leapDuration = 0.5f;
    public float leapHeight = 2f;
    public float leapStopDistance = 0.5f;
    public float leapDamageRadius = 1.5f;
    public float stopDistance = 1.2f;

    [Header("Reward")]
    public float goldReward = 0;
    public float diamondReward = 0;

    [Header("Sound")]
    public AudioClip attackSound;
    public AudioClip impactSound;
    public AudioClip deadSound;
    public AudioClip dropGold;

    [Header("Effect + Item")]
    public GameObject damageTextPrefab;
    public GameObject effectAttack1;

    private readonly Collider2D[] hitBuffer = new Collider2D[16];

    private ContactFilter2D attackFilter;

    private void Start()
    {
        enemyAnim = GetComponent<Animator>();
        enemySound = GetComponent<AudioSource>();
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

                initialParentScaleSign = Mathf.Sign(transform.lossyScale.x);
            }
        }

        UpdateHPBar();

        if (enemyAnim != null)
        {
            originalAnimatorSpeed = enemyAnim.speed;
        }

        attackFilter = new ContactFilter2D();
        attackFilter.useTriggers = true;
        attackCooldownRemaining = attackInterval;

        nextTargetSearchTime = Time.time + Random.Range(0f, targetSearchInterval);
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
                    enemyAnim.speed = 0f;
                }
                wasPaused = true;
            }
            return;
        }

        if (wasPaused)
        {
            if (enemyAnim != null)
            {
                enemyAnim.speed = originalAnimatorSpeed;
            }
            wasPaused = false;
        }
        if (attackCooldownRemaining > 0)
        {
            attackCooldownRemaining -= Time.deltaTime;
        }

        if (target == null && Time.time >= nextTargetSearchTime)
        {
            FindTarget();

            nextTargetSearchTime = Time.time + targetSearchInterval;
        }

        if (target == null) return;

        Vector2 difference = (Vector2)target.position - (Vector2)transform.position;

        if (Mathf.Abs(difference.x) > 0.001f)
        {
            Vector3 scale = transform.localScale;

            float absX = Mathf.Abs(scale.x);

            bool playerOnRight = difference.x > 0;

            float directionSign = (playerOnRight == spriteFacesRight) ? 1f : -1f;

            scale.x = absX * directionSign;

            transform.localScale = scale;
        }

        if (isJumping) return;

        float distanceSqr = difference.sqrMagnitude;

        float chaseDistanceSqr = khoangcachduoi * khoangcachduoi;

        float leapRangeSqr = leapRange * leapRange;

        float stopDistanceSqr = stopDistance * stopDistance;

        if (distanceSqr >= chaseDistanceSqr)
        {
            if (enemyAnim != null)
            {
                enemyAnim.SetBool("Duoi", false);
            }
            return;
        }

        if (attackCooldownRemaining <= 0 && distanceSqr <= leapRangeSqr)
        {
            attackCooldownRemaining = attackInterval;

            StartCoroutine(LeapAttack());
            return;
        }

        if (distanceSqr > stopDistanceSqr)
        {
            Vector3 targetPosition = new Vector3(target.position.x, target.position.y, transform.position.z);

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            if (enemyAnim != null)
            {
                enemyAnim.SetBool("Duoi", true);
            }
        }
        else
        {
            if (enemyAnim != null)
            {
                enemyAnim.SetBool("Duoi", false);
            }
        }
    }

    private IEnumerator LeapAttack()
    {
        if (target == null)
        {
            yield break;
        }

        isJumping = true;
        leapDamageApplied = false;

        if (enemyAnim != null)
        {
            enemyAnim.SetBool("Duoi", false);
            enemyAnim.SetBool("Attack", true);
        }

        if (enemySound != null && attackSound != null)
        {
            enemySound.PlayOneShot(attackSound, 1f);
        }

        Vector3 startPosition = transform.position;
        Vector3 playerPosition = target.position;

        Vector2 direction = ((Vector2)playerPosition - (Vector2)startPosition).normalized;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = transform.localScale.x >= 0 ? Vector2.right : Vector2.left;
        }

        Vector2 endPosition = (Vector2)playerPosition - direction * leapStopDistance;

        float elapsed = 0f;

        while (elapsed < leapDuration)
        {
            if (dachet)
            {
                yield break;
            }

            if (ScreenManager.Instance != null && ScreenManager.Instance.pause)
            {
                yield return null;
                continue;
            }

            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / leapDuration);

            Vector2 position = Vector2.Lerp(startPosition, endPosition, t);

            float jumpOffset = Mathf.Sin(t * Mathf.PI) * leapHeight;

            position.y += jumpOffset;

            transform.position = new Vector3(position.x, position.y, startPosition.z);

            yield return null;
        }

        transform.position = new Vector3(endPosition.x, endPosition.y, startPosition.z);

        AttackPlayer();

        if (enemyAnim != null)
        {
            enemyAnim.SetBool("Attack", false);
        }

        isJumping = false;
    }

    public void AttackPlayer()
    {
        if (!isJumping || leapDamageApplied || dachet) return;

        leapDamageApplied = true;

        Vector2 attackPosition = transform.position;

        if (attackPoint != null)
        {
            attackPosition = attackPoint.position;
        }

        Physics2D.SyncTransforms();

        int hitCount = Physics2D.OverlapCircle(attackPosition, leapDamageRadius, attackFilter, hitBuffer);

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D c = hitBuffer[i];

            if (c == null) continue;

            Player player = c.GetComponentInParent<Player>();

            if (player == null) continue;

            player.TakeDamage(ATKenemy);

            if (enemySound != null && impactSound != null)
            {
                enemySound.PlayOneShot(impactSound, 1f);
            }

            if (effectAttack1 != null)
            {
                GameObject effect1 = Instantiate(effectAttack1, player.transform.position, Quaternion.identity);
                Destroy(effect1, 1f);
            }
            break;
        }
    }

    public void TakeDamage(float damage, bool isCritical)
    {
        if (dachet || damage <= 0) return;

        if (damageTextPrefab != null)
        {
            GameObject popup = Instantiate(damageTextPrefab, transform.position + new Vector3(0, 0.5f, -9.5f), Quaternion.identity);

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
            Die();
        }
    }

    private void Die()
    {
        if (dachet) return;

        dachet = true;
        isJumping = false;

        StopAllCoroutines();

        if (enemyAnim != null)
        {
            enemyAnim.speed = originalAnimatorSpeed;
            enemyAnim.SetBool("Attack", false);
            enemyAnim.SetBool("Duoi", false);
            enemyAnim.SetBool("Death", true);
        }

        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.addGold(goldReward);

            PlayerStats.Instance.diamond += diamondReward;

            PlayerStats.Instance.SaveData();
        }

        if (ScreenManager.Instance != null)
        {
            ScreenManager.Instance.ShowGoldReward(goldReward, transform.position);

            ScreenManager.Instance.count++;

            ScreenManager.Instance.goldMining += goldReward;
            ScreenManager.Instance.diamondMining += diamondReward;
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

        Destroy(gameObject, 2f);
    }

    private void FindTarget()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            target = player.transform;
        }
        else
        {
            target = null;
        }
    }

    private void LateUpdate()
    {
        if (hpBarCanvas == null) return;

        Vector3 scale = hpBarOriginalScale;

        float currentParentSign = Mathf.Sign(transform.lossyScale.x);

        scale.x = hpBarOriginalScale.x * initialParentScaleSign * currentParentSign;

        hpBarCanvas.localScale = scale;
    }

    private void UpdateHPBar()
    {
        float currentHP = Mathf.Clamp(HPenemy, 0f, maxHPValue);

        if (hpSlider != null)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = maxHPValue;
            hpSlider.value = currentHP;
        }

        if (hpText != null)
        {
            hpText.text = Mathf.CeilToInt(currentHP) + "/" + Mathf.CeilToInt(maxHPValue);
        }
    }
}
