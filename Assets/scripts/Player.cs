using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    public float movementSpeed = 12f;
    public float scoreMultiplier = 10f;

    [Header("Звуки")]
    public AudioClip fallSound;           // Звук при падении
    public AudioClip jumpSound;           // Звук прыжка (можно оставить, если хочешь с платформы)

    private Rigidbody2D rb;
    private float movement = 0f;
    private Vector3 originalScale;
    private Camera mainCamera;
    private MenuManager menuManager;
    private AudioSource sfxSource;        // Для звуков прыжка и падения

    private bool gameStarted = false;
    private float maxHeight = 0f;
    private int currentScore = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 1.0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.drag = 0.1f;
        rb.angularDrag = 0f;

        originalScale = transform.localScale;
        mainCamera = Camera.main;
        menuManager = FindObjectOfType<MenuManager>();

        // Добавляем AudioSource для SFX, если его нет
        sfxSource = GetComponent<AudioSource>();
        if (sfxSource == null)
            sfxSource = gameObject.AddComponent<AudioSource>();

        FreezePlayer();
        transform.position = new Vector3(0f, 0.5f, 0f);
    }

    public void StartGame()
    {
        gameStarted = true;
        maxHeight = 0f;
        currentScore = 0;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.velocity = new Vector2(0f, -3f);
    }

    void Update()
    {
        if (!gameStarted) return;

        movement = Input.GetAxis("Horizontal") * movementSpeed;

        if (movement != 0f)
        {
            float flipX = Mathf.Sign(movement);
            transform.localScale = new Vector3(originalScale.x * flipX, originalScale.y, originalScale.z);
        }

        maxHeight = Mathf.Max(maxHeight, transform.position.y);
        currentScore = Mathf.RoundToInt(maxHeight * scoreMultiplier);
        menuManager?.UpdateScoreUI(currentScore);
    }

    void FixedUpdate()
    {
        if (!gameStarted) return;
        rb.velocity = new Vector2(movement, rb.velocity.y);
    }

    void LateUpdate()
    {
        if (!gameStarted) return;

        if (transform.position.y < mainCamera.transform.position.y - 8f)
        {
            if (fallSound != null)
                sfxSource.PlayOneShot(fallSound);

            menuManager?.OnPlayerDeath(currentScore);
            gameStarted = false;
            FreezePlayer();
        }
    }

    // Можно вызвать с платформы, если хочешь звук прыжка
    public void PlayJumpSound()
    {
        if (jumpSound != null && sfxSource != null)
            sfxSource.PlayOneShot(jumpSound);
    }

    private void FreezePlayer()
    {
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }
}