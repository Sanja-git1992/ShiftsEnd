using UnityEngine;

[DefaultExecutionOrder(110)]
public class MissingAccessCard : MonoBehaviour
{
    [Header("Progress")]
    public OfficeBuildingManager officeManager;

    [Header("Player")]
    public PlayerController playerController;

    [Header("UI")]
    public GameObject documentPanel;
    public GameObject terminalPanel;
    public GameObject introPanel;

    [Header("Card")]
    public GameObject cardModel;

    private bool playerNear;
    private bool collected;
    private float messageUntil;

    private bool CanCollect()
    {
        return playerNear &&
               !collected &&
               officeManager.childcarePuzzleSolved &&
               playerController.controlsEnabled &&
               !documentPanel.activeSelf &&
               !terminalPanel.activeSelf &&
               !introPanel.activeSelf;
    }

    private void Update()
    {
        if (CanCollect() &&
            Input.GetKeyDown(KeyCode.F))
        {
            collected = true;

            officeManager.CollectAccessCard();

            cardModel.SetActive(false);

            messageUntil = Time.unscaledTime + 4f;

            Debug.Log("Access card collected.");
        }
    }

    private void LateUpdate()
    {
        if (collected)
        {
            if (Time.unscaledTime < messageUntil &&
                playerController.controlsEnabled &&
                !documentPanel.activeSelf &&
                !terminalPanel.activeSelf &&
                !introPanel.activeSelf)
            {
                officeManager.interactionText.enabled = true;

                officeManager.interactionText.text =
                    "<color=#66DD88>ACCESS CARD COLLECTED</color>\n" +
                    "Investigate the administration office.";
            }

            return;
        }

        if (CanCollect())
        {
            officeManager.interactionText.enabled = true;

            officeManager.interactionText.text =
                "[ F ] COLLECT ACCESS CARD";
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNear = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNear = false;
    }
}