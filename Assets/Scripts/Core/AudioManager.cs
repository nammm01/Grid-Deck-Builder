using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Volume")]
    [Range(0f, 1f)] [SerializeField] private float bgmVolume = 0.35f;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.85f;

    [Header("BGM")]
    [SerializeField] private AudioClip bgmClip;

    [Header("UI & Card SFX")]
    [SerializeField] private AudioClip uiClickClip;
    [SerializeField] private AudioClip uiConfirmClip;
    [SerializeField] private AudioClip cardSelectClip;
    [SerializeField] private AudioClip cardPlayClip;
    [SerializeField] private AudioClip cardDrawClip;
    [SerializeField] private AudioClip cardShuffleClip;

    [Header("Combat SFX")]
    [SerializeField] private AudioClip moveStepClip;
    [SerializeField] private AudioClip attackStrikeClip;
    [SerializeField] private AudioClip attackEnemyClip;
    [SerializeField] private AudioClip shieldDefendClip;
    [SerializeField] private AudioClip attackShoveClip;
    [SerializeField] private AudioClip entityDeathClip;
    [SerializeField] private AudioClip rewardLootClip;

    private const string BgmPrefKey = "Audio_BGM_Enabled";
    private const string SfxPrefKey = "Audio_SFX_Enabled";

    public bool IsBgmEnabled { get; private set; }
    public bool IsSfxEnabled { get; private set; }

    public event Action OnAudioStateChanged;

    private void Awake(){
        if (Instance != null && Instance != this){
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        EnsureSources();
        IsBgmEnabled = PlayerPrefs.GetInt(BgmPrefKey, 1) == 1;
        IsSfxEnabled = PlayerPrefs.GetInt(SfxPrefKey, 1) == 1;

        ApplyAudioState();
        StartBgmIfReady();
    }

    private void EnsureSources(){
        if (bgmSource == null){
            bgmSource = gameObject.AddComponent<AudioSource>();
        }
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;

        if (sfxSource == null){
            sfxSource = gameObject.AddComponent<AudioSource>();
        }
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
    }

    private void StartBgmIfReady(){
        if (bgmClip == null) return;

        if (bgmSource.clip != bgmClip){
            bgmSource.clip = bgmClip;
        }
        if (IsBgmEnabled && !bgmSource.isPlaying){
            bgmSource.Play();
        }
    }

    public void ToggleBgm(){
        SetBgmEnabled(!IsBgmEnabled);
    }

    public void ToggleSfx(){
        SetSfxEnabled(!IsSfxEnabled);
    }

    public void SetBgmEnabled(bool enabled){
        IsBgmEnabled = enabled;
        PlayerPrefs.SetInt(BgmPrefKey, enabled ? 1 : 0);
        PlayerPrefs.Save();

        ApplyAudioState();
        if (enabled){
            StartBgmIfReady();
        }
        OnAudioStateChanged?.Invoke();
    }

    public void SetSfxEnabled(bool enabled){
        IsSfxEnabled = enabled;
        PlayerPrefs.SetInt(SfxPrefKey, enabled ? 1 : 0);
        PlayerPrefs.Save();

        ApplyAudioState();
        if (enabled){
            PlayUiClick();
        }
        OnAudioStateChanged?.Invoke();
    }

    private void ApplyAudioState(){
        if (bgmSource != null){
            bgmSource.volume = bgmVolume;
            bgmSource.mute = !IsBgmEnabled;
        }
        if (sfxSource != null){
            sfxSource.volume = sfxVolume;
            sfxSource.mute = !IsSfxEnabled;
        }
    }

    public void PlayUiClick() => PlaySfx(uiClickClip, 0.96f, 1.04f);
    public void PlayUiConfirm() => PlaySfx(uiConfirmClip, 0.97f, 1.03f);
    public void PlayCardSelect() => PlaySfx(cardSelectClip, 0.95f, 1.05f);
    public void PlayCardPlay() => PlaySfx(cardPlayClip, 0.96f, 1.04f);
    public void PlayCardDraw() => PlaySfx(cardDrawClip, 0.96f, 1.04f);
    public void PlayCardShuffle() => PlaySfx(cardShuffleClip, 1f, 1f);
    public void PlayMoveStep() => PlaySfx(moveStepClip, 0.92f, 1.08f);
    public void PlayAttackStrike() => PlaySfx(attackStrikeClip, 0.94f, 1.06f);
    public void PlayAttackEnemy() => PlaySfx(attackEnemyClip, 0.92f, 1.05f);
    public void PlayShieldDefend() => PlaySfx(shieldDefendClip, 0.96f, 1.04f);
    public void PlayAttackShove() => PlaySfx(attackShoveClip, 0.94f, 1.06f);
    public void PlayEntityDeath() => PlaySfx(entityDeathClip, 0.94f, 1.02f);
    public void PlayRewardLoot() => PlaySfx(rewardLootClip, 0.98f, 1.04f);

    private void PlaySfx(AudioClip clip, float minPitch, float maxPitch){
        if (!IsSfxEnabled || clip == null || sfxSource == null) return;

        sfxSource.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
        sfxSource.PlayOneShot(clip, sfxVolume);
    }
}
