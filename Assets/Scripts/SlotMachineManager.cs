using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SlotMachineManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ReelController[] reels;
    [SerializeField] private SymbolData[] allSymbols;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GameObject startAgainButton;

    [Header("Economy Settings")]
    [SerializeField] private int startingCredits = 200;
    [SerializeField] private int[] betOptions = { 10, 50, 100 };

    private int currentCredits;
    private int currentBetIndex;
    private bool roundInProgress;

    private void Start()
    {
        currentCredits = startingCredits;
        uiManager.UpdateCredits(currentCredits);
        SetBet(0);
        startAgainButton.SetActive(false);
    }

    public void SetBet(int index)
    {
        if (roundInProgress) return;

        currentBetIndex = index;
        uiManager.UpdateBet(betOptions[index]);
        uiManager.ShowMessage($"Bet: {betOptions[index]}");
    }

    public void ChangeBet(int direction)
    {
        SetBet((currentBetIndex + direction + betOptions.Length) % betOptions.Length);
    }

    public void SpinLeverPressed()
    {
        if (roundInProgress) return;

        int bet = betOptions[currentBetIndex];
        if (currentCredits < bet)
        {
            uiManager.ShowMessage("Not enough credits!");
            return;
        }

        currentCredits -= bet;
        uiManager.UpdateCredits(currentCredits);
        uiManager.ShowMessage("Good Luck!");

        StartCoroutine(ExecuteSpinRoutine(bet));
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator ExecuteSpinRoutine(int betAmount)
    {
        roundInProgress = true;

        SymbolData[] results = new SymbolData[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            reels[i].StartSpin();
            results[i] = allSymbols[Random.Range(0, allSymbols.Length)];
        }

       
        for (int i = 0; i < reels.Length; i++)
        {
            yield return StartCoroutine(reels[i].StopAtSymbol(results[i].symbolType, 0.6f));
        }

        EvaluateOutcome(results, betAmount);
        roundInProgress = false;

        if (currentCredits < Mathf.Min(betOptions))
        {
            uiManager.ShowMessage("Out of credits!");
            startAgainButton.SetActive(true);
        }
    }

    private void EvaluateOutcome(SymbolData[] results, int betAmount)
    {
        for (int i = 1; i < results.Length; i++)
        {
            if (results[i].symbolType != results[0].symbolType)
            {
                uiManager.ShowMessage("Try Again!");
                return;
            }
        }

        int payout = betAmount * results[0].payoutMultiplier;
        currentCredits += payout;
        uiManager.UpdateCredits(currentCredits);
        uiManager.ShowWinPopup(payout);
    }
}