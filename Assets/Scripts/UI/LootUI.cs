using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LootUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RunManager runManager;
    [SerializeField] private GameObject lootPanel;
    [SerializeField] private List<CardData> cardPool = new List<CardData>();

    [Header("Card List UI")]
    [SerializeField] private CardUI cardPrefab;
    [SerializeField] private Transform cardContainer;

    [Header("Buttons")]
    [SerializeField] private Button draftTabButton;
    [SerializeField] private Button upgradeTabButton;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button skipButton;

    private readonly List<CardInstance> draftChoices = new List<CardInstance>();
    private CardInstance selectedCard;
    private bool isUpgradeMode;

    private void Awake(){
        draftTabButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUiClick(); SwitchMode(false); });
        upgradeTabButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUiClick(); SwitchMode(true); });
        confirmButton.onClick.AddListener(HandleConfirm);
        skipButton.onClick.AddListener(HandleSkip);
    }

    public void ShowLoot(){
        GenerateDraftChoices();
        lootPanel.SetActive(true);
        SwitchMode(false);
    }

    private void GenerateDraftChoices(){
        draftChoices.Clear();
        List<CardData> poolCopy = new List<CardData>(cardPool);

        int count = Mathf.Min(3, poolCopy.Count);
        for (int i = 0; i < count; i++){
            int randIndex = Random.Range(0, poolCopy.Count);
            draftChoices.Add(new CardInstance(poolCopy[randIndex]));
            poolCopy.RemoveAt(randIndex);
        }
    }

    private void SwitchMode(bool upgradeMode){
        isUpgradeMode = upgradeMode;
        selectedCard = null;
        confirmButton.interactable = false;

        draftTabButton.interactable = isUpgradeMode;
        upgradeTabButton.interactable = !isUpgradeMode && HasUpgradableCard();

        RefreshCards();
    }

    private bool HasUpgradableCard(){
        foreach (CardInstance card in runManager.MasterDeck){
            if (!card.IsUpgraded) return true;
        }
        return false;
    }

    private void RefreshCards(){
        for (int i = cardContainer.childCount - 1; i >= 0; i--){
            Destroy(cardContainer.GetChild(i).gameObject);
        }

        List<CardInstance> displayedCards = isUpgradeMode ? GetUpgradableCards() : draftChoices;

        foreach (CardInstance card in displayedCards){
            CardUI cardObj = Instantiate(cardPrefab, cardContainer);
            cardObj.Setup(card, card == selectedCard, true, HandleCardClicked);
        }
    }

    private List<CardInstance> GetUpgradableCards(){
        List<CardInstance> list = new List<CardInstance>();
        foreach (CardInstance card in runManager.MasterDeck){
            if (!card.IsUpgraded){
                list.Add(card);
            }
        }
        return list;
    }

    private void HandleCardClicked(CardInstance card){
        AudioManager.Instance?.PlayCardSelect();
        selectedCard = (selectedCard == card) ? null : card;
        confirmButton.interactable = selectedCard != null;
        RefreshCards();
    }

    private void HandleConfirm(){
        if (selectedCard == null) return;

        AudioManager.Instance?.PlayRewardLoot();

        if (isUpgradeMode){
            selectedCard.Upgrade();
        }
        else{
            runManager.AddCardToDeck(selectedCard);
        }

        lootPanel.SetActive(false);
        runManager.ProceedToMap();
    }

    private void HandleSkip(){
        AudioManager.Instance?.PlayUiClick();
        lootPanel.SetActive(false);
        runManager.ProceedToMap();
    }
}