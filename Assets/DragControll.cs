using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class DragControll : MonoBehaviour
{
    public LineRenderer line;
    public Rigidbody2D rb;
    public float dragLimit = 3f;
    public float forceToAdd = 8f;
    private Camera cam;
    private bool isDragging;
    public Transform startPoint;
    public GameObject gameOverPanel; // پنل پایان بازی

    public int groundHitCount = 0;
    public int score = 0;
    private TMP_Text scoreText;
    // Removed 'reset' flag as it's not strictly necessary with the revised logic
    // private bool reset = false; 
    [HideInInspector] public GameObject heart1;
    [HideInInspector] public GameObject heart2;
    [HideInInspector] public GameObject heart3;

    private AudioSource audioSource;

    Vector3 MousePosition
    {
        get
        {
            Vector3 pos = cam.ScreenToWorldPoint(Input.mousePosition);
            pos.z = 0f;
            return pos;
        }
    }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        Debug.Log("Start method called.");
        cam = Camera.main;
        line.positionCount = 2;
        line.SetPosition(0, Vector2.zero);
        line.SetPosition(1, Vector2.zero);
        line.enabled = false;
        score = 0; // Ensure score is 0 at the start of the game

        GameObject scoreObj = GameObject.FindWithTag("ScoreText");
        if (scoreObj != null)
        {
            scoreText = scoreObj.GetComponent<TMP_Text>();
            Debug.Log("ScoreText found: " + scoreText.text); // اطمینان از اینکه درست رفرنس داده شده
        }
        else
            Debug.LogError("آبجکت با tag 'ScoreText' پیدا نشد!");

        UpdateScoreUI(); // Update UI to show 0 score initially

        heart1 = GameObject.FindWithTag("Heart1");
        heart2 = GameObject.FindWithTag("Heart2");
        heart3 = GameObject.FindWithTag("Heart3");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false); // پنل را ابتدا مخفی کن
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.SetText(score.ToString());
            Debug.Log("After score UI update: " + scoreText.text);
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isDragging)
        {
            // Only start dragging if the game is not over or paused
            if (!gameOverPanel.activeSelf) // Assuming gameOverPanel being active means game is over/paused
            {
                DragStart();
            }
        }
        if (isDragging)
        {
            Drag();
        }
        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            DragEnd();
        }
    }

    public void DragEnd()
    {
        Debug.Log("DragEnd called.");

        // Removed the 'reset' check here. The score increment should only happen
        // when the ball is hit, not right after a reset.
        isDragging = false;
        line.enabled = false;
        Vector3 startPos = line.GetPosition(0);
        Vector3 currentPos = line.GetPosition(1);
        Vector3 distance = currentPos - startPos;
        distance = Vector3.ClampMagnitude(distance, dragLimit);
        Vector3 finalForce = distance * forceToAdd;

        rb.AddForce(-finalForce, ForceMode2D.Impulse);

        // Score increment and UI update should ideally happen when the ball
        // interacts with a specific object (e.g., ground, player's foot),
        // not every time DragEnd is called after a mouse release.
        // For now, keeping it here as per your original logic, but consider
        // moving it to a collision detection method for more accurate scoring.
        score++; // هر ضربه امتیاز اضافه شود
        UpdateScoreUI();

        PlayHitSound(); // پخش صدا در اینجا فراخوانی می‌شود

        // اگر امتیاز به 20 رسید، برو به Level2
        if (score >= 20)
        {
            SceneManager.LoadScene("Level2");
        }
    }


    void DragStart()
    {
        Debug.Log("DragStart called.");
        line.enabled = true;
        isDragging = true;
        line.SetPosition(0, MousePosition);
    }

    void Drag()
    {
        Vector3 startPos = line.GetPosition(0);
        Vector3 currentPos = MousePosition;
        Vector3 distance = currentPos - startPos;
        if (distance.magnitude <= dragLimit)
        {
            line.SetPosition(1, currentPos);
        }
        else
        {
            Vector3 limitVector = startPos + (distance.normalized * dragLimit);
            line.SetPosition(1, limitVector);
        }
    }

    public void PlayHitSound()
    {
        if (audioSource != null)
            audioSource.Play();
    }

    public void ResetGame()
    {
        Debug.Log("ResetGame called.");

        groundHitCount = 0;
        score = 0; // اطمینان از اینکه امتیاز صفر است
        UpdateScoreUI(); // بروزرسانی UI برای نمایش مقدار جدید امتیاز. این کافی است، نیازی به scoreText.text = "0" نیست.

        // تنظیم مجدد وضعیت بازی
        isDragging = false; // اطمینان از اینکه درگ غیرفعال است

        if (heart1 != null) heart1.SetActive(true);
        if (heart2 != null) heart2.SetActive(true);
        if (heart3 != null) heart3.SetActive(true);

        if (startPoint != null)
        {
            transform.position = startPoint.position;
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f; // Reset angular velocity too
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // پس از ریست کامل، توپ را در حالت آماده برای اولین ضربه قرار می‌دهیم.
        // نیازی به DragStart فوری نیست، کاربر باید دوباره کلیک کند.
        // اگر می‌خواهید توپ به صورت خودکار آماده ضربه باشد (مثل شروع از نو)،
        // می‌توانید وضعیت اولیه را طوری تنظیم کنید که DragStart() در Update()
        // با اولین کلیک ماوس فراخوانی شود.
    }
}
