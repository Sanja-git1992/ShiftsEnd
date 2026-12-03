
using UnityEngine;
using TMPro;

public class PowerRestoration : MonoBehaviour
{
    public GameManager gameManager;
    public DocumentReader documentReader;
    public GameObject interactionText;
    public TMP_Text messageText;

    public GameObject installedBattery;

    public bool powerRestored = false;

    private bool playerNear = false;

    private void Start()
    {
        powerRestored = false;

        if (installedBattery != null)
            installedBattery.SetActive(false);

        if (interactionText != null)
            interactionText.SetActive(false);
    }

    private void Update()
    {
        if (gameManager == null)
            return;

        bool documentOpen =
            documentReader != null &&
            documentReader.IsDocumentOpen;

        bool canInteract =
            playerNear &&
            gameManager.gameStarted &&
            !gameManager.gameEnded &&
            !documentOpen &&
            !powerRestored;

        // Uputa se prikazuje samo kada je igrac
        // blizu ormarica i moze ga koristiti.
        if (interactionText != null)
            interactionText.SetActive(canInteract);

        if (!canInteract || !Input.GetKeyDown(KeyCode.E))
            return;

        // Prvo treba provjeriti zaposlenicki ID.
        if (!gameManager.codeFound)
        {
            ShowMessage(
                "Verify your employee ID at the computer first."
            );
            return;
        }

        // Prvi trag mora biti pronaden u arhivi.
        if (!PuzzleNote.FirstClueFound)
        {
            ShowMessage(
                "Search the Archive Room before restoring power."
            );
            return;
        }

        // Bez baterije nije moguce vratiti struju.
        if (!BatteryPickup.HasBattery)
        {
            ShowMessage(
                "POWER OFFLINE. A battery is missing."
            );
            return;
        }

        // Uspjesno vracanje struje.
        powerRestored = true;

        if (installedBattery != null)
            installedBattery.SetActive(true);

        if (interactionText != null)
            interactionText.SetActive(false);

        ShowMessage(
            "POWER RESTORED. Search for the maintenance report."
        );

        Debug.Log("Power successfully restored.");
    }

    private void ShowMessage(string message)
    {
        if (messageText == null)
            return;

        messageText.text = message;
        messageText.gameObject.SetActive(true);

        // Ponovno pokretanje odbrojavanja.
        CancelInvoke(nameof(HideMessage));
        Invoke(nameof(HideMessage), 3f);
    }

    private void HideMessage()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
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
        CancelInvoke(nameof(HideMessage));

        if (interactionText != null)
            interactionText.SetActive(false);
    }
}
