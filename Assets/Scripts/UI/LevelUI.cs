using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUI : MonoBehaviour
{
    [SerializeField] private RunManager runManager;
    [SerializeField] private GameObject lvlPanel;
    [SerializeField] private Button level1Button;
    [SerializeField] private Button level2Button;
    [SerializeField] private Button level3Button;

    private void Awake(){
        level1Button.onClick.AddListener(HandleLevelClicked);
        level2Button.onClick.AddListener(HandleLevelClicked);
        level3Button.onClick.AddListener(HandleLevelClicked);
    }

    public void ShowMap(){
        lvlPanel.SetActive(true);

        int stageIndex = runManager.CurrentStageIndex;

        level1Button.interactable = stageIndex == 0;
        level2Button.interactable = stageIndex == 1;
        level3Button.interactable = stageIndex == 2;
    }

    private void HandleLevelClicked(){
        AudioManager.Instance?.PlayUiConfirm();
        lvlPanel.SetActive(false);
        runManager.StartCurrentStage();
    }

    public void QuiApp(){
        Application.Quit();
    }
}