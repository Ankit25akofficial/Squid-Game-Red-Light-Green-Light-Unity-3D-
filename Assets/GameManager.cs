using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static bool canMove = true;

    [Header("Red Light Green Light Time")]
    public float singingTime = 5f;
    public float checkingTime = 3f;

    private float timer;

    [Header("Game Countdown")]
    public float gameTime = 90f;

    [Header("UI")]
    public TextMeshProUGUI lightText;
    public TextMeshProUGUI timerText;

    [Header("Doll")]
    public AudioClip dollSong;
    public AudioSource dollAudio;
    public DollController dollController;

    [Header("Heartbeat")]
    public AudioSource heartbeatAudio;

    bool heartbeatStarted = false;

    [Header("Sniper Laser")]
    public GameObject sniperLaser;

    void Start()
    {
        StartSinging();
    }

    void Update()
    {
        // RED LIGHT GREEN LIGHT TIMER
        timer -= Time.deltaTime;

        // GAME COUNTDOWN TIMER
        gameTime -= Time.deltaTime;

        // TIMER UI
        if(timerText != null)
        {
            int minutes = Mathf.FloorToInt(gameTime / 60);
            int seconds = Mathf.FloorToInt(gameTime % 60);

            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        // HEARTBEAT LAST 10 SEC
        if(gameTime <= 10f && !heartbeatStarted)
        {
            heartbeatStarted = true;

            if(heartbeatAudio != null)
            {
                heartbeatAudio.Play();
            }
        }

        // TIME OVER
        if(gameTime <= 0)
        {
            GameOverByTime();
        }

        // SWITCH MODES
        if(timer <= 0)
        {
            if(canMove)
            {
                StartChecking();
            }
            else
            {
                StartSinging();
            }
        }
    }

    void StartSinging()
    {
        canMove = true;

        timer = singingTime;

        // DOLL LOOKS BACK
        if(dollController != null)
        {
            dollController.LookBack();
        }

        // PLAY SONG
        if(dollAudio != null && dollSong != null)
        {
            dollAudio.clip = dollSong;
            dollAudio.Play();
        }

        // STOP SNIPER LASER
        if(sniperLaser != null)
        {
            sniperLaser.SetActive(false);
        }

        // GREEN LIGHT UI
        if(lightText != null)
        {
            lightText.text = "GREEN LIGHT";
            lightText.color = Color.green;
            lightText.fontSize = 100;
        }

        Debug.Log("MOVE NOW");
    }

    void StartChecking()
    {
        canMove = false;

        timer = checkingTime;

        // STOP SONG
        if(dollAudio != null)
        {
            dollAudio.Stop();
        }

        // DOLL LOOKS FRONT
        if(dollController != null)
        {
            dollController.LookFront();
        }

        // SHOW SNIPER LASER
        if(sniperLaser != null)
        {
            sniperLaser.SetActive(true);
        }

        // RED LIGHT UI
        if(lightText != null)
        {
            lightText.text = "RED LIGHT";
            lightText.color = Color.red;
            lightText.fontSize = 100;
        }

        Debug.Log("DON'T MOVE");
    }

    void GameOverByTime()
    {
        Debug.Log("TIME OVER");

        Time.timeScale = 0f;

        if(UIManager.instance != null)
        {
            UIManager.instance.ShowGameOver();
        }
    }
}