using UnityEngine;
using UnityEngine.SceneManagement;

// ESC pause menu: Resume / Instructions / Main Menu.
public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public InstructionsPopup instructionsPopup;

    bool isPaused;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.IsGameOver || GameManager.Instance.HasWon)) return;
        if (instructionsPopup != null && instructionsPopup.panelRoot != null && instructionsPopup.panelRoot.activeSelf) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume(); else Pause();
        }
    }

    GameObject GetAnimateTarget()
    {
        if (pausePanel == null) return null;
        Transform paper = pausePanel.transform.Find("Paper");
        return paper != null ? paper.gameObject : pausePanel;
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
            GameObject target = GetAnimateTarget();
            iTween.Stop(target);
            target.transform.localScale = Vector3.one;
            iTween.ScaleFrom(target, iTween.Hash(
                "scale", new Vector3(0.85f, 0.85f, 0.85f),
                "time", 0.25f,
                "easetype", iTween.EaseType.easeOutBack,
                "ignoretimescale", true
            ));
        }
        GameManager.Instance?.SetInputLocked(true);
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null)
        {
            GameObject target = GetAnimateTarget();
            iTween.Stop(target);
            target.transform.localScale = Vector3.one;
            pausePanel.SetActive(false);
        }
        GameManager.Instance?.SetInputLocked(false);
    }

    public void OnInstructionsClicked()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        instructionsPopup?.Show(auto: false);
    }

    public void OnMainMenuClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
