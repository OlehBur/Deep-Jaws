using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;


public enum TypeEffects {
    All,
    VisibleUI,
    VisibleWorld,
    Negative,
    Positive
}


public class EffectManager : MonoBehaviour {
    [Header("Icons for effects (World)")]
    [field: SerializeField] public GameObject IconsParentObj { get; private set; }
    [SerializeField] GameObject shieldIcon;
    [SerializeField] GameObject stunIcon;
    [SerializeField] GameObject currentIcon;
    [SerializeField] GameObject poisonIcon;
    [SerializeField] GameObject bleedingIcon;
    [SerializeField] GameObject calmIcon;

    [Header("Depend Components")]
    [SerializeField] Rigidbody rb;
    [SerializeField] Renderer fishSkinnedRenderer;
    [SerializeField] Transform rotationTransform;
    [SerializeField] FishStatsController fish;
    [SerializeField] FishAnim fishAnim;

    public Dictionary<FishEffectType, Effect> ActiveEffects { get; private set; } = new();
    public event Action<FishEffectType, bool> OnEffectChanges;
    public GameObject ShieldObj { get; set; } = null;
    // cache all effect types for iteration
    public static readonly FishEffectType[] AllEffectTypes = (FishEffectType[])Enum.GetValues(typeof(FishEffectType));

    private readonly Queue<Effect> _effectQueue = new();

    //via resolver
    [Inject] private readonly IAudioPlayService _audioPlayService;
    [Inject] private readonly IVFXPoolService _vfxPoolService;
    [Inject] private readonly IGPGManager _gpgManager;
    [Inject] private readonly IGameTip _gameTip;

    private const float X_OFFSET_DOUBLE = .6f;
    private const float X_OFFSET_TRIPLE = 1.2f;
    private const float X_OFFSET_QUADRUPLE = 1.8f;
    private const float X_OFFSET_QUINTUPLE = 2.4f;
    private const float X_OFFSET_SEXTUPLE = 3f;
    //private const float Y_OFFSET = 2f;



    private void OnEnable() {
        if (fishSkinnedRenderer != null)//if respawn afret freezetime effect activation
            fishSkinnedRenderer.sharedMaterial.SetFloat(/*"_UnscaledTime"*/GameStaticInfo.FISH_WAVING_UNSCAL_TIME_PROP, 0f);

        ActiveEffects.Clear();
    }

    // effects update timers
    private void Update() {
        foreach (FishEffectType type in AllEffectTypes)
            if (IsEffectActive(type))
                ActiveEffects[type].UpdateTimer();

        //check queue for new effects
        if (_effectQueue.Count > 0) {
            Effect newEffect = _effectQueue.Dequeue();

            if (newEffect != null)
                ApplyEffect(newEffect.Type, newEffect.Duration);
        }
    }

    /// <summary>
    /// is effect exist and enabled
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public bool IsEffectActive(FishEffectType type) {
        return ActiveEffects.ContainsKey(type) && ActiveEffects[type] != null && ActiveEffects[type].Enabled;
    }

    public bool IsNoNegativeEffects() {
        return !(IsEffectActive(FishEffectType.Stun)
            || IsEffectActive(FishEffectType.Blindness)
            || IsEffectActive(FishEffectType.Bleeding)
            || IsEffectActive(FishEffectType.Poison));
    }

    public int GetActiveEffectCnt(TypeEffects key) {
        int cnt = 0;

        foreach (KeyValuePair<FishEffectType, Effect> kvp in ActiveEffects)
            if (kvp.Value != null && kvp.Value.Enabled)
                switch (key) {
                    case TypeEffects.All:
                    cnt++;
                    break;

                    case TypeEffects.VisibleUI:
                    if (IsVisibleEffect(kvp.Key, true))
                        cnt++;
                    break;

                    case TypeEffects.VisibleWorld:
                    if (IsVisibleEffect(kvp.Key, false))
                        cnt++;
                    break;

                    case TypeEffects.Negative:
                    if (IsNegativeEffect(kvp.Key))
                        cnt++;
                    break;

                    case TypeEffects.Positive:
                    if (!IsNegativeEffect(kvp.Key))
                        cnt++;
                    break;
                }


        return cnt;
    }

    /// <summary>
    /// Return eff to visibl
    /// </summary>
    /// <param name="type"></param>
    /// <param name="isUi">in ui oterwise in world</param>
    /// <returns></returns>
    public static bool IsVisibleEffect(FishEffectType type, bool isUi) {
        if (isUi)
            return type != FishEffectType.None && type != FishEffectType.StunInitiator;
        else//if world icons
            return type != FishEffectType.None && type != FishEffectType.Aggressiveness
                && type != FishEffectType.Blindness && type != FishEffectType.SprintSpeed//player effects
                && type != FishEffectType.FreezeTime && type != FishEffectType.StunInitiator;
    }

    public static bool IsNegativeEffect(FishEffectType type) =>
        type == FishEffectType.Stun || type == FishEffectType.Poison || type == FishEffectType.Blindness || type == FishEffectType.Bleeding;

    //public void SetEffectInQueue(FishEffectType type, float duration) =>
    //    _effectQueue.Enqueue(InitNewEffect(type));

    public void ApplyEffect(FishEffectType type, float duration) {
        if (ActiveEffects.TryGetValue(type, out Effect existing) && existing != null && existing.Enabled) {
            existing.Refresh(duration);
            return;
        }

        if (fish == null)
            return;

        Effect newEffect = InitNewEffect(type);

        if (newEffect != null) {
            ActiveEffects[type] = newEffect;
            newEffect.Init(fish, duration);

            if (type == FishEffectType.Shield) {//import after Init (shield obj added in apply meth in init)
                ShieldEffect shieldEffect = newEffect as ShieldEffect;
                if (shieldEffect.ShieldWrap != null)
                    ShieldObj = shieldEffect.ShieldWrap.obj;
            }

            //if (type == FishEffectType.StunInitiator)
            //    Debug.Log("Stun Initiator effect applied");
            if (ActiveEffects.TryGetValue(type, out Effect effect))
                effect.OnEffeñtExpire -= RemoveEffect;
            ActiveEffects[type] = newEffect; // use [] instead TryAdd 

            UpdateIconVisualization();

            newEffect.OnEffeñtExpire += RemoveEffect;

            CheckAchievements();

            OnEffectChanges?.Invoke(type, true);
        }
    }

    public void RemoveEffect(FishEffectType type) {
        UpdateIconVisualization();
        OnEffectChanges?.Invoke(type, false);
    }

    public void DeactivateAllWorldIcons() {
        foreach (FishEffectType type in AllEffectTypes)
            if (IsVisibleEffect(type, isUi: false))
                SetWorldIconActive(type, false, 0f);
        //shieldIcon.SetActive(false);
        //stunIcon.SetActive(false);
        //currentIcon.SetActive(false);
        //poisonIcon.SetActive(false);
        //bleedingIcon.SetActive(active);
        //calmIcon.SetActive(active);
    }

    private void CheckAchievements() {
#if UNITY_ANDROID 
        if (IsEffectActive(FishEffectType.SprintSpeed) && IsEffectActive(FishEffectType.CurrentSpeed))
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_youre_fast_as_flash);

        if (GetActiveEffectCnt(TypeEffects.VisibleUI) >= 4)
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_thats_impossible_seriously);
#endif
    }

    //in world
    private void UpdateIconVisualization() {
        int visibleEffectsCnt = GetActiveEffectCnt(TypeEffects.VisibleWorld);
        float[] XOffsets = GetIconOffsets(visibleEffectsCnt);

        // deactivate all world icons 
        DeactivateAllWorldIcons();

        //only needed icons activation and positioning
        int index = 0;
        foreach (var kvp in ActiveEffects) {
            if (kvp.Value != null && kvp.Value.Enabled && IsVisibleEffect(kvp.Key, false)) {
                SetWorldIconActive(kvp.Key, true, XOffsets[index]);
                index++;
            }
        }
    }

    private float[] GetIconOffsets(int count) {
        return count switch {
            1 => new float[1] { 0f },
            2 => new float[2] { -X_OFFSET_DOUBLE, X_OFFSET_DOUBLE },
            3 => new float[3] { -X_OFFSET_TRIPLE, 0, X_OFFSET_TRIPLE },
            4 => new float[4] { -X_OFFSET_QUADRUPLE, -X_OFFSET_DOUBLE, X_OFFSET_DOUBLE, X_OFFSET_QUADRUPLE },
            5 => new float[5] { -X_OFFSET_QUINTUPLE, -X_OFFSET_TRIPLE, 0, X_OFFSET_TRIPLE, X_OFFSET_QUINTUPLE },
            6 => new float[6] { -X_OFFSET_SEXTUPLE, -X_OFFSET_QUADRUPLE, -X_OFFSET_DOUBLE, X_OFFSET_DOUBLE, X_OFFSET_QUADRUPLE, X_OFFSET_SEXTUPLE },
            _ => new float[1] { 0f }
        };
    }

    private void SetWorldIconActive(FishEffectType type, bool active, float xOffset) {
        GameObject icon = type switch {
            FishEffectType.Shield => shieldIcon,
            FishEffectType.Stun => stunIcon,
            FishEffectType.CurrentSpeed => currentIcon,
            FishEffectType.Poison => poisonIcon,
            FishEffectType.Bleeding => bleedingIcon,
            FishEffectType.Calm => calmIcon,
            _ => null
        };

        if (icon != null) {
            icon.SetActive(active);
            if (active)
                icon.transform.localPosition = new Vector3(xOffset, /*Y_OFFSET*/0f, 0f);
        }
    }
    Effect InitNewEffect(FishEffectType type) {
        if (IsValidConditionForEffect(type))
            return type switch {
                FishEffectType.Shield => new ShieldEffect(_audioPlayService, _vfxPoolService, rotationTransform, fish.DefaultInfo.ShieldLocPos, fish.DefaultInfo.ShieldVisualScale),
                FishEffectType.CurrentSpeed => new CurrentEffect(_vfxPoolService, _audioPlayService, rotationTransform, fish.DefaultInfo.WhirlLocPos),
                FishEffectType.Stun => new StunEffect(rb),
                FishEffectType.StunInitiator => new StunInitiatorEffet(_gpgManager),
                FishEffectType.SprintSpeed => new SprintEffect(_vfxPoolService, _audioPlayService, _gameTip, fishAnim, rotationTransform, fish.DefaultInfo.WhirlLocPos),
                FishEffectType.FreezeTime => new StopTimeEffect(fishSkinnedRenderer, fishAnim.FishAnimator),
                FishEffectType.Poison => new PoisonEffect(),
                FishEffectType.Blindness => new BlindnessEffect(),
                FishEffectType.Bleeding => new BleedingEffect(_vfxPoolService),
                FishEffectType.Aggressiveness => new AggressivenessEffect(this, _vfxPoolService, _audioPlayService),
                FishEffectType.Calm => new CalmEffect(),
                _ => null
            };
        else
            return null;
    }

    bool IsValidConditionForEffect(FishEffectType type) {
        return type switch {
            FishEffectType.Shield => fish.DefaultInfo.IsHaveShield,
            FishEffectType.CurrentSpeed => true,
            FishEffectType.Stun => true,
            FishEffectType.StunInitiator => true,
            FishEffectType.SprintSpeed => true,
            FishEffectType.FreezeTime => fish.IsPlayer,
            FishEffectType.Poison => fish.Level != FishLevel.Cuttlefish && fish.Level != FishLevel.Pufferfish,
            FishEffectType.Blindness => true,
            FishEffectType.Bleeding => true,
            FishEffectType.Aggressiveness => true,
            FishEffectType.Calm => fish.Level != FishLevel.Cuttlefish && fish.Level != FishLevel.Pufferfish,
            _ => false
        };
    }

    // safe cleanup
    private void OnDestroy() {
        foreach (KeyValuePair<FishEffectType, Effect> kvp in ActiveEffects) {
            if (kvp.Value != null) {
                kvp.Value.OnEffeñtExpire -= RemoveEffect;
            }
        }
    }

    private void OnDisable() {
        foreach (FishEffectType type in AllEffectTypes)
            if (IsEffectActive(type)) {
                ActiveEffects[type].OnEffeñtExpire -= RemoveEffect;
                ActiveEffects[type].DeactivateEffect();
            }

        ActiveEffects.Clear();
        DeactivateAllWorldIcons();
    }
}
