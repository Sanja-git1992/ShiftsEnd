
using UnityEngine;

public class TerminalUse : MonoBehaviour
{
    public GameObject exitBlocker;
    public GameManager gameManager;
    public AudioSource successSound;

    public static bool terminalActivated = false;

    private bool playerNear = false;
    private string lastMessage = "";

    void Update()
    {
        if (gameManager == null ||
            !gameManager.gameStarted ||
            gameManager.gameEnded ||
            !playerNear ||
            terminalActivated)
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

        // Provjera identiteta zaposlenika.
        if (!gameManager.ComputerChecked)
        {
            ShowMessage(
                "<color=#FFCC66><b>ACCESS DENIED</b></color>\n\n" +
                "Verify your employee ID first."
            );

            return;
        }

        // Provjera pristupne kartice.
        if (!KeycardInteraction.hasKeycard)
        {
            ShowMessage(
                "<color=#FFCC66><b>ACCESS DENIED</b></color>\n\n" +
                "Security Access Card required."
            );

            return;
        }

        // Uspjesna aktivacija terminala.
        terminalActivated = true;

        ClearTerminalMessage();

        // Uklanjanje prepreke ispred izlaza.
        if (exitBlocker != null)
        {
            exitBlocker.SetActive(false);
        }

        // Prikaz zavrsnog zadatka.
        gameManager.TerminalActivated();

        // Zvuk uspjesne aktivacije.
        if (successSound != null)
        {
            successSound.Play();
        }

        Debug.Log(
            "ACCESS GRANTED - Emergency exit unlocked!"
        );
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

    private void ClearTerminalMessage()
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

        playerNear = true;

        if (terminalActivated)
        {
            return;
        }

        if (!gameManager.ComputerChecked)
        {
            ShowMessage(
                "<color=#FFCC66><b>TERMINAL LOCKED</b></color>\n\n" +
                "Employee verification required."
            );

            return;
        }

        if (!KeycardInteraction.hasKeycard)
        {
            ShowMessage(
                "<color=#FFCC66><b>TERMINAL LOCKED</b></color>\n\n" +
                "Security Access Card required."
            );

            return;
        }

        ShowMessage(
            "<b>SECURITY TERMINAL</b>\n\n" +
            "<size=85%>[ E ] ACTIVATE TERMINAL</size>"
        );
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;

            ClearTerminalMessage();
        }
    }

    private void OnDisable()
    {
        playerNear = false;

        ClearTerminalMessage();
    }
}
