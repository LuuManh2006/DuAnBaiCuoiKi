using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHome : MonoBehaviour
{
    public float moveX;
    private Animator playerAnim;
    private Rigidbody2D rb;
    public UIManagerHome uiManagerHome;

    [Header("Input")]
    public InputAction Nhay;
    public InputAction Luot;

    private bool isGrounded = true;
    private bool isLuot = false;
    private bool isNhay = false;

    [Header("Chi so")]
    public Transform attackPoint;
    public float speed = 5f;
    public float ATKplayer = 20f;
    public float HPplayer = 3000f;
    public float attackRange = 0.5f;

    [Header("Sound")]
    public AudioClip run;
    public AudioClip dash;
    public AudioClip jump;
    public AudioSource runAudioSource;
    private AudioSource playerSound;
    void Start()
    {
        Nhay.Enable();
        Luot.Enable();
        rb = GetComponent<Rigidbody2D>();
        playerAnim = GetComponent<Animator>();
        playerSound = GetComponent<AudioSource>();
        uiManagerHome = uiManagerHome.GetComponent<UIManagerHome>();
    }

    void Update()
    {
        if (uiManagerHome.pause == true)
        {
            playerAnim.SetFloat("moveX", -1f);
            runAudioSource.Stop();
            return;
        }
        if (!isLuot || isNhay)
        {
            moveX = Input.GetAxis("Horizontal");
            Vector3 movement = new Vector3(moveX, 0, 0);
            transform.Translate(movement * speed * Time.deltaTime);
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
        if (Luot.triggered && !isLuot)
        {
            isLuot = true;
            playerAnim.SetTrigger("Luot");
            playerSound.PlayOneShot(dash, 1.0f);
            if (isGrounded)
            {
                float direction = transform.localScale.x;
                rb.linearVelocity = new Vector2(direction * speed * 1.5f, rb.linearVelocity.y);
            }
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

    public void EndLuot()
    {
        isLuot = false;
        rb.linearVelocity = Vector2.zero;
    }
}
