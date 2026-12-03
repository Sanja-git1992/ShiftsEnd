
using UnityEngine;

public class PuzzleKeypad : MonoBehaviour
{
    public GameManager gameManager;

    public static bool puzzleSolved = false;

    private bool playerNear = false;
    private bool keypadVisible = false;

    private string enteredCode = "";
    private string lastMessage = "";

    void Update()
    {
        if (gameManager == null)
            return;

        if (gameManager.IsGameplayBlocked ||
            !playerNear || puzzleSolved)
        {
            ClearKeypadMessage();
            keypadVisible = false;
            return;
        }

        if (!keypadVisible)
        {
            ShowCurrentStatus();
            keypadVisible = true;
        }

        if (!gameManager.ComputerChecked ||
            gameManager.cluesFound < 3)
            return;

        for (int i = 0; i <= 9; i++)
        {
            if (Input.GetKeyDown(
                (KeyCode)((int)KeyCode.Alpha0 + i)) ||
                Input.GetKeyDown(
                (KeyCode)((int)KeyCode.Keypad0 + i)))
            {
                AddDigit(i.ToString());
            }
        }

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            enteredCode = "";
            ShowKeypad();
        }

        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            CheckCode();
        }
    }

    void ShowCurrentStatus()
    {
        if (!gameManager.ComputerChecked)
        {
            ShowMessage(
                "<color=#FFCC66><b>KEYPAD LOCKED</b></color>\n" +
                "Verify your identity first.");

            return;
        }

        if (gameManager.cluesFound < 3)
        {
            ShowMessage(
                "<color=#FFCC66><b>KEYPAD LOCKED</b></color>\n" +
                "Security digits found: " +
                gameManager.cluesFound + " / 3");

            return;
        }

        ShowKeypad();
    }

    void AddDigit(string digit)
    {
        if (enteredCode.Length >= 3)
            return;

        enteredCode += digit;

        ShowKeypad();
    }

    void ShowKeypad()
    {
        string displayCode = "";

        for (int i = 0; i < 3; i++)
        {
            if (i < enteredCode.Length)
                displayCode += enteredCode[i] + "   ";
            else
                displayCode += "_   ";
        }

        ShowMessage(
            "<b>SECURITY KEYPAD</b>\n" +
            "<size=75%>ENTER ACCESS CODE</size>\n\n" +
            "<size=140%><b>" +
            displayCode +
            "</b></size>\n\n" +
            "<size=70%>[ ENTER ] CONFIRM    " +
            "[ BACKSPACE ] CLEAR</size>");
    }

    void CheckCode()
    {
        if (enteredCode.Length != 3)
        {
            ShowMessage(
                "<color=#FFCC66>INCOMPLETE CODE</color>\n" +
                "Enter all three digits.");

            return;
        }

        if (enteredCode == "729")
        {
            puzzleSolved = true;
            enteredCode = "";
            keypadVisible = false;

            ClearKeypadMessage();

            gameManager.KeypadSolved();

            Debug.Log(
                "Security keypad successfully unlocked.");
        }
        else
        {
            enteredCode = "";

            ShowMessage(
                "<color=#FF5555><b>ACCESS DENIED</b></color>\n" +
                "Incorrect security code.\n\n" +
                "_   _   _\n\n" +
                "<size=75%>Enter the code again.</size>");
        }
    }

    void ShowMessage(string text)
    {
        if (gameManager == null ||
            gameManager.messageText == null)
            return;

        lastMessage = text;

        gameManager.messageText.text = text;

        gameManager.messageText.gameObject.SetActive(true);
    }

    void ClearKeypadMessage()
    {
        if (gameManager == null ||
            gameManager.messageText == null)
            return;

        if (gameManager.messageText.text == lastMessage)
        {
            gameManager.ClearMessage();
        }

        lastMessage = "";
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNear = true;
        keypadVisible = false;
        enteredCode = "";
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNear = false;
        keypadVisible = false;
        enteredCode = "";

        ClearKeypadMessage();
    }
}
