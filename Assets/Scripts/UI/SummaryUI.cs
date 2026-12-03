using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SummaryUI : MonoBehaviour
{
    [SerializeField] private RunManager runManager;
    [SerializeField] private GameObject summaryPanel;

    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text stagesClearedText;
    [SerializeField] private TMP_Text totalTurnsText;
    [SerializeField] private TMP_Text cardsPlayedText;
    [SerializeField] private TMP_Text deckSizeText;

    [SerializeField] private Button newRunButton;

    private void Awake(){
        newRunButton.onClick.AddListener(HandleNewRunClicked);
    }

    public void ShowSummary(bool isVictory){
        summaryPanel.SetActive(true);

        titleText.text = isVictory ? "RUN VICTORY!" : "RUN DEFEAT";
        stagesClearedText.text = $"Stages Cleared: {runManager.CurrentStageIndex} / {runManager.Stages.Count}";
        totalTurnsText.text = $"Total Turns: {runManager.TotalTurns}";
        cardsPlayedText.text = $"Cards Played: {runManager.TotalCardsPlayed}";
        deckSizeText.text = $"Final Deck Size: {runManager.MasterDeck.Count}";
    }

    private void HandleNewRunClicked(){
        AudioManager.Instance?.PlayUiConfirm();
        runManager.RestartRun();
    }
}