using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
    [SerializeField] private Button cardButton;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Image artworkImage;
    [SerializeField] private GameObject selectedHighlight;

    private CardInstance boundCard;
    private Action<CardInstance> onClickCallback;

    private void Awake(){
        cardButton.onClick.AddListener(HandleClick);
    }

    public void Setup(CardInstance card, bool isSelected, bool canAfford, Action<CardInstance> onClick){
        boundCard = card;
        onClickCallback = onClick;

        titleText.text = card.Title;
        costText.text = card.Cost.ToString();
        descriptionText.text = card.Description;

        if (artworkImage != null){
            artworkImage.sprite = card.Artwork;
            artworkImage.enabled = card.Artwork != null;
        }

        if (selectedHighlight != null){
            selectedHighlight.SetActive(isSelected);
        }

        cardButton.interactable = canAfford;
    }

    private void HandleClick(){
        onClickCallback?.Invoke(boundCard);
    }
}