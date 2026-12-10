using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    private float moveX;
    private Animator playerAnim;
    private Rigidbody2D rb;

    [Header("Input")]
    public InputAction Nhay;
    public InputAction TanCong;
    public InputAction Luot;
    public InputAction E;
    public InputAction Q;

    private bool isGrounded = true;
    private bool isAttacking = false;
    private bool isLuot = false;
    private bool isNhay = false;

    [Header("Stun Effect")]
    public Vector3 stunOffsetRight = new Vector3(0.3f, 1f, 0f);
    public Vector3 stunOffsetLeft = new Vector3(-0.3f, 1f, 0f);
    private bool stun = false;
    private float stunCooldown = 0;
    private Transform stunIconTransform;

    [Header("Skill E")]
    public Image cooldownOverlay;
    public TextMeshProUGUI cooldownText;
    public float cooldownE = 15f;
    private bool canUseE = true;
    public float delayE = 0.5f;

    [Header("Skill Q")]
    public Image cooldownOverlay1;
    public TextMeshProUGUI cooldownText1;
    public float cooldownQ = 30f;
    private bool canUse1 = true;

    [Header("Chi so")]
    public Transform attackPoint;
    public float speed = 5f;
    public float ATKplayer = 20f;
    public float HPplayer = 3000f;
    public float HPplayerInLevel;
    public float DEFplayer = 0;
    public float critRateplayer = 0;
    public float attackRange = 0.5f;

    [Header("Effect")]
    public GameObject effectAttack1;
    public GameObject effectAttack2;
    public GameObject effectBlood;
    public GameObject effectE;
    public GameObject healthEffect;
    public GameObject stunEffect;

    [Header("Sound")]
    public AudioClip run;
    public AudioClip attackSound1;
    public AudioClip attackSound2;
    public AudioClip impactSound;
    public AudioClip skillE;
    public AudioClip dash;
    public AudioClip jump;
    public AudioClip healthSound;
    public AudioClip diamondSound;
    public AudioSource runAudioSource;
    private AudioSource playerSound;

    [Header("Player HP Bar")]
    public Slider hpSlider;
    public TextMeshProUGUI hpText;

    private float maxHPValue;

    private Transform hpBarCanvas;
    private Vector3 hpBarOriginalScale;
    private float initialParentScaleSign;
    void Start()
    {
        if (PlayerStats.Instance != null)
        {
            ATKplayer = PlayerStats.Instance.totalATK;
            HPplayer = PlayerStats.Instance.totalHP;
            DEFplayer = PlayerStats.Instance.totalDEF;
            critRateplayer = PlayerStats.Instance.totalCritRate;
        }

        Nhay.Enable();
        TanCong.Enable();
        Luot.Enable();
        E.Enable();
        Q.Enable();

        HPplayerInLevel = HPplayer;
        maxHPValue = HPplayer;

        if (hpSlider != null)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = maxHPValue;
            hpSlider.value = HPplayerInLevel;

            Canvas canvas = hpSlider.GetComponentInParent<Canvas>();

            if (canvas != null)
            {
                hpBarCanvas = canvas.transform;
                hpBarOriginalScale = hpBarCanvas.localScale;

                initialParentScaleSign = Mathf.Sign(transform.lossyScale.x);
            }
        }

        UpdateHPBar();
        rb = GetComponent<Rigidbody2D>();
        playerAnim = GetComponent<Animator>();
        playerSound = GetComponent<AudioSource>();
    }

    public void SetUI(LevelUIReferences ui)
    {
        if (ui == null) return;

        cooldownOverlay = ui.cooldownOverlay;
        cooldownText = ui.cooldownText;

        cooldownOverlay1 = ui.cooldownOverlay1;
        cooldownText1 = ui.cooldownText1;
    }

    void Update()
    {
        if (stun)
        {
            playerAnim.SetFloat("moveX", -1f);
            runAudioSource.Stop();

            stunCooldown -= Time.deltaTime;

            if (stunCooldown <= 0f)
            {
                stunCooldown = 0f;
                stun = false;
            }
            else
            {
                return;
            }
        }

        if (ScreenManager.Instance.pause)
        {
            playerAnim.SetFloat("moveX", -1f);
            runAudioSource.Stop();
            return;
        }

        if (!isAttacking && (!isLuot || isNhay))
        {
            moveX = Input.GetAxis("Horizontal");
            playerAnim.SetFloat("moveX", -1f);
            runAudioSource.clip = run;
            runAudioSource.loop = true;

            if (moveX > 0)
            {
                transform.localScale = new Vector2(2, 2);              
                playerAnim.SetFloat("moveX", 1f);
                if (moveX != 0 && isGrounded)
                {
                    if (!runAudioSource.isPlaying)
                    {
                        runAudioSource.Play();
                    }
                }
                else
                {
                    runAudioSource.Stop();
                }
            }
            else if (moveX < 0)
            {
                transform.localScale = new Vector2(-2, 2);            
                playerAnim.SetFloat("moveX", 1f);
                if (moveX != 0 && isGrounded)
                {
                    if (!runAudioSource.isPlaying)
                    {
                        runAudioSource.Play();
                    }
                }
                else
                {
                    runAudioSource.Stop();
                }
            }
            else
            {
                runAudioSource.Stop();
            }
        }

        if (Nhay.triggered && isGrounded && !isNhay)
        {
            isLuot = true;
            isNhay = true;
            isGrounded = false;

            if (SoundManager.Instance != null && jump != null)
            {
                SoundManager.Instance.PlayGameplaySound(jump, 1f);
            }

            playerAnim.SetBool("isGrounded", false);
            rb.AddForce(Vector2.up * 4, ForceMode2D.Impulse);
            playerAnim.SetTrigger("jump");
            playerAnim.ResetTrigger("Luot");
        }

        if(TanCong.triggered && isGrounded && !isAttacking && moveX == 0)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            isAttacking = true;
            playerAnim.SetTrigger("TanCong");
            rb.linearVelocity = Vector2.zero;   
        }

        if (Luot.triggered && !isLuot && !isAttacking)
        {
            isLuot = true;
            playerAnim.SetTrigger("Luot");
            playerSound.PlayOneShot(dash, 1.0f);

            if (isGrounded)
            {
                float direction = transform.localScale.x;
                rb.linearVelocity=new Vector2(direction*speed*1.3f, rb.linearVelocity.y);
            }
        }

        if (E.triggered && canUseE)
        {
            if (SoundManager.Instance != null && skillE != null)
            {
                SoundManager.Instance.PlayGameplaySound(skillE, 1f);
            }
            StartCoroutine(CooldownE());
            playerAnim.SetTrigger("E");
            StartCoroutine(DelayE());
        }

        if (Q.triggered && canUse1)
        {
            if (SoundManager.Instance != null && healthSound != null)
            {
                SoundManager.Instance.PlayGameplaySound(healthSound, 1f);
            }
            SpawnHealEffect();
            HPplayerInLevel = Mathf.Min(HPplayerInLevel + HPplayer * 0.1f, HPplayer);
            UpdateHPBar();
            StartCoroutine(CooldownQ());
        }
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        if (stun || (ScreenManager.Instance != null && ScreenManager.Instance.pause))
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (!isAttacking && (!isLuot || isNhay))
        {
            rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isLuot = false;
            isNhay = false;
            isGrounded = true;
            playerAnim.SetBool("isGrounded", true);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Meteor") || collision.gameObject.transform.root.CompareTag("Meteor"))
        {
            TakeDamage(300f);
        }

        if (collision.gameObject.CompareTag("Lightning") || collision.gameObject.transform.root.CompareTag("Lightning"))
        {
            TakeDamage(200f);

            stun = true;
            stunCooldown = 3f;

            if (stunEffect != null)
            {
                GameObject stunicon = Instantiate(stunEffect, transform.position, Quaternion.Euler(-90, 0, 0));

                stunIconTransform = stunicon.transform;

                Destroy(stunicon, stunCooldown);
            }
        }

        if (collision.CompareTag("DiamondItem"))
        {
            playerSound.PlayOneShot(diamondSound, 1.0f);
            GameObject diamond = collision.transform.root.gameObject;

            float amount = EnemyThuong.GetDiamondReward(diamond);

            if (amount > 0)
            {
                PlayerStats.Instance.addDiamond(amount);
                ScreenManager.Instance.ShowDiamondReward(amount, diamond.transform.position);
                ScreenManager.Instance.diamondMining += amount;
            }
            Destroy(diamond);
        }

        if (collision.CompareTag("HealthItem"))
        {
            playerSound.PlayOneShot(healthSound, 1.0f);
            SpawnHealEffect();
            HPplayerInLevel = Mathf.Min(HPplayerInLevel + HPplayer * 0.02f, HPplayer);
            UpdateHPBar();
            Destroy(collision.transform.root.gameObject);
        }
    }

    public void EndAttack()
    {
        isAttacking = false;
        playerAnim.ResetTrigger("TanCong");
    }

    public void EndLuot()
    {
        isLuot = false;
        rb.linearVelocity = Vector2.zero;
    }

    void AttackEnemy1()
    {
        AttackEnemies(false);
    }

    void AttackEnemy2()
    {
        AttackEnemies(true);
    }

    private void AttackEnemies(bool secondAttack)
    {
        if (attackPoint == null) return;

        AudioClip attackClip = secondAttack ? attackSound2 : attackSound1;

        if (playerSound != null && attackClip != null)
        {
            playerSound.PlayOneShot(attackClip, 1f);
        }

        Quaternion rot;

        if (secondAttack)
        {
            rot = transform.localScale.x > 0 ? Quaternion.Euler(35.946f, 90, -90) : Quaternion.Euler(35.946f, -90, -90);
        }
        else
        {
            rot = transform.localScale.x > 0 ? Quaternion.Euler(-90, -90, -90) : Quaternion.Euler(-90, 90, -90);
        }

        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange);

        HashSet<EnemyThuong> hitNormalEnemies = new HashSet<EnemyThuong>();

        HashSet<EnemyBoss> hitBosses = new HashSet<EnemyBoss>();

        foreach (Collider2D enemyCollider in enemies)
        {
            if (enemyCollider == null) continue;

            EnemyThuong enemy = enemyCollider.GetComponentInParent<EnemyThuong>();

            if (enemy != null)
            {
                if (!hitNormalEnemies.Add(enemy)) continue;

                bool isCritical = Random.Range(0, 100) < critRateplayer;
                float damage = isCritical ? ATKplayer * 2 : ATKplayer;

                enemy.TakeDamage(damage, isCritical);

                ShowAttackEffects(enemy.transform.position, rot, secondAttack, enemy.HPenemy <= 0);

                continue;
            }

            EnemyBoss boss = enemyCollider.GetComponentInParent<EnemyBoss>();

            if (boss != null)
            {
                if (!hitBosses.Add(boss)) continue;

                bool isCritical = Random.Range(0, 100) < critRateplayer;
                float damage = isCritical ? ATKplayer * 2 : ATKplayer;

                boss.TakeDamage(damage, isCritical);

                ShowAttackEffects(boss.transform.position, rot, secondAttack, boss.HPenemy <= 0);
            }
        }
    }

    private void ShowAttackEffects(Vector3 enemyPosition, Quaternion rot, bool secondAttack, bool isDead)
    {
        if (playerSound != null && impactSound != null)
        {
            playerSound.PlayOneShot(impactSound, 0.5f);
        }

        if (isDead && effectBlood != null)
        {
            GameObject blood = Instantiate(effectBlood, enemyPosition, Quaternion.identity);
            Destroy(blood, 2f);
        }

        GameObject effectPrefab = secondAttack ? effectAttack2 : effectAttack1;

        if (effectPrefab != null)
        {
            GameObject effect = Instantiate(effectPrefab, transform.position, rot);
            Destroy(effect, 2f);
        }
    }

    public void TakeDamage(float damage)
    {
        float finalDamage = damage * (600f / (600f + DEFplayer));

        HPplayerInLevel = Mathf.Max(0f, HPplayerInLevel - finalDamage);

        UpdateHPBar();

        if (HPplayerInLevel <= 0)
        {
            playerAnim.SetBool("Death", true);
        }
    }

    IEnumerator CooldownE()
    {
        canUseE = false;
        float remainingTime = cooldownE;
        cooldownOverlay.fillAmount = 1;
        while(remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            cooldownOverlay.fillAmount = remainingTime / cooldownE;
            cooldownText.text = Mathf.Ceil(remainingTime).ToString();
            yield return null;
        }
        cooldownOverlay.fillAmount = 0;
        cooldownText.text = "";
        canUseE = true;
    }

    IEnumerator DelayE()
    {
        yield return new WaitForSeconds(delayE);
        Quaternion rot;

        if (transform.localScale.x > 0)
        {
            rot = Quaternion.Euler(-180, -90, -90);
        }
        else
        {
            rot = Quaternion.Euler(-180, 90, -90);
        }
        GameObject e = Instantiate(effectE, attackPoint.position, rot);
        float direction = transform.localScale.x > 0 ? 1 : -1;
        e.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(direction * speed * 4, 0);
    }

    IEnumerator CooldownQ()
    {
        canUse1 = false;
        float remainingTime = cooldownQ;
        cooldownOverlay1.fillAmount = 1;

        while (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            cooldownOverlay1.fillAmount = remainingTime / cooldownQ;
            cooldownText1.text = Mathf.Ceil(remainingTime).ToString();
            yield return null;
        }
        cooldownOverlay1.fillAmount = 0;
        cooldownText1.text = "";
        canUse1 = true;
    }

    private void LateUpdate()
    {
        if (stunIconTransform != null)
        {
            Vector3 offset;

            if (transform.localScale.x > 0)
            {
                offset = stunOffsetRight;
            }
            else
            {
                offset = stunOffsetLeft;
            }

            stunIconTransform.position = transform.position + offset;
        }

        if (hpBarCanvas != null)
        {
            Vector3 scale = hpBarOriginalScale;

            float currentParentSign = Mathf.Sign(transform.lossyScale.x);

            scale.x = hpBarOriginalScale.x * initialParentScaleSign * currentParentSign;

            hpBarCanvas.localScale = scale;
        }
    }

    private void UpdateHPBar()
    {
        float currentHP = Mathf.Clamp(HPplayerInLevel, 0f, maxHPValue);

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

    private void SpawnHealEffect()
    {
        if (healthEffect == null) return;
        float direction = transform.localScale.x > 0 ? 1f : -1f;
        Vector3 offset = new Vector3(-0.2f * direction, -0.5f, 0f);

        GameObject healEffect = Instantiate(healthEffect, transform.position + offset, Quaternion.Euler(-90, 0, 0));

        Destroy(healEffect, 5f);
    }
}
