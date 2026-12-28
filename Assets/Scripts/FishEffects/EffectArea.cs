using System;
using UnityEngine;
using VContainer;

public class EffectArea : MonoBehaviour {
    [field: SerializeField] public FishEffectType EffectType { get; private set; }
    [field: SerializeField] public float Duration { get; private set; }
    [field: SerializeField] public Collider Collider { get; private set; }

    public event Action<EffectManager> OnSuccessfullyTriggered;

    [Inject] private readonly IGPGManager _gpgManager;


    private void OnTriggerEnter(Collider other) {
        if (other.attachedRigidbody == null)
            return;

        GameObject victimObj = other.attachedRigidbody.gameObject;
        if (!other.isTrigger && !other.CompareTag(GameStaticInfo.TAG_BUBBLESHIELD)
            && victimObj.TryGetComponent(out EffectManager effectManager)) { //if component on fish exists - apply effect

            effectManager.ApplyEffect(EffectType, Duration);
            OnSuccessfullyTriggered?.Invoke(effectManager);

            if (victimObj.CompareTag(GameStaticInfo.TAG_PLAYER)) //if player fish, check for achievements
                CheckPlayerEffectAchievents(EffectType);
        }
    }

    private void OnTriggerStay(Collider other) {
        if (other.attachedRigidbody == null)
            return;

        GameObject victimObj = other.attachedRigidbody.gameObject;

        if (!GameManager.IsGamePaused && !other.isTrigger
            && !other.CompareTag(GameStaticInfo.TAG_BUBBLESHIELD) && victimObj.TryGetComponent(out EffectManager fem)) {

            fem.ApplyEffect(EffectType, Duration);
        }
    }

    void CheckPlayerEffectAchievents(FishEffectType effect) {
#if UNITY_ANDROID 
        if (_gpgManager != null) {
            if (effect == FishEffectType.Shield)
                _gpgManager.OnTriggerAchievement(GPGSIds.achievement_just_how_big_must_that_gum_have_been);
            else if (effect == FishEffectType.StunInitiator)
                _gpgManager.OnTriggerAchievement(GPGSIds.achievement_dot_dot_dot_dash_dash_dash_dot_dot_dot);
        }
        else
            Debug.LogWarning($"{gameObject.name} hasnt GPG Manager inject", gameObject);
#endif
    }
}
