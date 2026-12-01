using UnityEngine;

public class HandUI : MonoBehaviour
{
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private CardUI cardPrefab;
    [SerializeField] private Transform cardContainer;

    private void OnEnable(){
        deckManager.OnHandChanged += RefreshHand;
        battleManager.OnEnergyChanged += RefreshHand;
        playerInput.OnSelectedCardChanged += HandleSelectionChanged;
    }

    private void OnDisable(){
        deckManager.OnHandChanged -= RefreshHand;
        battleManager.OnEnergyChanged -= RefreshHand;
        playerInput.OnSelectedCardChanged -= HandleSelectionChanged;
    }

    private void Start(){
        RefreshHand();
    }

    private void HandleSelectionChanged(CardInstance _){
        RefreshHand();
    }

    private void RefreshHand(){
        for (int i = cardContainer.childCount - 1; i >= 0; i--){
            Destroy(cardContainer.GetChild(i).gameObject);
        }

        foreach (CardInstance card in deckManager.Hand){
            CardUI cardObj = Instantiate(cardPrefab, cardContainer);
            bool isSelected = playerInput.SelectedCard == card;
            bool canAfford = battleManager.CurrentEnergy >= card.Cost;

            cardObj.Setup(card, isSelected, canAfford, playerInput.SelectCard);
        }
    }
}