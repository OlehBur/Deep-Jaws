using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;


public class EffectsBarView : MonoBehaviour {
    [SerializeField] EffectsBarWrapper effectsBar;

    [Inject] private readonly IPlayerFishPoolService _playerFishPoolService;

    public static readonly Vector2[] iconsPositionsMultipliers1 = new Vector2[1] {
        new(.5f, .7f)
    };
    public static readonly Vector2[] iconsPositionsMultipliers2 = new Vector2[2]{
        new(.38f,.7f),
        new(.62f,.7f)
    };
    public static readonly Vector2[] iconsPositionsMultipliers3 = new Vector2[3] {
        new(.26f, .7f),
        new(.5f, .7f),
        new(.74f, .7f)
    };
    public static readonly Vector2[] iconsPositionsMultipliers4 = new Vector2[4] {
        new(.14f, .7f),
        new(.38f, .7f),
        new(.62f, .7f),
        new(.86f, .7f)
    };
    public static readonly Vector2[] iconsPositionsMultipliers5 = new Vector2[5] {
        new(.02f, .7f),
        new(.26f, .7f),
        new(.5f, .7f),
        new(.74f, .7f),
        new(.98f, .7f)
    };
    public static readonly Vector2[] iconsPositionsMultipliers6 = new Vector2[6] {
        new(.02f, .7f),
        new(.26f, .7f),
        new(.5f, .7f),
        new(.74f, .7f),
        new(.98f, .7f),

        new(.5f, .2f)
    };
    public static readonly Vector2[] iconsPositionsMultipliers7 = new Vector2[7] {
        new(.02f, .7f),
        new(.26f, .7f),
        new(.5f, .7f),
        new(.74f, .7f),
        new(.98f, .7f),

        new(.38f,.2f),
        new(.62f,.2f)
    };
    public static readonly Vector2[] iconsPositionsMultipliers8 = new Vector2[8] {
        new(.02f, .7f),
        new(.26f, .7f),
        new(.5f, .7f),
        new(.74f, .7f),
        new(.98f, .7f),

        new(.26f, .2f),
        new(.5f, .2f),
        new(.74f, .2f)
    };
    public static readonly Vector2[] iconsPositionsMultipliers9 = new Vector2[9] {
        new(.02f, .7f),
        new(.26f, .7f),
        new(.5f, .7f),
        new(.74f, .7f),
        new(.98f, .7f),

        new(.14f, .2f),
        new(.38f, .2f),
        new(.62f, .2f),
        new(.86f, .2f)
    };
    public static readonly Vector2[] iconsPositionsMultipliers10 = new Vector2[10] {
        new(.02f, .7f),
        new(.26f, .7f),
        new(.5f, .7f),
        new(.74f, .7f),
        new(.98f, .7f),

        new(.02f, .2f),
        new(.26f, .2f),
        new(.5f, .2f),
        new(.74f, .2f),
        new(.98f, .2f)
    };
    public static readonly Vector2[][] iconsPositionsMultipliers = new Vector2[10][] {
        iconsPositionsMultipliers1,
        iconsPositionsMultipliers2,
        iconsPositionsMultipliers3,
        iconsPositionsMultipliers4,
        iconsPositionsMultipliers5,
        iconsPositionsMultipliers6,
        iconsPositionsMultipliers7,
        iconsPositionsMultipliers8,
        iconsPositionsMultipliers9,
        iconsPositionsMultipliers10
    };

    private readonly Dictionary<FishEffectType, RectTransform> _effectsSlotsMatch = new();

    private EffectManager _playerEffectManager;


    void Start() {
        _effectsSlotsMatch[FishEffectType.Shield] = effectsBar.shieldIcon;
        _effectsSlotsMatch[FishEffectType.Stun] = effectsBar.stunIcon;
        _effectsSlotsMatch[FishEffectType.SprintSpeed] = effectsBar.sprintIcon;
        _effectsSlotsMatch[FishEffectType.CurrentSpeed] = effectsBar.currentIcon;
        _effectsSlotsMatch[FishEffectType.FreezeTime] = effectsBar.timeIcon;
        _effectsSlotsMatch[FishEffectType.Poison] = effectsBar.poisonIcon;
        _effectsSlotsMatch[FishEffectType.Blindness] = effectsBar.blindnessIcon;
        _effectsSlotsMatch[FishEffectType.Bleeding] = effectsBar.bleedingIcon;
        _effectsSlotsMatch[FishEffectType.Aggressiveness] = effectsBar.aggressIcon;
        _effectsSlotsMatch[FishEffectType.Calm] = effectsBar.calmIcon;

        _playerFishPoolService.OnPlayerRespawn += PlayerReConnect;
    }

    private void Update() {
        //activate and draw progress for all effects icons that have player
        EffectsProgressReset(); // reset all icons progress

        if (_playerEffectManager != null && _playerEffectManager.ActiveEffects.Count > 0)
            foreach (KeyValuePair<FishEffectType, Effect> eff in _playerEffectManager.ActiveEffects)
                if (eff.Value == null || !eff.Value.Enabled)
                    IconsUpdBehaviour(eff.Key, false);
                else  //!null & enabled
                    SetEffectProgress(eff.Key, eff.Value);
    }

    void PlayerReConnect(FishStatsController fish, bool isDie) {
        if (_playerEffectManager != null)
            _playerEffectManager.OnEffectChanges -= IconsUpdBehaviour;

        _playerEffectManager = fish.GetComponent<EffectManager>();
        _playerEffectManager.OnEffectChanges += IconsUpdBehaviour;

        DisactivateWorldIcons();
        EffectsProgressReset();

        //upd icons pos of spawn effects
        foreach (FishEffectType effectType in Enum.GetValues(typeof(FishEffectType)))
            if (_playerEffectManager.ActiveEffects.TryGetValue(effectType, out Effect value) && value != null)
                IconsUpdBehaviour(effectType, true);
    }

    /// <summary>
    /// deactivates icons visualized above the fish , since the player has a more detailed visualization in the interface
    /// </summary>
    void DisactivateWorldIcons() {
        //Debug.LogWarning("Fish Prefab: Init icons parent in Effect Manager");
        _playerEffectManager.IconsParentObj.SetActive(false);
        _playerEffectManager.DeactivateAllWorldIcons();
    }

    /// <summary>
    /// sets the progress of the effect icon that affects the player, 
    /// </summary>
    /// <param name="effectType"></param>
    /// <param name="effect"></param>
    void SetEffectProgress(FishEffectType effectType, Effect effect) {
        if (EffectManager.IsVisibleEffect(effectType, true)) {
            float progress = (effect != null) ? effect.LeftTime / effect.Duration : 0f;

            //Debug.Log($"{effectType}: {progress}");
            effectsBar.SetIconProgress(effectType, progress);
            effectsBar.SetActivateIcon(effectType, progress != 0);
        }
    }

    void EffectsProgressReset() {
        effectsBar.DisableAllEffectIcons();
        effectsBar.ResetEffectsProgress();
    }

    /// <summary>
    /// for any additional behaviour (in UI) when an effect is added or removed from the player
    /// </summary>
    /// <param name="type"></param>
    /// <param name="added"></param>
    void IconsUpdBehaviour(FishEffectType type, bool isAdded) {
        if (type == FishEffectType.StunInitiator)
            return;

        //repos
        int effectsCnt = _playerEffectManager.GetActiveEffectCnt(TypeEffects.VisibleUI)/*activeEffects.Count*/;

        if (!isAdded)//if effect expires - hide icon
            _effectsSlotsMatch[type].gameObject.SetActive(false);

        if (effectsCnt > 0) {//reposing
            int effectIconInd = 0;

            foreach (FishEffectType currType in _playerEffectManager.ActiveEffects.Keys) {
                if (!EffectManager.IsVisibleEffect(currType, true)
                    || _playerEffectManager.ActiveEffects[currType] == null || !_playerEffectManager.ActiveEffects[currType].Enabled)
                    continue;

                //Debug.Log($"effects:{effectsCnt - 1}, pos:{effectIconInd}, curr: {currType}");

                Vector2 newPos = new(
                    iconsPositionsMultipliers[effectsCnt - 1][effectIconInd].x * effectsBar.iconsParent.rect.width,
                    iconsPositionsMultipliers[effectsCnt - 1][effectIconInd].y * effectsBar.iconsParent.rect.height);
                //Debug.LogWarning(iconsPositionsMultipliers[effectsCnt - 1][effectIconInd].x + " "
                //+ iconsPositionsMultipliers[effectsCnt - 1][effectIconInd].y);

                _effectsSlotsMatch[currType].anchoredPosition = newPos;

                effectIconInd = (effectIconInd + 1 < GameStaticInfo.MAX_EFFECTS_CNT) ?
                    ++effectIconInd : effectIconInd;
            }
        }
    }
}
