using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

// WIN / LOSE receipt screens. Retry reloads Main Scene fresh (simplest reliable way to
// reset every piece of mutable state - picked-up coins, opened doors/drawers, tasks, etc.)
public class EndScreenUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Win")]
    public TextMeshProUGUI winSummaryText;

    [Header("Lose")]
    public TextMeshProUGUI loseSummaryText;

    void Awake()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    static GameObject GetAnimateTarget(GameObject root)
    {
        if (root == null) return null;
        Transform paper = root.transform.Find("Paper");
        return paper != null ? paper.gameObject : root;
    }

    public void ShowWin(int coins, int wave, int payments, int lives)
    {
        float elapsed = Time.timeSinceLevelLoad;
        int mins = Mathf.FloorToInt(elapsed / 60f);
        int secs = Mathf.FloorToInt(elapsed % 60f);
        if (winSummaryText != null)
            winSummaryText.text = $"Coins tersisa: {coins}\nWave: {wave}\nPembayaran lunas: {payments}/3\nLives: {lives}\nWaktu: {mins:00}:{secs:00}";
        if (winPanel != null)
        {
            winPanel.SetActive(true);
            GameObject target = GetAnimateTarget(winPanel);
            iTween.Stop(target);
            target.transform.localScale = Vector3.one;
            iTween.ScaleFrom(target, iTween.Hash(
                "scale", new Vector3(1.2f, 1.2f, 1.2f),
                "time", 0.4f,
                "easetype", iTween.EaseType.easeOutBounce,
                "ignoretimescale", true
            ));
        }
    }

    public void ShowLose(string reason, int coins, int payments, int lives)
    {
        if (loseSummaryText != null)
            loseSummaryText.text = $"Penyebab: {reason}\nCoins: {coins}\nPembayaran lunas: {payments}/3\nLives: {lives}";
        if (losePanel != null)
        {
            losePanel.SetActive(true);
            GameObject target = GetAnimateTarget(losePanel);
            iTween.Stop(target);
            target.transform.localScale = Vector3.one;
            iTween.ScaleFrom(target, iTween.Hash(
                "scale", new Vector3(1.15f, 1.15f, 1.15f),
                "time", 0.3f,
                "easetype", iTween.EaseType.easeOutExpo,
                "ignoretimescale", true
            ));
            iTween.ShakePosition(target, iTween.Hash(
                "amount", new Vector3(12f, 12f, 0f),
                "time", 0.45f,
                "ignoretimescale", true
            ));
        }
    }

    public void OnRetryClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Scene");
    }

    public void OnMainMenuClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
