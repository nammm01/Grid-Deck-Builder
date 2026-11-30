using UnityEngine;

public enum CardEffectType{
    Strike,
    Defend,
    Shove
}

public enum CardTargetType{
    Self,
    Enemy
}

[CreateAssetMenu(fileName = "NewCard", menuName = "My Data/Card Data")]
public class CardData : ScriptableObject
{
    [Header("identity")]
    public string cardName;
    public Sprite artwork;
    public CardEffectType effectType = CardEffectType.Strike;
    public CardTargetType targetType = CardTargetType.Enemy;

    [Header("stats")]
    public int energyCost;
    public int range;
    public int value;
    public int secondaryValue;
    [TextArea(2, 3)] public string descriptionTemplate;

    [Header("Upgraded (+) Stats")]
    public int upgradedEnergyCost;
    public int upgradedValue;
    public int upgradedSecondaryValue;

    public int GetCost(bool isUpgraded) => isUpgraded ? upgradedEnergyCost : energyCost;
    public int GetValue(bool isUpgraded) => isUpgraded ? upgradedValue : value;
    public int GetSecondaryValue(bool isUpgraded) => isUpgraded ? upgradedSecondaryValue : secondaryValue;

    public string GetDescription(bool isUpgraded){
        return string.Format(descriptionTemplate, GetValue(isUpgraded), GetSecondaryValue(isUpgraded));
    }
}