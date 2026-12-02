using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUI : MonoBehaviour
{
    [SerializeField] private RunManager runManager;
    [SerializeField] private GameObject mapPanel;
    [SerializeField] private Button level1Button;
    [SerializeField] private TMP_Text level1Text;
    [SerializeField] private Button level2Button;
    [SerializeField] private TMP_Text level2Text;

    private void Awake(){
        level1Button.onClick.AddListener(HandleLevelClicked);
        level2Button.onClick.AddListener(HandleLevelClicked);
    }

    public void ShowMap(){
        mapPanel.SetActive(true);

        int stageIndex = runManager.CurrentStageIndex;

        level1Text.text = stageIndex == 0 ? runManager.Stages[0].stageName : $"{runManager.Stages[0].stageName} (Cleared)";
        level1Button.interactable = stageIndex == 0;

        level2Text.text = stageIndex == 1 ? runManager.Stages[1].stageName : $"{runManager.Stages[1].stageName} (Locked)";
        level2Button.interactable = stageIndex == 1;
    }

    private void HandleLevelClicked(){
        mapPanel.SetActive(false);
        runManager.StartCurrentStage();
    }
}