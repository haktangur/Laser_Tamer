using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Elemanları")]
    public GameObject winPanel;

    private bool isGameEnded = false;

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    public void LevelCompleted()
    {
        if (isGameEnded) return;
        isGameEnded = true;

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }

    public void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("Tüm bölümler bitti! İlk bölüme dönülüyor.");
            SceneManager.LoadScene(0); 
        }
    }
}