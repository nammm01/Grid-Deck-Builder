using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum AudioChannel
{
    BGM,
    SFX
}

public class AudioToggleButton : MonoBehaviour
{
    [SerializeField] private AudioChannel channel;
    [SerializeField] private Button button;
    [SerializeField] private Image targetImage;
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private Color onColor;
    [SerializeField] private Color offColor;
    [SerializeField] private TMP_Text labelText;

    private void Awake(){
        if (button == null){
            button = GetComponent<Button>();
        }
        if (targetImage == null){
            targetImage = GetComponent<Image>();
        }
        if (button != null){
            button.onClick.AddListener(HandleClicked);
        }
    }

    private void OnEnable(){
        if (AudioManager.Instance != null){
            AudioManager.Instance.OnAudioStateChanged += RefreshVisual;
        }
        RefreshVisual();
    }

    private void OnDisable(){
        if (AudioManager.Instance != null){
            AudioManager.Instance.OnAudioStateChanged -= RefreshVisual;
        }
    }

    private void Start(){
        if (AudioManager.Instance != null){
            AudioManager.Instance.OnAudioStateChanged -= RefreshVisual;
            AudioManager.Instance.OnAudioStateChanged += RefreshVisual;
        }
        RefreshVisual();
    }

    private void HandleClicked(){
        if (AudioManager.Instance == null) return;

        if (channel == AudioChannel.BGM){
            AudioManager.Instance.ToggleBgm();
            AudioManager.Instance.PlayUiClick();
        }
        else{
            AudioManager.Instance.ToggleSfx();
        }
    }

    private void RefreshVisual(){
        if (AudioManager.Instance == null) return;

        bool isOn = channel == AudioChannel.BGM
            ? AudioManager.Instance.IsBgmEnabled
            : AudioManager.Instance.IsSfxEnabled;

        if (targetImage != null){
            targetImage.sprite = isOn ? onSprite : offSprite;
        }

        if (labelText != null){
            labelText.color = isOn ? onColor : offColor;
        }
    }
}
