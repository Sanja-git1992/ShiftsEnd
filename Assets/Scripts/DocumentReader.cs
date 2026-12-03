using UnityEngine;
using TMPro;

public class DocumentReader : MonoBehaviour
{
    public GameObject documentPanel;
    public GameObject storyPanel;
    public PlayerController playerController;
    public AudioSource paperSound;

    public TMP_Text documentTitle;
    public TMP_Text documentBody;
    public TMP_Text documentHint;

    private bool documentOpen = false;
    public bool IsDocumentOpen => documentOpen;

    private float previousTimeScale = 1f;
    private bool storyPanelWasVisible = false;

    private void Start()
    {
        if (documentPanel != null)
            documentPanel.SetActive(false);
    }

    private void Update()
    {
        if (documentOpen && Input.GetKeyDown(KeyCode.Return))
            CloseDocument();
    }

    // Podrska za postojeci dokument.
    public void OpenDocument()
    {
        ShowDocument();
    }

    // Podrska za dokumente s vlastitim tekstom.
    public void OpenDocument(
        string title,
        string body,
        string hint)
    {
        if (documentOpen || documentPanel == null)
            return;

        if (documentTitle != null)
            documentTitle.text = title;

        if (documentBody != null)
            documentBody.text = body;

        if (documentHint != null)
            documentHint.text = hint;

        ShowDocument();
    }

    private void ShowDocument()
    {
        if (documentPanel == null || documentOpen)
            return;

        previousTimeScale = Time.timeScale;
        documentOpen = true;

        // Sakrij StoryPanel dok je dokument otvoren.
        storyPanelWasVisible =
            storyPanel != null && storyPanel.activeSelf;

        if (storyPanel != null)
            storyPanel.SetActive(false);

        documentPanel.SetActive(true);
        if (paperSound != null)
            paperSound.Play();
        Time.timeScale = 0f;

        if (playerController != null)
            playerController.controlsEnabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseDocument()
    {
        if (!documentOpen)
            return;

        documentOpen = false;

        if (documentPanel != null)
            documentPanel.SetActive(false);

        Time.timeScale = previousTimeScale;

        // Vrati StoryPanel samo ako je bio vidljiv.
        if (storyPanel != null && storyPanelWasVisible)
            storyPanel.SetActive(true);

        if (playerController != null)
            playerController.controlsEnabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        if (documentOpen)
            CloseDocument();
    }
}
