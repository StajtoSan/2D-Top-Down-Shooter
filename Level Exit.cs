using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    public static LevelExit instance;
    public bool levelCleared;
    public string levelToLoad;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelCleared = false;
        instance = this;
        timer = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (levelCleared == true)
        {
            timer = timer + Time.deltaTime;
        }
        if (timer > 5f)
        {
           // SceneManager.LoadScene(levelToLoad);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player-Main"))
        {
            // koñczymy poziom, informacja jest odczytywana przed skrypty ruchów postaci i przeciwników
            levelCleared = true;
            // rozpoczêcie procesu zakoñczenia poziomu - wygaszenie, napis, zniama sceny
            StartCoroutine(LevelManager.instance.LevelEnd());
           
        }
    

    }
}
