using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Меню")]
    public GameObject menuPanel;
    public TMP_Text highScoreText;

    [Header("Игровой UI")]
    public GameObject gameUIPanel;
    public TMP_Text currentScoreText;
    public TMP_Text highScoreInGameText;

    [Header("Кнопки")]
    public Button startButton;

    [Header("=== ЗВУКИ И МУЗЫКА ===")]
    public AudioClip menuMusic;        // Перетащи сюда музыку для меню
    public AudioClip gameMusic;        // Перетащи сюда музыку для игры
    public AudioSource backgroundMusicSource; // AudioSource для фоновой музыки

    private Player player;

    void Start()
    {
        player = FindObjectOfType<Player>();

        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (gameUIPanel != null)
            gameUIPanel.SetActive(false);

        PlayMenuMusic();
        ShowMenu();
    }

    public void StartGame()
    {
        menuPanel.SetActive(false);
        if (gameUIPanel != null) gameUIPanel.SetActive(true);
        PlayGameMusic();
        player.StartGame();
    }

    public void ShowMenu()
    {
        menuPanel.SetActive(true);
        if (gameUIPanel != null) gameUIPanel.SetActive(false);

        int savedHighScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "Рекорд: " + savedHighScore;

        PlayMenuMusic();
    }

    public void UpdateScoreUI(int currentScore)
    {
        if (currentScoreText != null)
            currentScoreText.text = "Счёт: " + currentScore;

        int savedHighScore = PlayerPrefs.GetInt("HighScore", 0);
        if (currentScore > savedHighScore)
        {
            PlayerPrefs.SetInt("HighScore", currentScore);
            PlayerPrefs.Save();
        }

        if (highScoreInGameText != null)
            highScoreInGameText.text = "Рекорд: " + PlayerPrefs.GetInt("HighScore", 0);
    }

    public void OnPlayerDeath(int finalScore)
    {
        PlayerPrefs.SetInt("HighScore", Mathf.Max(finalScore, PlayerPrefs.GetInt("HighScore", 0)));
        PlayerPrefs.Save();
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    // ——— МУЗЫКА ———
    private void PlayMenuMusic()
    {
        if (backgroundMusicSource != null && menuMusic != null)
        {
            if (backgroundMusicSource.clip != menuMusic)
            {
                backgroundMusicSource.clip = menuMusic;
                backgroundMusicSource.loop = true;
                backgroundMusicSource.Play();
            }
        }
    }

    private void PlayGameMusic()
    {
        if (backgroundMusicSource != null && gameMusic != null)
        {
            if (backgroundMusicSource.clip != gameMusic)
            {
                backgroundMusicSource.clip = gameMusic;
                backgroundMusicSource.loop = true;
                backgroundMusicSource.Play();
            }
        }
    }
}