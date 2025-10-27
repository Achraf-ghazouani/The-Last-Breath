using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float runSpeed = 10f;
    public float jumpForce = 5f;
    public Transform cameraTransform;
    public float breath = 100f;
    public float breathDecreaseRate = 5f;
    public float breathDecreaseInterval = 3f;
    public float runningBreathDecreaseInterval = 1.5f;
    public TextMeshProUGUI breathText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI bestTimeText; // To display the best time
    public Image breathBarBackground;
    public Image breathBarForeground;

    private Rigidbody rb;
    private bool isGrounded;
    private float breathTimer;
    private float timeInWater;
    private bool isGameOver = false;
    private float bestTime = float.MaxValue; // Initialize best time to a very high value
    
    public AudioSource gazSound;

    public GameObject gameOverPanel;

    public GameObject pauseMenu;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        breathTimer = breathDecreaseInterval;
        timeInWater = 0f;
        UpdateBreathUI();
        UpdateTimerUI();
        UpdateBestTimeUI();
    }

    void Update()
    {
        if (isGameOver) return;

        Move();
        Jump();
        UpdateBreath();
        UpdateTimer();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pausegame();
        }
    }

    void FixedUpdate()
    {
        rb.angularVelocity = Vector3.zero;
    }

    void Move()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (forward * moveVertical + right * moveHorizontal).normalized;

        if (moveDirection.magnitude > 0.1f)
        {
            float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : moveSpeed;

            Vector3 targetVelocity = moveDirection * currentSpeed;
            rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);

            Quaternion toRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, toRotation, 10f * Time.deltaTime);
        }
        else
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        }
    }

    void Jump()
    {
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void UpdateBreath()
    {
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0);
        float currentBreathDecreaseInterval = isRunning ? runningBreathDecreaseInterval : breathDecreaseInterval;

        breathTimer -= Time.deltaTime;
        if (breathTimer <= 0f)
        {
            breath -= breathDecreaseRate;
            breath = Mathf.Clamp(breath, 0f, 100f);
            breathTimer = currentBreathDecreaseInterval;
            UpdateBreathUI();

            if (breath <= 0f)
            {
                HandleGameOver();
            }
        }
    }

    void UpdateBreathUI()
    {
        breathText.text = "Breath: " + breath.ToString("F0") + "%";
        breathBarForeground.fillAmount = breath / 100f;
    }

    void UpdateTimer()
    {
        timeInWater += Time.deltaTime;
        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        timerText.text = timeInWater.ToString("F1");
    }

    void UpdateBestTimeUI()
    {
        if (bestTime < float.MaxValue)
        {
            bestTimeText.text = "Best Time: " + bestTime.ToString("F2") + "s";
        }
        else
        {
            bestTimeText.text = "Best Time: N/A";
        }
    }

    void HandleGameOver()
    {
        isGameOver = true;

        // Update the best time if the current time is better
        if (timeInWater < bestTime)
        {
            bestTime = timeInWater;
            UpdateBestTimeUI();
        }
        gameOverPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        // Optionally, display a game over UI or message here
        Debug.Log("Best Time: " + bestTime);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
    }

    private bool hasPlayedGazSound = false;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if (collision.gameObject.CompareTag("enemy"))
        {
            IncreaseBreath(10f);
            Transform O2 = collision.gameObject.transform.Find("Object001");
            if (O2 != null)
            {
                O2.gameObject.SetActive(false);
            }

            Transform fire = collision.gameObject.transform.Find("prefV_vfx_fire_green");
            if (fire != null)
            {
                if (!hasPlayedGazSound)
                {
                    // Play gaz audio only once
                    gazSound.Play();
                    hasPlayedGazSound = true;
                }
                StartCoroutine(ActivateFireTemporarily(fire.gameObject, 5555f));
            }
        }
    }

    private IEnumerator ActivateFireTemporarily(GameObject fireObject, float duration)
    {
        fireObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        fireObject.SetActive(false);
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    public void IncreaseBreath(float amount)
    {
        breath = Mathf.Clamp(breath + amount, 0f, 100f);
        UpdateBreathUI();
    }

    public void quitGame()
    {
        Application.Quit();
    }

    public void ResumeGame()
    {
      Time.timeScale = 1;
        pauseMenu.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
    }

    void pausegame()
    {
        Time.timeScale = 0;
        pauseMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }
}
