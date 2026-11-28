using UnityEngine;
using VContainer;


public class NymphaeFlowerController : EffectPlantBase {
    [SerializeField] Animator animator;
    [SerializeField] EffectArea pearlTrigger;
    [SerializeField] Light innerLight;
    [SerializeField] GameObject freezeTimeParticles;

    private const string FLOWER_ANIM_NAME = "Nymphae_Flower";
    private const string FLOWER_REVERSE_ANIM_NAME = "Nymphae_Flower_reverse";
    private const float MAX_RESPAWN_TIME = 18.0f; //3 minutes

    [Inject] private readonly IAudioPlayService _audioManager;


    void Start() {
        Debug.LogWarning("Changed flower time");
        StartInvoke(MAX_RESPAWN_TIME);
        pearlTrigger.OnSuccessfullyTriggered += SuccessTriggerHandler;
    }

    void SuccessTriggerHandler(EffectManager effectManager) {
        if (effectManager.CompareTag("Player") 
            && effectManager.TryGetComponent(out FishAnim fishAnim)) {

            fishAnim.ActivateBiteAnimation(isNeedParticles: false);
            _audioManager.PlayVFX(VFX_clip.FreezeTime);
            TriggerDeactivateEvent();

#if UNITY_ANDROID && !UNITY_EDITOR
            GPG_Manager.OnTriggerAchievement(GPGSIds.achievement_a_fragile_beauty_in_a_sea_of_decay);
#endif
        }
    }

    void ActivateLockTriggerStage(bool isActivate) {
        pearlTrigger.Collider.enabled = isActivate;
        pearlTrigger.gameObject.SetActive(isActivate);
        innerLight.enabled = isActivate;
    }

    protected override void StartInvokeInternal() {
        ActivateLockTriggerStage(false);
    }

    protected override void DeactivateTriggerInternal() {
        //Debug.LogWarning("DeacTivate pearl " + gameObject.name);
        ActivateLockTriggerStage(false);

        freezeTimeParticles.SetActive(true);
        animator.Play(FLOWER_REVERSE_ANIM_NAME);
    }

    protected override void ActivateTriggerInternal() {
        if (gameObject == null)
            return;

        //Debug.LogWarning("ACTivate pearl " + gameObject.name);
        animator.Play(FLOWER_ANIM_NAME);
        ActivateLockTriggerStage(true);
    }
}
