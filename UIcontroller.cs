using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;

public class UIController : MonoBehaviour
{
    public static UIController instance;

    public Slider healthSlider;
    public GameObject slider;
    public Text healthText; // odwo³anie w skrypcie DamagePlayer
    public Text DeathText;
    public Image DeathScreen;
    public Text WinText;
    public Image WinScreen;
    public Image HealthBackground;
    public Image healthIcon;
    public GameObject[] StartText;
    public GameObject StartScreen;
    private float DeathScreenAlpha;
    private float DeathTextAlpha;
    private float timer;
    private double alpha;
    private int health;
    private int maxHealth;
    private Color newColor;

    private bool Dead;
    public bool countownStarded;

    public GameObject pauseMenu;
    private int readyToUnpause;
    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        pauseMenu.SetActive(false);
        DeathScreen.canvasRenderer.SetAlpha(0.0f);
        DeathText.canvasRenderer.SetAlpha(0.0f);
        WinScreen.canvasRenderer.SetAlpha(0.0f);
        WinText.canvasRenderer.SetAlpha(0.0f);
        HealthBackground.canvasRenderer.SetAlpha(0.0f);
        healthIcon.canvasRenderer.SetAlpha(0.0f);
        slider.SetActive(false);
        StartScreen.SetActive(false);
        foreach (GameObject tekst in StartText)
        {
            tekst.gameObject.SetActive(false);
        }
    }



    // Update is called once per frame
    void Update()
    {
        maxHealth = health = DamagePlayer.instance.maxHealth;
        health = DamagePlayer.instance.health;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            readyToUnpause += 1;
        }
        if (readyToUnpause > 1)
        {
            readyToUnpause = 0;
        }
        if (pauseMenu.activeSelf && Input.GetKeyDown(KeyCode.Escape) && readyToUnpause ==0)
        {
            ResumeGame();
        }


        Dead = DamagePlayer.instance.Dead;
        if (health >= 0)
        {
            float r = ((float)health / (float)maxHealth);
            float g = ((float)health / (float)maxHealth);
            float b = ((float)health / (float)maxHealth);
            newColor = new Color(r, g, b, 1);
            healthIcon.color = newColor;
            //healthIcon.CrossFadeColor(new Color((int)r, (int)g, (int)b), 0f, true, false, true);
        }
        alpha = DeathText.canvasRenderer.GetAlpha();
        if (Dead && alpha == 0)
        {
            HealthBackground.CrossFadeAlpha(0, 1f, false);
            healthIcon.CrossFadeAlpha(0, 1f, false);
            DeathScreen.CrossFadeAlpha(1, 3f, false);
            DeathText.CrossFadeAlpha(1, 5f, false);
            slider.SetActive(false);
        }
        if (Dead && alpha == 1)
        {
            SceneManager.LoadScene("Death");
        }
    }
    public void LevelCleared()
    {
        HealthBackground.CrossFadeAlpha(0, 1f, false);
        slider.SetActive(false);
        healthIcon.CrossFadeAlpha(0, 1f, false);
        WinScreen.CrossFadeAlpha(1, 1.5f, false);
        WinText.CrossFadeAlpha(1, 3f, false);
    }

    public IEnumerator LevelStart()
    {
        countownStarded = true;
        StartScreen.SetActive(true);

        yield return new WaitForSeconds(0.25f);

        foreach (GameObject tekst in StartText)
        {
            tekst.gameObject.SetActive(true);

            yield return new WaitForSeconds(1f);

            tekst.gameObject.SetActive(false);
        }

        StartScreen.SetActive(false);
        slider.SetActive(true);
        HealthBackground.canvasRenderer.SetAlpha(1.0f);
        healthIcon.canvasRenderer.SetAlpha(1.0f);
        LevelManager.instance.LevelStarted();

    }

    public void ReturnToMainMenu()
    {
        LevelManager.instance.ReturnToMainMenu();
    }
    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        LevelManager.instance.ResumeGame();
    }
    public void GamePaused()
    {
        pauseMenu.SetActive(true);
    }
}

