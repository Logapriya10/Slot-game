using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("HUD Text Fields")]
    [SerializeField] private TextMeshProUGUI creditsText;
    [SerializeField] private TextMeshProUGUI betText;
    [SerializeField] private TextMeshProUGUI statusMessageText;

    [Header("Win / Refill Popup")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TextMeshProUGUI popupTitleText;

    public void UpdateCredits(int amount)
    {
        if (creditsText != null)
            creditsText.text = $"CREDITS: {amount}";
    }

    public void UpdateBet(int amount)
    {
        if (betText != null)
            betText.text = $"BET: {amount}";
    }

    public void ShowMessage(string message)
    {
        if (statusMessageText != null)
            statusMessageText.text = message;
    }

    public void ShowWinPopup(int winAmount)
    {
        ShowMessage($"YOU WON {winAmount}!");
        if (popupPanel != null)
        {
            popupPanel.SetActive(true);
            if (popupTitleText != null)
                popupTitleText.text = $"JACKPOT!\n+{winAmount} CREDITS";
        }
    }

    public void ClosePopup()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);
    }
}
