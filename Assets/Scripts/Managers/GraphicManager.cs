using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using VContainer;



public class GraphicManager : MonoBehaviour, IGraphicManager {
    [Header("Graphics Settings")]
    [SerializeField] Light MainLight;
    [SerializeField] Volume mainVolume;
    [SerializeField] UniversalRenderPipelineAsset urpAsset;

    //[Header("UI elements")]
    //[SerializeField] SettingsUI settingsUI;
    [Inject] private readonly ISettingsController _settingsUI;

    private Color _defaultLightColor;

    public Color MainLightColor {
        get => MainLight.color;
        set => MainLight.color = value;
    }
    public Volume Volume => mainVolume;



    void Start() {
        _defaultLightColor = MainLight.color;

        _settingsUI.BloomTog.onValueChanged.AddListener(value => {
            SetBloomActive(value);
            //Debug.LogWarning("Volume bloom trigger");
        });
        _settingsUI.BlurTog.onValueChanged.AddListener(value => {
            SetBlurActive(value);
        });
        _settingsUI.VignetteTog.onValueChanged.AddListener(value => {
            SetVignetteActive(value);
        });
        _settingsUI.ShadowCastTog.onValueChanged.AddListener(value => {
            SetCastShadows(value);
        });
        _settingsUI.ShadowDistSl.onValueChanged.AddListener(value => {
            SetShadowDistance(value);
        });
        _settingsUI.ShadowFixSl.onValueChanged.AddListener(value => {
            SetShadowFix(value);
        });
        _settingsUI.GameResolutSl.onValueChanged.AddListener(value => {
            SetGameResolution(value);
        });
        _settingsUI.ShadowResolution.onValueChanged.AddListener(value => {
            SetShadowResolution(value);
        });
        _settingsUI.GraphicPresets.onValueChanged.AddListener(value => {
            SetGraphicPreset(value);
        });

        LoadGraphicsData();
    }

    void SetBloomActive(bool value, bool withSave = true) {
        if (mainVolume.sharedProfile.TryGet(out Bloom bloom))
            bloom.active = value;
        urpAsset.supportsHDR = value;

        if (withSave) {
            SaveGraphicsData();
            _settingsUI.GraphicPresets.value = (int)GraphicPresetType.Custom;
        }
    }
    void SetBlurActive(bool value, bool withSave = true) {
        if (mainVolume.sharedProfile.TryGet(out DepthOfField blur))
            blur.active = value;

        if (withSave) {
            SaveGraphicsData();
            _settingsUI.GraphicPresets.value = (int)GraphicPresetType.Custom;
        }
    }
    void SetVignetteActive(bool value, bool withSave = true) {
        if (mainVolume.sharedProfile.TryGet(out Vignette vignette))
            vignette.active = value;
        if (withSave) {
            SaveGraphicsData();
            _settingsUI.GraphicPresets.value = (int)GraphicPresetType.Custom;
        }
    }
    void SetCastShadows(bool value, bool withSave = true) {
        MainLight.shadows = value ? LightShadows.Hard : LightShadows.None;
        if (withSave) {
            SaveGraphicsData();
            _settingsUI.GraphicPresets.value = (int)GraphicPresetType.Custom;
        }
    }
    void SetShadowDistance(float value, bool withSave = true) {
        urpAsset.shadowDistance = value * GameStaticInfo.SETTINGS_SHADOW_DIST_MULTIPLIER;
        if (withSave) {
            SaveGraphicsData();
            _settingsUI.GraphicPresets.value = (int)GraphicPresetType.Custom;
        }
    }
    void SetShadowFix(float value, bool withSave = true) {
        urpAsset.shadowDepthBias = value * GameStaticInfo.SETTINGS_SHADOW_FIX_MULTIPLIER;
        if (withSave) {
            SaveGraphicsData();
            _settingsUI.GraphicPresets.value = (int)GraphicPresetType.Custom;
        }
    }
    void SetGameResolution(float value, bool withSave = true) {
        urpAsset.renderScale = value;
        if (withSave) {
            SaveGraphicsData();
            _settingsUI.GraphicPresets.value = (int)GraphicPresetType.Custom;
        }
    }
    void SetShadowResolution(int value, bool withSave = true) {
        urpAsset.mainLightShadowmapResolution = GameStaticInfo.GetShadowResolution((ShadowResolutionType)value);

        if (withSave) {
            SaveGraphicsData();
            _settingsUI.GraphicPresets.value = (int)GraphicPresetType.Custom;
        }
    }
    void SetGraphicPreset(int value, bool withSave = true) {
        GraphicPresetType type = (GraphicPresetType)value;

        if (type != GraphicPresetType.Custom)
            ApplyGraphicsPreset(GameStaticInfo.GetGraphicPreset(type));

        if (withSave)
            SaveGraphicsData();
    }

    public void ResetSettingsToDefault() {
        ApplyGraphicsPreset(GameStaticInfo.GetGraphicPreset(GameStaticInfo.SETTINGS_DEFAULT_PRESET));
        //_settingsUI.BloomTog.isOn = true;
        //_settingsUI.BlurTog.isOn = true;
        //_settingsUI.VignetteTog.isOn = true;
        //_settingsUI.ShadowCastTog.isOn = true;
        //_settingsUI.ShadowDistSl.value = GameStaticInfo.SETTINGS_SHADOW_DIST_MEDIUM;
        _settingsUI.ShadowFixSl.value = GameStaticInfo.SETTINGS_DEFAULT_SHADOW_FIX;
        //_settingsUI.GameResolutSl.value = GameStaticInfo.SETTINGS_DEFAYLT_GAME_RESOLUTION;
        //_settingsUI.ShadowResolution.value = GameStaticInfo.SETTINGS_DEFAULT_GAME_RESOLUTION_INDEX;
        //_settingsUI.FramerateDropdown.value = GameStaticInfo.DEFAULT_APP_FPS;
        _settingsUI.AutoHideUI_tog.isOn = true;
    }

    void ApplyGraphicsPreset(GraphicSettingsPreset preset) {
        _settingsUI.BloomTog.SetIsOnWithoutNotify(preset.Bloom);
        _settingsUI.BlurTog.SetIsOnWithoutNotify(preset.Blur);
        _settingsUI.VignetteTog.SetIsOnWithoutNotify(preset.Vignette);
        _settingsUI.ShadowCastTog.SetIsOnWithoutNotify(preset.Shadow);
        _settingsUI.ShadowDistSl.SetValueWithoutNotify(preset.ShadowDistance);
        _settingsUI.GameResolutSl.SetValueWithoutNotify(preset.GameResolut);
        _settingsUI.ShadowResolution.SetValueWithoutNotify(preset.ShadowResolution);
        _settingsUI.GraphicPresets.SetValueWithoutNotify(preset.GraphicPresets);

        SetBloomActive(preset.Bloom, false);
        SetBlurActive(preset.Blur, false);
        SetVignetteActive(preset.Vignette, false);
        SetCastShadows(preset.Shadow, false);
        SetShadowDistance(preset.ShadowDistance, false);
        SetGameResolution(preset.GameResolut, false);
        SetShadowResolution(preset.ShadowResolution, false);

        SaveGraphicsData();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LoadGraphicsData() {
        SettingsData settingsData = ProgressSaver.IsSettingsDataExist ?
            ProgressSaver.LoadSettingsData() : new SettingsData();

        _settingsUI.BloomTog.SetIsOnWithoutNotify(settingsData.bloom);
        _settingsUI.BlurTog.SetIsOnWithoutNotify(settingsData.blur);
        _settingsUI.VignetteTog.SetIsOnWithoutNotify(settingsData.vignette);
        _settingsUI.ShadowCastTog.SetIsOnWithoutNotify(settingsData.shadow_casting);

        _settingsUI.ShadowDistSl.SetValueWithoutNotify(settingsData.shadow_distance);
        _settingsUI.ShadowFixSl.SetValueWithoutNotify(settingsData.shadow_fixer);
        _settingsUI.GameResolutSl.SetValueWithoutNotify(settingsData.game_resolution);
        _settingsUI.ShadowResolution.SetValueWithoutNotify(settingsData.shadow_resolution);

        SetBloomActive(settingsData.bloom, false);
        SetBlurActive(settingsData.blur, false);
        SetVignetteActive(settingsData.vignette, false);
        SetCastShadows(settingsData.shadow_casting, false);
        SetShadowDistance(settingsData.shadow_distance, false);
        SetShadowFix(settingsData.shadow_fixer, false);
        SetGameResolution(settingsData.game_resolution, false);
        SetShadowResolution(settingsData.shadow_resolution, false);

        _settingsUI.GraphicPresets.SetValueWithoutNotify(settingsData.graphic_preset);
        //    _settingsUI.BloomTog.isOn = settingsData.bloom;//(PlayerPrefs.GetInt(BLOOM_KEY, 1) == 1) ? true : false;
        //    _settingsUI.BloomTog.onValueChanged.Invoke(_settingsUI.BloomTog.isOn);

        //    _settingsUI.BlurTog.isOn = settingsData.blur;
        //    _settingsUI.BlurTog.onValueChanged.Invoke(_settingsUI.BlurTog.isOn);
        //    _settingsUI.VignetteTog.isOn = settingsData.vignette;//(PlayerPrefs.GetInt(VIGNETTE_KEY, 1) == 1) ? true : false;
        //    _settingsUI.VignetteTog.onValueChanged.Invoke(_settingsUI.VignetteTog.isOn);

        //    _settingsUI.ShadowCastTog.isOn = settingsData.shadow_casting;// (PlayerPrefs.GetInt(SHADOWCAST_KEY, 1) == 1) ? true : false;
        //    _settingsUI.ShadowCastTog.onValueChanged.Invoke(_settingsUI.ShadowCastTog.isOn);

        //    _settingsUI.ShadowDistSl.value = settingsData.shadow_distance;//PlayerPrefs.GetFloat(SHADOWDIST_KEY, DEFAULT_SHADOW_DIST);
        //    _settingsUI.ShadowFixSl.value = settingsData.shadow_fixer;// PlayerPrefs.GetFloat(SHADOWFIX_KEY, DEFAULT_SHADOW_FIX);
        //    _settingsUI.GameResolutSl.value = settingsData.game_resolution;//PlayerPrefs.GetFloat(GAMERESOLUTION_KEY, DEFAYLT_GAME_RESOLUTION);
        //    _settingsUI.ShadowResolution.value = settingsData.shadow_resolution;//PlayerPrefs.GetInt(SHADOWRESOLUTION_KEY, DEFAULT_GAME_RESOLUTION_INDEX);
        //    _settingsUI.GraphicPresets.value = settingsData.graphic_preset;//PlayerPrefs.GetInt(SHADOWRESOLUTION_KEY, DEFAULT_GAME_RESOLUTION_INDEX);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SaveGraphicsData() {
        SettingsData settingsData = ProgressSaver.IsSettingsDataExist ?
            ProgressSaver.LoadSettingsData() : new SettingsData();

        settingsData.bloom = _settingsUI.BloomTog.isOn;
        settingsData.blur = _settingsUI.BlurTog.isOn;
        settingsData.vignette = _settingsUI.VignetteTog.isOn;
        settingsData.shadow_casting = _settingsUI.ShadowCastTog.isOn;
        settingsData.shadow_distance = _settingsUI.ShadowDistSl.value;
        settingsData.shadow_fixer = _settingsUI.ShadowFixSl.value;
        settingsData.game_resolution = _settingsUI.GameResolutSl.value;
        settingsData.shadow_resolution = _settingsUI.ShadowResolution.value;
        settingsData.graphic_preset = _settingsUI.GraphicPresets.value;

        ProgressSaver.SaveData(settingsData);
    }

    public void ResetLightColor() {
        MainLight.color = _defaultLightColor;
    }

    //save gr data on exit
    //private void OnApplicationQuit() {
    //    SaveGraphicsData();
    //}
    private void OnDisable() {
        SaveGraphicsData();
    }
}
