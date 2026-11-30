using System;
using UnityEngine;

[Serializable]
public class CardInstance
{
    [SerializeField] private CardData data;
    [SerializeField] private bool isUpgraded;

    public CardData Data => data;
    public bool IsUpgraded => isUpgraded;

    public string Title => isUpgraded ? $"{data.cardName}+" : data.cardName;
    public Sprite Artwork => data.artwork;
    public CardEffectType EffectType => data.effectType;
    public CardTargetType TargetType => data.targetType;
    public int Range => data.range;
    public int Cost => data.GetCost(isUpgraded);
    public int Value => data.GetValue(isUpgraded);
    public int SecondaryValue => data.GetSecondaryValue(isUpgraded);
    public string Description => data.GetDescription(isUpgraded);

    public CardInstance(CardData cardData, bool upgraded = false){
        data = cardData;
        isUpgraded = upgraded;
    }

    public CardInstance(CardInstance source){
        data = source.data;
        isUpgraded = source.isUpgraded;
    }

    public void Upgrade(){
        isUpgraded = true;
    }
}