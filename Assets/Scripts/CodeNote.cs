
using UnityEngine;

public class CodeNote : MonoBehaviour
{
    public GameManager gameManager;

    private bool playerNearby = false;
    private string lastMessage = "";

    private void Update()
    {
        if (gameManager == null ||
            !gameManager.gameStarted ||
            gameManager.gameEnded ||
            !playerNearby ||
            gameManager.ComputerChecked)
        {
            return;
        }

        if (gameManager.storyPanel != null &&
            gameManager.storyPanel.activeSelf)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            ClearComputerMessage();

            gameManager.ShowCode();
        }
    }

    private void ShowComputerMessage()
    {
        if (gameManager == null ||
            gameManager.messageText == null)
        {
            return;
        }

        lastMessage =
            "<b>EMPLOYEE DATABASE</b>\n\n" +
            "<size=85%>[ E ] VERIFY EMPLOYEE ID</size>";

        gameManager.messageText.text = lastMessage;

        gameManager.messageText.gameObject.SetActive(true);
    }

    private void ClearComputerMessage()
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
            gameManager.ComputerChecked)
        {
            return;
        }

        playerNearby = true;

        ShowComputerMessage();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            ClearComputerMessage();
        }
    }

    private void OnDisable()
    {
        playerNearby = false;

        ClearComputerMessage();
    }
}
