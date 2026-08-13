using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;
    public float waitToLoad = 4f;
    public bool levelJustStarted;
    public bool gamePause;
    public string nextLevel;
    public bool countownStarded;
    public string mainMenuScene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
    }
    private void Awake()
    {
        instance = this;
    }
    private void OnEnable()
    {
        levelJustStarted = true;
    }



    // Update is called once per frame
    void Update()
    {
        countownStarded = UIController.instance.countownStarded;
        if (levelJustStarted && countownStarded == false)
        {
            LevelStart();
        }
        if (gamePause == false && (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape)))
        {
            GamePause();
        }
    }
    public IEnumerator LevelEnd()
    {
        UIController.instance.LevelCleared();
        AudioManager.instance.PlayLevelWin();
        yield return new WaitForSeconds(waitToLoad);

        SceneManager.LoadScene(nextLevel);
    }

    public void LevelStart()
    {
        StartCoroutine(UIController.instance.LevelStart());
    }

    // Zwrotka o zakoñczeniu akcji poprzedzaj¹cych rozpoczêcie poziomu
    public void LevelStarted()
    {
        levelJustStarted = false;
        gamePause = false;
    }


    void Dzwonek()
    {
        // Znajduje wszystkie komponenty AudioSource na scenie (nawet te nieaktywne)
        AudioSource[] sources = Resources.FindObjectsOfTypeAll<AudioSource>();

        Debug.Log($"<color=cyan>Znaleziono {sources.Length} komponentów AudioSource.</color>");

        foreach (AudioSource source in sources)
        {
            // Sprawdzamy, czy to obiekt na scenie (a nie np. prefab w plikach)
            if (source.gameObject.scene.name == null) continue;
            /*
            // w tym przypadku ca³a linijka to skompresowany IF. Sprawdzany jest czy klip jest null. Znak zapytania oznacza sprawdzenie.
            Po znaku zapytania jest deklaracja co zrobiæ w zale¿noœci od tego czy jest true albo false
            Dla true wykonywana jset instrukcja przed dwukropkiem, dla false po dwukropku
            */
            string clipName = source.clip != null ? source.clip.name : "BRAK KLIPU";

            // Wypisuje nazwê obiektu i nazwê przypisanego dŸwiêku
            Debug.Log($"<b>Obiekt:</b> {GetPath(source.transform)} | <b>DŸwiêk:</b> {clipName}", source.gameObject);
        }
    }

    // Funkcja pomocnicza do pobrania pe³nej œcie¿ki w hierarchii
    string GetPath(Transform current)
    {
        if (current.parent == null)
            return current.name;
        return GetPath(current.parent) + "/" + current.name;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
    public void ResumeGame()
    {

        Time.timeScale = 1f;
        LevelStart();
    }

    public void GamePause()
    {
        levelJustStarted = true;
        gamePause = true;
        UIController.instance.GamePaused();
        Time.timeScale = 0f;

    }
}



