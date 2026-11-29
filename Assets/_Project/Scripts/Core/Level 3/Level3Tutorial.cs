
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Level3Tutorial : MonoBehaviour
{
    [Header("Tutorial UI")]
    public GameObject tutorialPanel;

    [Header("Tutorial Settings")]
    [SerializeField] private bool showOnSceneStart = true;

    [Header("Player Controls")]
    public MonoBehaviour[] playerControlScripts;

    [Header("Gameplay Events")]
    public UnityEvent OnGameplayStarted;

    private bool gameStarted = false;
    private bool canStart = false;
    private bool tutorialShowing = false;

    private void Start()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        if (showOnSceneStart)
            ShowTutorial();
    }

    private void Update()
    {
        if (gameStarted || !canStart)
            return;

        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            StartLevel();
        }
    }

    public void ShowTutorial()
    {
        if (gameStarted || tutorialShowing)
            return;

        tutorialShowing = true;

        if (tutorialPanel != null)
            tutorialPanel.SetActive(true);

        // Disable player controls.
        if (playerControlScripts != null)
        {
            foreach (MonoBehaviour script in playerControlScripts)
            {
                if (script != null)
                    script.enabled = false;
            }
        }

        // Pause gameplay.
        Time.timeScale = 0f;

        canStart = false;

        StartCoroutine(AllowStartNextFrame());

        Debug.Log("Space tutorial shown!");
    }

    private IEnumerator AllowStartNextFrame()
    {
        yield return null;

        canStart = true;
    }

    public void StartLevel()
    {
        if (gameStarted || !canStart)
            return;

        gameStarted = true;
        canStart = false;
        tutorialShowing = false;

        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        // Restore player controls.
        if (playerControlScripts != null)
        {
            foreach (MonoBehaviour script in playerControlScripts)
            {
                if (script != null)
                    script.enabled = true;
            }
        }

        Time.timeScale = 1f;

        // Start the money collection phase.
        OnGameplayStarted?.Invoke();

        Debug.Log("Space gameplay started!");
    }
}

