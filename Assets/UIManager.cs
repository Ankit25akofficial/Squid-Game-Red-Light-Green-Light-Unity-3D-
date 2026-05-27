using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject gameOverText;

    public GameObject winText;

    public static UIManager instance;

    void Awake()
    {
        instance = this;
    }

    public void ShowGameOver()
    {
        gameOverText.SetActive(true);
    }

    public void ShowWin()
    {
        winText.SetActive(true);
    }
}