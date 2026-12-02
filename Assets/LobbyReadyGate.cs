using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyReadyGate : MonoBehaviour
{
    [Header("Countdown")]
    [SerializeField, Min(0)] private int countdownSeconds = 10;
    [SerializeField] private TMP_Text countdownNumber;

    [Header("Buttons enabled after countdown")]
    [SerializeField] private Button[] buttonsToEnable;
    [SerializeField] private Transform roomListParent;

    private bool buttonsUnlocked;

    private void Awake()
    {
        SetButtonsInteractable(false);
        SetRoomButtonsInteractable(false);
    }

    private void Update()
    {
        // Room items are created at runtime, so keep newly created entries locked too.
        if (!buttonsUnlocked)
            SetRoomButtonsInteractable(false);
    }

    private IEnumerator Start()
    {
        for (int remaining = countdownSeconds; remaining > 0; remaining--)
        {
            SetCountdownText(remaining.ToString());
            yield return new WaitForSecondsRealtime(1f);
        }

        SetCountdownText("Ready");
        buttonsUnlocked = true;
        SetButtonsInteractable(true);
        SetRoomButtonsInteractable(true);
    }

    private void SetButtonsInteractable(bool interactable)
    {
        if (buttonsToEnable == null)
            return;

        foreach (Button button in buttonsToEnable)
        {
            if (button != null)
                button.interactable = interactable;
        }
    }

    private void SetRoomButtonsInteractable(bool interactable)
    {
        if (roomListParent == null)
            return;

        foreach (Button button in roomListParent.GetComponentsInChildren<Button>(true))
            button.interactable = interactable;
    }

    private void SetCountdownText(string value)
    {
        if (countdownNumber != null)
            countdownNumber.text = value;
    }
}
