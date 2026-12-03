
using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public GameManager gameManager;

    private bool playerNearby = false;
    private string lastMessage = "";

    void Update()
    {
        if (gameManager == null ||
            !gameManager.gameStarted ||
            gameManager.gameEnded ||
            !playerNearby)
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

        // Provjera svih uvjeta za izlazak.
        if (gameManager.ComputerChecked &&
            PuzzleKeypad.puzzleSolved &&
            KeycardInteraction.hasKeycard &&
            TerminalUse.terminalActivated)
        {
            ClearExitMessage();

            Debug.Log("Emergency exit reached - Game completed!");

            gameManager.Escape();
        }
        else
        {
            ClearExitMessage();

            gameManager.DoorLocked();
        }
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

    private void ClearExitMessage()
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
            gameManager.gameEnded)
        {
            return;
        }

        playerNearby = true;

        Debug.Log("Player reached the emergency exit.");

        if (TerminalUse.terminalActivated)
        {
            ShowMessage(
                "<color=#88DD99><b>EMERGENCY EXIT</b></color>\n\n" +
                "<size=85%>[ E ] ESCAPE THE BUILDING</size>"
            );
        }
        else
        {
            ShowMessage(
                "<color=#FFCC66><b>EXIT LOCKED</b></color>\n\n" +
                "Activate the Security Terminal first."
            );
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            ClearExitMessage();
        }
    }

    private void OnDisable()
    {
        playerNearby = false;

        ClearExitMessage();
    }
}
