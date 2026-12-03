
using UnityEngine;

public class KeycardInteraction : MonoBehaviour
{
    public static bool hasKeycard = false;

    public GameManager gameManager;

    private bool playerNear = false;
    private string lastMessage = "";

    void Update()
    {
        if (gameManager == null ||
            !gameManager.gameStarted ||
            gameManager.gameEnded ||
            !playerNear ||
            hasKeycard)
        {
            return;
        }

        if (gameManager.storyPanel != null &&
            gameManager.storyPanel.activeSelf)
        {
            return;
        }

        if (!Input.GetKeyDown(KeyCode.E))
        {
            return;
        }

        // Kartica je zakljucana dok se ne rijesi keypad.
        if (!PuzzleKeypad.puzzleSolved)
        {
            ShowMessage(
                "<color=#FFCC66><b>ACCESS CARD LOCKED</b></color>\n\n" +
                "Unlock the Security Keypad first."
            );

            return;
        }

        // Igrac preuzima pristupnu karticu.
        hasKeycard = true;

        ClearCardMessage();

        Debug.Log("Security access card collected.");

        gameManager.AccessCardCollected();

        // Kartica nestaje nakon preuzimanja.
        gameObject.SetActive(false);
    }

    private void ShowMessage(string text)
    {
        if (gameManager == null ||
            gameManager.messageText == null)
        {
            return;
        }

        lastMessage = text;

        gameManager.messageText.text = text;
        gameManager.messageText.gameObject.SetActive(true);
    }

    private void ClearCardMessage()
    {
        if (gameManager == null ||
            gameManager.messageText == null)
        {
            return;
        }

        if (gameManager.messageText.text == lastMessage)
        {
            gameManager.ClearMessage();
        }

        lastMessage = "";
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") ||
            gameManager == null ||
            !gameManager.gameStarted ||
            gameManager.gameEnded ||
            hasKeycard)
        {
            return;
        }

        playerNear = true;

        if (!PuzzleKeypad.puzzleSolved)
        {
            ShowMessage(
                "<color=#FFCC66><b>ACCESS CARD LOCKED</b></color>\n\n" +
                "Unlock the Security Keypad first."
            );
        }
        else
        {
            ShowMessage(
                "<b>SECURITY ACCESS CARD</b>\n\n" +
                "<size=85%>[ E ] COLLECT ACCESS CARD</size>"
            );
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;

            ClearCardMessage();
        }
    }

    private void OnDisable()
    {
        playerNear = false;

        ClearCardMessage();
    }
}
