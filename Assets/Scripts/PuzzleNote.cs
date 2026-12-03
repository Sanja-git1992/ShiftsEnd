
using UnityEngine;

public class PuzzleNote : MonoBehaviour
{
    public static bool FirstClueFound = false;

    public GameManager gameManager;
    public DocumentReader documentReader;
    public GameObject interactionText;

    [Header("Clue Settings")]
    [Range(1, 3)]
    public int clueNumber = 1;

    public string documentTitle = "ARCHIVE RECORD FOUND";

    [TextArea(4, 10)]
    public string clueText = "CLUE DISCOVERED: 7";

    public string documentHint = "[ ENTER ] CONTINUE";

    private bool playerNear = false;
    private bool clueFound = false;

    private void Awake()
    {
        FirstClueFound = false;
    }

    private void Start()
    {
        if (interactionText != null)
            interactionText.SetActive(false);
    }

    private void Update()
    {
        if (gameManager == null || !playerNear)
            return;

        bool documentIsOpen =
            documentReader != null &&
            documentReader.IsDocumentOpen;

        bool canInteract =
            gameManager.gameStarted &&
            !gameManager.gameEnded &&
            !documentIsOpen;

        if (interactionText != null)
            interactionText.SetActive(canInteract);

        if (!canInteract)
            return;

        if (!Input.GetKeyDown(KeyCode.E))
            return;

        if (!gameManager.codeFound)
        {
            ShowMessage(
                "Find the first code before searching for clues."
            );
            return;
        }

        if (!clueFound &&
            gameManager.cluesFound != clueNumber - 1)
        {
            ShowMessage(
                "Complete the previous assignment first."
            );
            return;
        }

        if (documentReader == null)
        {
            Debug.LogWarning(
                "DocumentReader is missing: " + gameObject.name
            );
            return;
        }

        if (gameManager.messageText != null)
            gameManager.messageText.gameObject.SetActive(false);

        if (interactionText != null)
            interactionText.SetActive(false);

        documentReader.OpenDocument(
            documentTitle,
            clueText,
            documentHint
        );

        if (!clueFound)
        {
            clueFound = true;

            if (clueNumber == 1)
                FirstClueFound = true;

            gameManager.ClueFound();
        }
    }

    private void ShowMessage(string text)
    {
        if (gameManager.messageText == null)
            return;

        gameManager.messageText.text = text;
        gameManager.messageText.gameObject.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNear = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;

            if (interactionText != null)
                interactionText.SetActive(false);
        }
    }

    private void OnDisable()
    {
        playerNear = false;

        if (interactionText != null)
            interactionText.SetActive(false);
    }
}
