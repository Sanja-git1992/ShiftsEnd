
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // GLAVNI UI
    public TextMeshProUGUI messageText;
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI winText;
    public TextMeshProUGUI livesText;

    public GameObject loseText;
    public GameObject menuPanel;
    public GameObject introPanel;

    // INTERAKCIJSKE PORUKE
    public TextMeshProUGUI interactionText;
    public TextMeshProUGUI powerInteractionText;
    public TextMeshProUGUI batteryInteractionText;

    // STORY PANEL
    public GameObject storyPanel;
    public TextMeshProUGUI storyTitle;
    public TextMeshProUGUI storyObjective;
    public TextMeshProUGUI storyMessage;

    // WIN PANEL
    public GameObject winPanel;
    public TextMeshProUGUI winTitle;
    public TextMeshProUGUI winResult;
    public TextMeshProUGUI winStatus;

    // GAMEPLAY OBJEKTI
    public GameObject enemy;
    public Transform playerStartPosition;
    public GameObject player;
    public GameObject key;
    public GameObject exitBlocker;

    // STANJE IGRE
    public int lives = 3;
    public bool codeFound = false;
    public bool gameEnded = false;
    public bool gameStarted = false;
    public int cluesFound = 0;
    public float timer = 0f;

    private DocumentReader documentReader;
    private PlayerController playerController;

    private bool pendingStory = false;
    private bool computerChecked = false;
    private bool storyWaitingForEnter = false;
    private int storyOpenedFrame = -1;
    private int storyClosedFrame = -1;

    public bool ComputerChecked => computerChecked;

    public bool IsGameplayBlocked =>
        !gameStarted ||
        gameEnded ||
        pendingStory ||
        storyWaitingForEnter ||
        IsDocumentCurrentlyOpen() ||
        Time.frameCount == storyClosedFrame;

    void Start()
    {
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        gameStarted = false;
        gameEnded = false;

        codeFound = ReceptionProgress.DocumentRead;
        computerChecked = false;

        pendingStory = false;
        storyWaitingForEnter = false;

        documentReader =
            FindFirstObjectByType<DocumentReader>();

        if (player != null)
            playerController =
                player.GetComponent<PlayerController>();

        if (playerController == null)
            playerController =
                FindFirstObjectByType<PlayerController>();

        cluesFound = 0;
        timer = 0f;
        lives = 3;

        PuzzleKeypad.puzzleSolved = false;
        KeycardInteraction.hasKeycard = false;
        TerminalUse.terminalActivated = false;

        ClearAllMessages();

        HideText(objectiveText);
        HideText(timerText);
        HideText(livesText);
        HideText(winText);

        if (loseText != null)
            loseText.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);

        if (storyPanel != null)
            storyPanel.SetActive(false);

        if (enemy != null)
            enemy.SetActive(false);

        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (introPanel != null)
            introPanel.SetActive(
                !ReceptionProgress.DocumentRead);

        if (key != null)
            key.SetActive(true);

        if (exitBlocker != null)
            exitBlocker.SetActive(true);

        SetPlayerControls(false);

        if (ReceptionProgress.DocumentRead)
            StartGame();
    }

    void Update()
    {
        // ZAVRSENA IGRA
        if (gameEnded)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Time.timeScale = 1f;

                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().name);
            }

            return;
        }

        // POCETAK IGRE
        if (!gameStarted)
        {
            if (Input.GetKeyDown(KeyCode.Return))
                StartGame();

            if (Input.GetKeyDown(KeyCode.Escape))
                QuitGame();

            return;
        }

        // DOKUMENT JE OTVOREN
        if (IsDocumentCurrentlyOpen())
            return;

        // PRIKAZ ODGOĐENE UPUTE
        if (pendingStory)
        {
            pendingStory = false;
            ActivateStoryPanel();
            return;
        }

        // ZATVARANJE STORY PANELA
        if (storyWaitingForEnter)
        {
            if (Time.frameCount > storyOpenedFrame &&
                Input.GetKeyDown(KeyCode.Return))
            {
                CloseStoryPanel();
            }

            return;
        }

        // TIMER
        timer += Time.deltaTime;

        if (timerText != null)
        {
            timerText.text =
                "TIME: " + FormatTime(timer);
        }
    }

    void LateUpdate()
    {
        // Sprijeci preklapanje poruka s panelima.
        if (gameEnded ||
            storyWaitingForEnter ||
            pendingStory ||
            IsDocumentCurrentlyOpen())
        {
            ClearAllMessages();
        }
    }

    public void StartGame()
    {
        if (gameStarted)
            return;

        gameStarted = true;

        if (introPanel != null)
            introPanel.SetActive(false);

        if (menuPanel != null)
            menuPanel.SetActive(false);

        CloseStoryPanel();

        if (timerText != null)
        {
            timerText.text = "TIME: 00:00";
            timerText.gameObject.SetActive(true);
        }

        if (livesText != null)
        {
            livesText.text = "LIVES: " + lives;
            livesText.gameObject.SetActive(true);
        }

        ClearAllMessages();

        Time.timeScale = 1f;
        SetPlayerControls(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // POMOCNE METODE

    private void SetPlayerControls(bool enabled)
    {
        if (playerController != null)
            playerController.controlsEnabled = enabled;
    }

    private void HideText(TextMeshProUGUI text)
    {
        if (text == null)
            return;

        text.text = "";
        text.gameObject.SetActive(false);
    }

    public void ClearMessage()
    {
        HideText(messageText);
    }

    public void ClearAllMessages()
    {
        HideText(messageText);
        HideText(interactionText);
        HideText(powerInteractionText);
        HideText(batteryInteractionText);
    }

    private string FormatTime(float seconds)
    {
        int total = Mathf.FloorToInt(seconds);
        int minutes = total / 60;
        int remainingSeconds = total % 60;

        return minutes.ToString("00") + ":" +
               remainingSeconds.ToString("00");
    }

    private bool IsDocumentCurrentlyOpen()
    {
        if (documentReader == null)
            documentReader =
                FindFirstObjectByType<DocumentReader>();

        return documentReader != null &&
               documentReader.IsDocumentOpen;
    }

    // STORY PANEL

    public void ShowStoryMessage(
        string title,
        string objective,
        string message,
        float duration = 5f)
    {
        if (storyPanel == null || gameEnded)
            return;

        ClearAllMessages();

        if (storyTitle != null)
            storyTitle.text = title;

        if (storyObjective != null)
            storyObjective.text = objective;

        if (storyMessage != null)
            storyMessage.text = message;

        if (IsDocumentCurrentlyOpen())
        {
            pendingStory = true;
            return;
        }

        ActivateStoryPanel();
    }

    private void ActivateStoryPanel()
    {
        if (storyPanel == null || gameEnded)
            return;

        ClearAllMessages();

        pendingStory = false;
        storyWaitingForEnter = true;
        storyOpenedFrame = Time.frameCount;

        storyPanel.SetActive(true);

        Time.timeScale = 0f;
        SetPlayerControls(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void CloseStoryPanel()
    {
        pendingStory = false;
        storyWaitingForEnter = false;
        storyClosedFrame = Time.frameCount;

        if (storyPanel != null)
            storyPanel.SetActive(false);

        ClearAllMessages();

        if (!gameEnded && gameStarted &&
            !IsDocumentCurrentlyOpen())
        {
            Time.timeScale = 1f;
            SetPlayerControls(true);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    // EMPLOYEE DATABASE

    public void ShowCode()
    {
        if (IsGameplayBlocked || computerChecked)
            return;

        computerChecked = true;
        codeFound = true;

        ClearAllMessages();

        if (enemy != null)
            enemy.SetActive(true);

        ShowStoryMessage(
            "EMPLOYEE DATABASE",
            "OBJECTIVE 01 - ARCHIVE ROOM",
            "ACCESS GRANTED\n\n" +
            "Employee ID: 413\n" +
            "Identity verified successfully.\n\n" +
            "Go to the Archive Room.\n" +
            "Inspect the security records and " +
            "find the first digit.",
            0f);
    }

    // PRONALAZAK TRAGOVA

    public void ClueFound()
    {
        if (gameEnded || !gameStarted ||
            cluesFound >= 3)
            return;

        cluesFound++;

        if (cluesFound == 1)
        {
            ShowStoryMessage(
                "FIRST CLUE FOUND",
                "OBJECTIVE 02 - MAINTENANCE ROOM",
                "First digit: 7.\n\n" +
                "Go to the Maintenance Room.\n" +
                "Collect the battery and restore power " +
                "at the electrical cabinet.",
                0f);
        }
        else if (cluesFound == 2)
        {
            ShowStoryMessage(
                "SECOND CLUE FOUND",
                "OBJECTIVE 03 - BREAK ROOM",
                "Second digit: 2.\n\n" +
                "Search the Break Room " +
                "for the final digit.",
                0f);
        }
        else if (cluesFound == 3)
        {
            ShowStoryMessage(
                "CLUES COMPLETE",
                "OBJECTIVE 04 - SECURITY KEYPAD",
                "All three digits found.\n\n" +
                "Go to the Security Keypad " +
                "in the exit corridor.\n" +
                "Enter the digits in the correct order.",
                0f);
        }
    }

    // USPJESAN UNOS KODA

    public void KeypadSolved()
    {
        if (gameEnded || !gameStarted)
            return;

        PuzzleKeypad.puzzleSolved = true;

        ClearAllMessages();

        ShowStoryMessage(
            "CODE ACCEPTED",
            "OBJECTIVE 05 - ACCESS CARD",
            "Security code accepted.\n\n" +
            "Return to the Archive Room.\n" +
            "Locate the Security Access Card " +
            "and press E to collect it.",
            0f);
    }

    // PRIKUPLJENA KARTICA

    public void AccessCardCollected()
    {
        if (gameEnded || !gameStarted)
            return;

        ClearAllMessages();

        ShowStoryMessage(
            "ACCESS CARD FOUND",
            "OBJECTIVE 06 - SECURITY TERMINAL",
            "Security Access Card collected.\n\n" +
            "Return to the Office Room.\n" +
            "Use the Security Terminal " +
            "to unlock the emergency exit.",
            0f);
    }

    // AKTIVIRAN TERMINAL

    public void TerminalActivated()
    {
        if (gameEnded || !gameStarted)
            return;

        TerminalUse.terminalActivated = true;

        if (exitBlocker != null)
            exitBlocker.SetActive(false);

        ClearAllMessages();

        ShowStoryMessage(
            "EXIT UNLOCKED",
            "OBJECTIVE 07 - EMERGENCY EXIT",
            "The emergency exit is unlocked.\n\n" +
            "Return to the exit corridor " +
            "and press E at the door.",
            0f);
    }

    // ZAKLJUCANA VRATA

    public void DoorLocked()
    {
        if (IsGameplayBlocked)
            return;

        ShowStoryMessage(
            "ACCESS DENIED",
            "DOOR LOCKED",
            "The Emergency Exit is locked.\n\n" +
            "Solve the security code, collect the " +
            "access card and activate the terminal.",
            0f);
    }

    // GUBITAK ZIVOTA

    public void LoseLife()
    {
        if (IsGameplayBlocked)
            return;

        lives--;

        if (livesText != null)
            livesText.text = "LIVES: " + lives;

        if (lives <= 0)
        {
            GameOver();
            return;
        }

        if (player != null &&
            playerStartPosition != null)
        {
            player.transform.position =
                playerStartPosition.position;
        }

        PuzzleKeypad.puzzleSolved = false;
        KeycardInteraction.hasKeycard = false;
        TerminalUse.terminalActivated = false;

        if (key != null)
            key.SetActive(true);

        if (exitBlocker != null)
            exitBlocker.SetActive(true);

        ClearAllMessages();

        string nextTask;

        if (!computerChecked)
            nextTask = "Verify your identity.";
        else if (cluesFound < 3)
            nextTask = "Continue searching for security digits.";
        else
            nextTask = "Return to the Security Keypad.";

        ShowStoryMessage(
            "YOU WERE CAUGHT",
            "SECURITY RESET",
            "Lives remaining: " + lives + "\n\n" +
            "Previously discovered clues are retained.\n" +
            "Security access has been reset.\n\n" +
            nextTask,
            0f);
    }

    // POBJEDA

    public void Escape()
    {
        if (IsGameplayBlocked)
            return;

        gameEnded = true;

        CloseStoryPanel();
        ClearAllMessages();

        HideText(objectiveText);
        HideText(timerText);
        HideText(livesText);
        HideText(winText);

        if (loseText != null)
            loseText.SetActive(false);

        Time.timeScale = 0f;
        SetPlayerControls(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (winPanel != null)
        {
            if (winTitle != null)
                winTitle.text = "YOU ESCAPED!";

            if (winStatus != null)
                winStatus.text = "MISSION COMPLETE";

            if (winResult != null)
            {
                winResult.text =
                    "All security objectives completed.\n\n" +
                    "Completion time: " +
                    FormatTime(timer) + "\n" +
                    "Lives remaining: " +
                    lives + " / 3\n\n" +
                    "SHIFT'S END - SUCCESSFUL ESCAPE";
            }

            winPanel.SetActive(true);
        }
        else if (winText != null)
        {
            winText.text =
                "YOU ESCAPED!\n\n" +
                "Time: " + FormatTime(timer) + "\n" +
                "Lives remaining: " + lives +
                "\n\nPress R to restart";

            winText.gameObject.SetActive(true);
        }
    }

    // GAME OVER

    public void GameOver()
    {
        if (gameEnded || !gameStarted)
            return;

        gameEnded = true;

        CloseStoryPanel();
        ClearAllMessages();

        HideText(objectiveText);
        HideText(timerText);
        HideText(livesText);
        HideText(winText);

        if (winPanel != null)
            winPanel.SetActive(false);

        Time.timeScale = 0f;
        SetPlayerControls(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (loseText != null)
            loseText.SetActive(true);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
