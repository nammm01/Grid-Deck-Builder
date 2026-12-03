using System;
using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    [SerializeField] private List<CardData> starterDeck = new List<CardData>();

    public List<CardInstance> DrawPile { get; private set; } = new List<CardInstance>();
    public List<CardInstance> Hand { get; private set; } = new List<CardInstance>();
    public List<CardInstance> DiscardPile { get; private set; } = new List<CardInstance>();

    public event Action OnHandChanged;

    private void Awake(){
        if (DrawPile.Count == 0 && Hand.Count == 0 && starterDeck.Count > 0){
            List<CardInstance> testInstances = new List<CardInstance>();
            foreach (CardData data in starterDeck){
                testInstances.Add(new CardInstance(data));
            }
            InitializeDeck(testInstances);
        }
    }

    public void InitializeDeck(List<CardInstance> masterDeck){
        DrawPile.Clear();
        Hand.Clear();
        DiscardPile.Clear();

        foreach (CardInstance card in masterDeck){
            DrawPile.Add(new CardInstance(card));
        }

        Shuffle(DrawPile);
        OnHandChanged?.Invoke();
    }

    public void DrawCards(int count){
        int drawnCount = 0;
        bool shuffled = false;

        for (int i = 0; i < count; i++){
            if (DrawPile.Count == 0){
                if (DiscardPile.Count == 0) break;

                DrawPile.AddRange(DiscardPile);
                DiscardPile.Clear();
                Shuffle(DrawPile);
                shuffled = true;
            }

            int topIndex = DrawPile.Count - 1;
            CardInstance drawn = DrawPile[topIndex];
            DrawPile.RemoveAt(topIndex);
            Hand.Add(drawn);
            drawnCount++;
        }

        if (shuffled){
            AudioManager.Instance?.PlayCardShuffle();
        }
        if (drawnCount > 0){
            AudioManager.Instance?.PlayCardDraw();
        }

        OnHandChanged?.Invoke();
    }

    public void DiscardCard(CardInstance card){
        if (Hand.Remove(card)){
            DiscardPile.Add(card);
            OnHandChanged?.Invoke();
        }
    }

    public void DiscardHand(){
        if (Hand.Count == 0) return;
        DiscardPile.AddRange(Hand);
        Hand.Clear();
        OnHandChanged?.Invoke();
    }

    private void Shuffle(List<CardInstance> list){
        for (int i = list.Count - 1; i > 0; i--){
            int rand = UnityEngine.Random.Range(0, i + 1);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }
}