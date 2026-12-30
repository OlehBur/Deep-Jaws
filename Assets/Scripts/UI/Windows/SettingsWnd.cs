using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using VContainer;





public class SettingsWnd : WindowBase, ISettingsController {
    [field: SerializeField] public Toggle BloomTog { get; private set; }
    [field: SerializeField] public Toggle BlurTog { get; private set; }
    [field: SerializeField] public Toggle VignetteTog { get; private set; }
    [field: SerializeField] public Toggle ShadowCastTog { get; private set; }
    [field: SerializeField] public Toggle AutoHideUI_tog { get; private set; }
    [field: SerializeField] public Slider ShadowDistSl { get; private set; }
    [field: SerializeField] public Slider ShadowFixSl { get; private set; }
    [field: SerializeField] public Slider GameResolutSl { get; private set; }
    [field: SerializeField] public Slider MasterSlider { get; private set; }// Slider for master volume control
    [field: SerializeField] public Slider MusicSlider { get; private set; }// Slider for music volume control
    [field: SerializeField] public Slider SfxSlider { get; private set; }// Slider for SFX volume control
    [field: SerializeField] public TMP_Dropdown GraphicPresets { get; private set; }
    [field: SerializeField] public TMP_Dropdown ShadowResolution { get; private set; }
    [field: SerializeField] public TMP_Dropdown LanguageDropdown { get; private set; }
    [field: SerializeField] public TMP_Dropdown FramerateDropdown { get; private set; }
    //brick

    public static bool IsAutoHideUI { get; private set; } = true;
    public static event Action OnHudHideChanged;

    [Inject] private readonly UILocalizationInfo _localizationInfo;
    [Inject] private readonly IAudioPlayService _audioPlayService;
    [Inject] private readonly IGPGManager _gpgManager;
    private readonly List<int> _availableFpsValues = new();

    private int _previousLocaleIndex = 0;


    [UnityEngine.Scripting.Preserve]
    // Automatic application of settings when starting the game
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoApplySettingsOnStartup() {
        StartupApplSettings();

        // upload the localization through a safe background runner
        GameObject runner = new("[LocalizationInitializer]");
        DontDestroyOnLoad(runner);
        runner.AddComponent<LocalizationStartupRunner>();
    }

    static void StartupApplSettings() {
        //apply FPS and VSync synchronously (instantly, without waiting)
        SettingsData savedSettings = ProgressSaver.IsSettingsDataExist
                      ? ProgressSaver.LoadSettingsData()
                      : new SettingsData();

        if (savedSettings.language < 0) {
            savedSettings.language = GetDefaultSystemLanguageIndex();
            ProgressSaver.SaveData(savedSettings);
        }

        IsAutoHideUI = savedSettings.autoUI;

        QualitySettings.vSyncCount = 0;
        int maxFps = Screen.currentResolution.refreshRateRatio.value > 0
            ? (int)Screen.currentResolution.refreshRateRatio.value
            : GameStaticInfo.DEFAULT_APP_FPS;

        Application.targetFrameRate = savedSettings.framerate == 0 ?
            maxFps : savedSettings.framerate;
    }

    private void Awake() {
        RefreshUIValues();
        InitListeners();
    }

    protected override void OpenInternal() =>
        RefreshUIValues();

    private void OnDisable() {
        SaveAudioData();
    }

    //save audio data in normalize format
    public void SaveAudioData() {
        SettingsData settingsData = ProgressSaver.IsSettingsDataExist ?
            ProgressSaver.LoadSettingsData() : new SettingsData();

        settingsData.volume_master = MasterSlider.value;
        settingsData.volume_music = MusicSlider.value;
        settingsData.volume_sfx = SfxSlider.value;
        ProgressSaver.SaveData(settingsData);
    }

    public static int GetDefaultSystemLanguageIndex() {
        return Application.systemLanguage switch {
            SystemLanguage.Ukrainian => (int)Settings_LocalizationID.Ukrainian, // 1
            SystemLanguage.German => (int)Settings_LocalizationID.German,    // 2
            _ => (int)Settings_LocalizationID.English    // 0
        };
    }

    void InitListeners() {
        MasterSlider.onValueChanged.AddListener(value =>
           _audioPlayService.MasterVolume = GameStaticInfo.SliderToDB(value, GameStaticInfo.MAX_MASTER_DB));

        MusicSlider.onValueChanged.AddListener(value => {
            _audioPlayService.MusicVolume = GameStaticInfo.SliderToDB(value, GameStaticInfo.MAX_MUSIC_DB);
#if UNITY_ANDROID 
            if (value == 0f)
                _gpgManager.OnTriggerAchievement(GPGSIds.achievement_hey_give_it_back);
#endif
        });

        SfxSlider.onValueChanged.AddListener(value =>
            _audioPlayService.SFXVolume = GameStaticInfo.SliderToDB(value, GameStaticInfo.MAX_SFX_DB));
    }


    void RefreshUIValues() {
        SettingsData savedSettings = ProgressSaver.IsSettingsDataExist
            ? ProgressSaver.LoadSettingsData()
            : new SettingsData();

        IsAutoHideUI = savedSettings.autoUI;

        if (AutoHideUI_tog != null) {
            AutoHideUI_tog.onValueChanged.RemoveAllListeners();
            AutoHideUI_tog.isOn = IsAutoHideUI;
            AutoHideUI_tog.onValueChanged.AddListener(OnAutoHideUIToggle);
        }

        if (LanguageDropdown != null) {
            int langIndex = savedSettings.language;
            if (langIndex < 0) {
                langIndex = GetDefaultSystemLanguageIndex();
                savedSettings.language = langIndex;
                ProgressSaver.SaveData(savedSettings);
            }

            _previousLocaleIndex = savedSettings.language;
            LanguageDropdown.onValueChanged.RemoveAllListeners();
            LanguageDropdown.value = _previousLocaleIndex;
            LanguageDropdown.onValueChanged.AddListener(OnLanguageChanged);
        }

        if (FramerateDropdown != null) {
            InitFramerateOptions();

            int dropdownIndex = _availableFpsValues.IndexOf(savedSettings.framerate);
            if (dropdownIndex < 0)
                dropdownIndex = 0; //max by def

            FramerateDropdown.onValueChanged.RemoveAllListeners();
            FramerateDropdown.SetValueWithoutNotify(dropdownIndex);
            FramerateDropdown.onValueChanged.AddListener(OnFramerateChanged);
        }

        if (GraphicPresets != null) {
            InitGraphicPresets();
            GraphicPresets.SetValueWithoutNotify(savedSettings.graphic_preset);
        }

        if (ShadowResolution != null) {
            InitShadowResolution();
            ShadowResolution.SetValueWithoutNotify(savedSettings.shadow_resolution);
        }

        MasterSlider.value = savedSettings.volume_master;
        MusicSlider.value = savedSettings.volume_music;
        SfxSlider.value = savedSettings.volume_sfx;
    }

    private void InitShadowResolution() {
        List<string> options = new() {
            GameStaticInfo.SETTINGS_SHADOWMAP_RESOLUTION_0.ToString(),
            GameStaticInfo.SETTINGS_SHADOWMAP_RESOLUTION_1.ToString(),
            GameStaticInfo.SETTINGS_SHADOWMAP_RESOLUTION_2.ToString(),
            GameStaticInfo.SETTINGS_SHADOWMAP_RESOLUTION_3.ToString(),
        };

        ShadowResolution.ClearOptions();
        ShadowResolution.AddOptions(options);
    }

    private void InitGraphicPresets() {
        string[] presetsTitles = 
            new[] {
                _localizationInfo.BrickPreset.GetLocalizedString(),
                _localizationInfo.LowPreset .GetLocalizedString(),
                _localizationInfo.StandartPreset .GetLocalizedString(),
                _localizationInfo.HighPreset .GetLocalizedString(),
                _localizationInfo.MaxPreset.GetLocalizedString(),
                _localizationInfo.CustomPreset.GetLocalizedString()
            };

        List<string> options = new();

        foreach (string title in presetsTitles)
            options.Add(title);

        GraphicPresets.ClearOptions();
        GraphicPresets.AddOptions(options);
    }

    private void InitFramerateOptions() {
        int screenMaxFps = Screen.currentResolution.refreshRateRatio.value > 0
            ? (int)Screen.currentResolution.refreshRateRatio.value
            : GameStaticInfo.DEFAULT_APP_FPS;

        _availableFpsValues.Clear();
        List<string> options = new();

        _availableFpsValues.Add(0);//max always 8
        options.Add($"Max ({screenMaxFps} Hz)");


        const int HZ_EPS = 2;
        foreach (int fps in GameStaticInfo.FPS_PRESETS) {
            if (fps <= screenMaxFps + HZ_EPS) {
                _availableFpsValues.Add(fps);
                options.Add($"{fps} Hz");
            }
        }

        FramerateDropdown.ClearOptions();
        FramerateDropdown.AddOptions(options);
    }

    private void OnLanguageChanged(int index) {
        if (index >= 0 && index < LocalizationSettings.AvailableLocales.Locales.Count) {
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[index];
        }

        SettingsData savedSettings = ProgressSaver.IsSettingsDataExist
            ? ProgressSaver.LoadSettingsData()
            : new SettingsData();

        savedSettings.language = index;
        ProgressSaver.SaveData(savedSettings);

#if UNITY_ANDROID
        if (_previousLocaleIndex != index)
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_i_dont_understand);
#endif
        _previousLocaleIndex = index;
    }

    private void OnFramerateChanged(int dropdownIndex) {
        int selectedFps = _availableFpsValues[dropdownIndex];
        SettingsData savedSettings = ProgressSaver.IsSettingsDataExist
         ? ProgressSaver.LoadSettingsData()
         : new SettingsData();

        savedSettings.framerate = selectedFps;
        ProgressSaver.SaveData(savedSettings);

        int maxFps = Screen.currentResolution.refreshRateRatio.value > 0
            ? Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value)
            : 60;

        Application.targetFrameRate = selectedFps == 0 ? maxFps : selectedFps;
    }

    private void OnAutoHideUIToggle(bool toggle) {
        SettingsData savedSettings = ProgressSaver.IsSettingsDataExist
            ? ProgressSaver.LoadSettingsData()
            : new SettingsData();

        IsAutoHideUI = toggle;
        savedSettings.autoUI = IsAutoHideUI;
        OnHudHideChanged?.Invoke();

        ProgressSaver.SaveData(savedSettings);
    }
}

