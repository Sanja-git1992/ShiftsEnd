using UnityEngine;
using TMPro;

public class OfficeTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float durationMinutes = 30f;

    [Header("UI")]
    public TMP_Text timerText;
    public GameObject introPanel;
    public GameObject documentPanel;
    public GameObject terminalPanel;

    private float remainingTime;
    private bool timerStarted = false;

    private void Start()
    {
        remainingTime = durationMinutes * 60f;
        UpdateTimerText();
    }

    private void Update()
    {
        if (!timerStarted)
        {
            if (introPanel != null && introPanel.activeSelf)
                return;

            timerStarted = true;
        }

        if (documentPanel != null && documentPanel.activeSelf)
            return;

        if (terminalPanel != null && terminalPanel.activeSelf)
            return;

        if (remainingTime > 0f)
        {
            remainingTime -= Time.deltaTime;
            remainingTime = Mathf.Max(0f, remainingTime);

            UpdateTimerText();
        }
    }

    private void UpdateTimerText()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);

        timerText.text =
            "TIME LEFT\n" +
            string.Format("{0:00}:{1:00}", minutes, seconds);

        if (remainingTime <= 60f)
        {
            timerText.color = Color.red;
        }
        else
        {
            timerText.color = Color.white;
        }

        if (remainingTime <= 0f)
        {
            timerText.text = "TIME EXPIRED";
        }
    }
}