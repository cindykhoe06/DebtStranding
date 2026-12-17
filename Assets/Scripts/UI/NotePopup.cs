using UnityEngine;
using TMPro;

// Shared paper-popup reader for ReadableNote clues. One panel, reused for every note in the
// scene (so placing a new clue never means duplicating UI) - same VT323/#2A1A12 paper style
// as InstructionsPopup, closable with E or Escape, pauses the game while open.
public class NotePopup : MonoBehaviour
{
    public static NotePopup Instance;

    public GameObject panelRoot;
    public TextMeshProUGUI bodyText;

    bool isOpen;

    void Awake()
    {
        Instance = this;
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    void Update()
    {
        if (!isOpen) return;
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
        }
    }

    GameObject GetAnimateTarget()
    {
        if (panelRoot == null) return null;
        Transform paper = panelRoot.transform.Find("Paper");
        return paper != null ? paper.gameObject : panelRoot;
    }

    public void Show(string text)
    {
        if (bodyText != null) bodyText.text = text;
        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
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
        isOpen = true;
        Time.timeScale = 0f;
        GameManager.Instance?.SetInputLocked(true);
    }

    public void Close()
    {
        if (panelRoot != null)
        {
            GameObject target = GetAnimateTarget();
            iTween.Stop(target);
            target.transform.localScale = Vector3.one;
            panelRoot.SetActive(false);
        }
        isOpen = false;
        Time.timeScale = 1f;
        GameManager.Instance?.SetInputLocked(false);
    }
}
