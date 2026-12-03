using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleUI : MonoBehaviour
{
    [SerializeField] private RunManager runManager;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private PlayerInput playerInput;

    [SerializeField] private TMP_Text energyText;
    [SerializeField] private TMP_Text drawPileText;
    [SerializeField] private TMP_Text discardPileText;
    [SerializeField] private TMP_Text turnStateText;
    [SerializeField] private Button endTurnButton;

    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button continueButton;

    private void Awake(){
        endTurnButton.onClick.AddListener(HandleEndTurnClicked);
        continueButton.onClick.AddListener(HandleContinueClicked);
    }

    private void OnEnable(){
        battleManager.OnEnergyChanged += UpdateEnergy;
        battleManager.OnBattleStateChanged += UpdateBattleState;
        deckManager.OnHandChanged += UpdateDeckCounts;
    }

    private void OnDisable(){
        battleManager.OnEnergyChanged -= UpdateEnergy;
        battleManager.OnBattleStateChanged -= UpdateBattleState;
        deckManager.OnHandChanged -= UpdateDeckCounts;
    }

    private void Start(){
        UpdateEnergy();
        UpdateBattleState();
        UpdateDeckCounts();
    }

    private void HandleEndTurnClicked(){
        AudioManager.Instance?.PlayUiClick();
        playerInput.ClearSelection();
        battleManager.EndPlayerTurn();
    }

    private void HandleContinueClicked(){
        AudioManager.Instance?.PlayUiConfirm();
        resultPanel.SetActive(false);
        bool isVictory = battleManager.State == BattleState.Victory;
        runManager.HandleBattleFinished(isVictory, battleManager.Player.CurrentHP);
    }

    private void UpdateEnergy(){
        energyText.text = $"{battleManager.CurrentEnergy}";
    }

    private void UpdateDeckCounts(){
        drawPileText.text = $"{deckManager.DrawPile.Count}";
        discardPileText.text = $"{deckManager.DiscardPile.Count}";
    }

    private void UpdateBattleState(){
        switch (battleManager.State){
            case BattleState.Inactive:
                turnStateText.text = "";
                endTurnButton.interactable = false;
                resultPanel.SetActive(false);
                break;
            case BattleState.PlayerTurn:
                turnStateText.text = "PLAYER TURN";
                endTurnButton.interactable = true;
                resultPanel.SetActive(false);
                break;

            case BattleState.EnemyTurn:
                turnStateText.text = "ENEMY TURN";
                endTurnButton.interactable = false;
                resultPanel.SetActive(false);
                break;

            case BattleState.Victory:
                turnStateText.text = "VICTORY";
                endTurnButton.interactable = false;
                resultPanel.SetActive(true);
                resultText.text = "VICTORY";
                break;

            case BattleState.Defeat:
                turnStateText.text = "DEFEAT";
                endTurnButton.interactable = false;
                resultPanel.SetActive(true);
                resultText.text = "DEFEAT";
                break;
        }
    }
}