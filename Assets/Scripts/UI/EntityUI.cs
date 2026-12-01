using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EntityUI : MonoBehaviour
{
    [SerializeField] private Entity targetEntity;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private GameObject shieldBadge;
    [SerializeField] private TMP_Text shieldText;

    private void OnEnable(){
        if (targetEntity != null){
            targetEntity.OnStatsChanged += RefreshUI;
            RefreshUI();
        }
    }

    private void OnDisable(){
        if (targetEntity != null){
            targetEntity.OnStatsChanged -= RefreshUI;
        }
    }

    private void RefreshUI(){
        hpSlider.maxValue = targetEntity.MaxHP;
        hpSlider.value = targetEntity.CurrentHP;
        hpText.text = $"{targetEntity.CurrentHP}/{targetEntity.MaxHP}";

        bool hasShield = targetEntity.CurrentShield > 0;
        shieldBadge.SetActive(hasShield);
        if (hasShield){
            shieldText.text = targetEntity.CurrentShield.ToString();
        }
    }
}