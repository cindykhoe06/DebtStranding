using UnityEngine;
using UnityEngine.SceneManagement;

// Pasang di GameObject "MainMenuController" (kosong) di scene MainMenu.
// Hubungkan ke OnClick() tiap tombol.
public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject rulesPanel;
    public GameObject settingsPanel;

    [Header("Scene")]
    public string gameSceneName = "Level1";

    [Header("Audio (opsional)")]
    public AudioSource sfxSource;
    public AudioClip clickClip;

    void Start()
    {
        ShowMain();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnEnter()
    {
        PlayClick();
        SceneManager.LoadScene(gameSceneName);
    }

    public void OnRules()    { PlayClick(); SetPanel(rulesPanel); }
    public void OnSettings() { PlayClick(); SetPanel(settingsPanel); }
    public void OnBack()     { PlayClick(); ShowMain(); }

    public void OnExit()
    {
        PlayClick();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void ShowMain() => SetPanel(mainPanel);

    void SetPanel(GameObject target)
    {
        if (mainPanel) mainPanel.SetActive(target == mainPanel);
        if (rulesPanel) rulesPanel.SetActive(target == rulesPanel);
        if (settingsPanel) settingsPanel.SetActive(target == settingsPanel);

        AnimatePanelIn(target);
    }

    System.Collections.Generic.Dictionary<Transform, Vector3> cachedScales = new System.Collections.Generic.Dictionary<Transform, Vector3>();

    void AnimateElementPopIn(Transform t, float delay = 0f, float duration = 0.35f)
    {
        if (t == null) return;
        if (!cachedScales.ContainsKey(t)) cachedScales[t] = t.localScale;
        Vector3 baseScale = cachedScales[t];

        iTween.Stop(t.gameObject);
        t.localScale = baseScale;
        iTween.ScaleFrom(t.gameObject, iTween.Hash(
            "scale", baseScale * 0.85f,
            "time", duration,
            "delay", delay,
            "easetype", iTween.EaseType.easeOutBack,
            "ignoretimescale", true
        ));
    }

    void AnimatePanelIn(GameObject panel)
    {
        if (panel == null) return;

        if (panel == mainPanel)
        {
            Transform title = panel.transform.Find("LeftColumn/Title");
            Transform receipt = panel.transform.Find("LeftColumn/ReceiptPaper");
            if (title != null) AnimateElementPopIn(title, 0f, 0.35f);
            if (receipt != null) AnimateElementPopIn(receipt, 0.08f, 0.4f);
            if (title == null && receipt == null) AnimateElementPopIn(panel.transform, 0f, 0.35f);
        }
        else if (panel == rulesPanel)
        {
            Transform paper = panel.transform.Find("RulesPaper");
            AnimateElementPopIn(paper != null ? paper : panel.transform, 0f, 0.3f);
        }
        else if (panel == settingsPanel)
        {
            Transform paper = panel.transform.Find("SettingsPaper");
            AnimateElementPopIn(paper != null ? paper : panel.transform, 0f, 0.3f);
        }
    }

    void PlayClick()
    {
        if (sfxSource && clickClip) sfxSource.PlayOneShot(clickClip);
    }
}
