using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class DragControll2 : MonoBehaviour
{
    public LineRenderer line;
    public Rigidbody2D rb;
    public float dragLimit = 3f;
    public float forceToAdd = 20f; // نیروی اعمال شده در Level2
    private Camera cam;
    private bool isDragging;
    public Transform startPoint;
    public GameObject gameOverPanel; // پنل پایان بازی

    public int groundHitCount = 0;
    public int score = 0;
    private TMP_Text scoreText;

    [HideInInspector] public GameObject heart4; // قلب‌های Level2
    [HideInInspector] public GameObject heart5;
    [HideInInspector] public GameObject heart6;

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
        audioSource = GetComponent<AudioSource>(); // مقداردهی AudioSource در Awake
    }

    void Start()
    {
        Debug.Log("Start method called for DragControll2.");
        cam = Camera.main;
        line.positionCount = 2;
        line.SetPosition(0, Vector2.zero);
        line.SetPosition(1, Vector2.zero);
        line.enabled = false;
        score = 0; // اطمینان از اینکه امتیاز در شروع بازی صفر است
        groundHitCount = 0; // اطمینان از اینکه تعداد برخورد با زمین در شروع بازی صفر است

        GameObject scoreObj = GameObject.FindWithTag("ScoreText");
        if (scoreObj != null)
        {
            scoreText = scoreObj.GetComponent<TMP_Text>();
            Debug.Log("ScoreText found in DragControll2: " + scoreText.text);
        }
        else
        {
            Debug.LogError("آبجکت با tag 'ScoreText' پیدا نشد در DragControll2!");
        }

        // پیدا کردن آبجکت‌های قلب با تگ‌های مربوط به Level2
        heart4 = GameObject.FindWithTag("Heart4");
        heart5 = GameObject.FindWithTag("Heart5");
        heart6 = GameObject.FindWithTag("Heart6");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false); // پنل را ابتدا مخفی کن

        UpdateScoreUI(); // به‌روزرسانی UI برای نمایش امتیاز 0 اولیه
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.SetText(score.ToString());
            Debug.Log("After score UI update in DragControll2: " + scoreText.text);
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isDragging)
        {
            // تنها زمانی شروع به کشیدن کن که پنل پایان بازی فعال نباشد
            if (gameOverPanel == null || !gameOverPanel.activeSelf)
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
        Debug.Log("DragEnd called in DragControll2.");
        isDragging = false;
        line.enabled = false;
        Vector3 startPos = line.GetPosition(0);
        Vector3 currentPos = line.GetPosition(1);
        Vector3 distance = currentPos - startPos;
        distance = Vector3.ClampMagnitude(distance, dragLimit);
        Vector3 finalForce = distance * forceToAdd;

        rb.AddForce(-finalForce, ForceMode2D.Impulse);

        score++; // هر ضربه امتیاز اضافه شود
        UpdateScoreUI();

        PlayHitSound(); // پخش صدا هنگام ضربه بازیکن نیز پخش می‌شود

        // اگر امتیاز به 20 رسید، برو به Level بعدی
        if (score >= 20)
        {
            SceneManager.LoadScene("Level3"); // مثلاً به Level3 می‌رویم
        }
    }

    void DragStart()
    {
        Debug.Log("DragStart called in DragControll2.");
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
        Debug.Log("ResetGame called in DragControll2.");

        groundHitCount = 0;
        score = 0; // اطمینان از اینکه امتیاز صفر است
        UpdateScoreUI(); // به‌روزرسانی UI برای نمایش مقدار جدید امتیاز. این کافی است.

        // تنظیم مجدد وضعیت بازی
        isDragging = false; // اطمینان از اینکه درگ غیرفعال است

        // فعال کردن دوباره قلب‌های Level2
        if (heart4 != null) heart4.SetActive(true);
        if (heart5 != null) heart5.SetActive(true);
        if (heart6 != null) heart6.SetActive(true);

        if (startPoint != null)
        {
            transform.position = startPoint.position;
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f; // ریست کردن سرعت زاویه‌ای نیز
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false); // مخفی کردن پنل پایان بازی
        }
    }
}
