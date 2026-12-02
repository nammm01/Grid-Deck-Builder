using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunManager : MonoBehaviour
{
    [Header("Run Config")]
    [SerializeField] private List<CardData> starterDeck = new List<CardData>();
    [SerializeField] private List<StageData> stages = new List<StageData>();

    [Header("Scene References")]
    [SerializeField] private Entity playerEntity;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private LevelUI mapUI;

    public List<CardInstance> MasterDeck { get; private set; } = new List<CardInstance>();
    public int CurrentPlayerHP { get; private set; }
    public int CurrentStageIndex { get; private set; }
    public IReadOnlyList<StageData> Stages => stages;

    private void Awake(){
        MasterDeck.Clear();
        foreach (CardData data in starterDeck){
            MasterDeck.Add(new CardInstance(data));
        }

        CurrentPlayerHP = playerEntity.MaxHP;
        CurrentStageIndex = 0;
    }

    private void Start(){
        mapUI.ShowMap();
    }

    public void StartCurrentStage(){
        if (CurrentStageIndex >= stages.Count) return;

        battleManager.StartStage(stages[CurrentStageIndex], CurrentPlayerHP, MasterDeck);
    }

    public void HandleBattleFinished(bool isVictory, int remainingPlayerHP){
        if (!isVictory){
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        CurrentPlayerHP = remainingPlayerHP;
        CurrentStageIndex++;

        if (CurrentStageIndex < stages.Count){
            mapUI.ShowMap();
        }
        else{
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}