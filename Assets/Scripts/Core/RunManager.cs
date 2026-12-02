using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunManager : MonoBehaviour
{
    [SerializeField] private List<CardData> starterDeck = new List<CardData>();
    [SerializeField] private List<StageData> stages = new List<StageData>();

    [SerializeField] private Entity playerEntity;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private LevelUI levelUI;
    [SerializeField] private LootUI lootUI;
    [SerializeField] private SummaryUI summaryUI;

    public List<CardInstance> MasterDeck { get; private set; } = new List<CardInstance>();
    public int CurrentPlayerHP { get; private set; }
    public int CurrentStageIndex { get; private set; }
    public int TotalTurns { get; private set; }
    public int TotalCardsPlayed { get; private set; }
    public IReadOnlyList<StageData> Stages => stages;

    private void Awake(){
        MasterDeck.Clear();
        foreach (CardData data in starterDeck){
            MasterDeck.Add(new CardInstance(data));
        }

        CurrentPlayerHP = playerEntity.MaxHP;
        CurrentStageIndex = 0;
        TotalTurns = 0;
        TotalCardsPlayed = 0;
    }

    private void OnEnable(){
        battleManager.OnTurnStarted += HandleTurnStarted;
        battleManager.OnCardPlayed += HandleCardPlayed;
    }

    private void OnDisable(){
        battleManager.OnTurnStarted -= HandleTurnStarted;
        battleManager.OnCardPlayed -= HandleCardPlayed;
    }

    private void Start(){
        levelUI.ShowMap();
    }

    private void HandleTurnStarted(){
        TotalTurns++;
    }

    private void HandleCardPlayed(){
        TotalCardsPlayed++;
    }

    public void StartCurrentStage(){
        if (CurrentStageIndex >= stages.Count) return;

        battleManager.StartStage(stages[CurrentStageIndex], CurrentPlayerHP, MasterDeck);
    }

    public void HandleBattleFinished(bool isVictory, int remainingPlayerHP){
        if (!isVictory){
            summaryUI.ShowSummary(false);
            return;
        }

        CurrentPlayerHP = remainingPlayerHP;
        CurrentStageIndex++;

        if (CurrentStageIndex < stages.Count){
            lootUI.ShowLoot();
        }
        else{
            summaryUI.ShowSummary(true);
        }
    }

    public void AddCardToDeck(CardInstance newCard){
        MasterDeck.Add(newCard);
    }

    public void ProceedToMap(){
        levelUI.ShowMap();
    }

    public void RestartRun(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}