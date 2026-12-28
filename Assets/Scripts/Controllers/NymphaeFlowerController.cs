using UnityEngine;
using VContainer;


public class NymphaeFlowerController : EffectPlantBase {
    [SerializeField] Animator animator;
    [SerializeField] EffectArea pearlTrigger;
    [SerializeField] Light innerLight;

    private const string FLOWER_ANIM_NAME = "Nymphae_Flower";
    private const string FLOWER_REVERSE_ANIM_NAME = "Nymphae_Flower_reverse";
    private const float MAX_RESPAWN_TIME = 180f; //3 minutes

    [Inject] private readonly IAudioPlayService _audioManager;
    [Inject] private readonly IVFXPoolService _vfxPoolService;
    [Inject] private readonly IGPGManager _gpgManager;


    void Start() {
        //Debug.LogWarning("Changed flower time");
        StartInvoke(MAX_RESPAWN_TIME);
        if (pearlTrigger != null)
            pearlTrigger.OnSuccessfullyTriggered += SuccessTriggerHandler;
    }

    void SuccessTriggerHandler(EffectManager effectManager) {
        if (effectManager.CompareTag("Player")
            && effectManager.TryGetComponent(out FishAnim fishAnim)) {

            fishAnim.ActivateBiteAnimation(isNeedParticles: false);
            _audioManager.PlayVFX(VFX_clip.FreezeTime);
            _vfxPoolService.ActivateObjectFromPool(FishVFX.AggressivenessExplode, null, pearlTrigger.transform.position, Vector3.one, Quaternion.identity);
            TriggerDeactivateEvent();

#if UNITY_ANDROID 
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_a_fragile_beauty_in_a_sea_of_decay);
#endif
        }
    }

    void ActivateLockTriggerStage(bool isActivate) {
        if (pearlTrigger != null && innerLight != null) {
            pearlTrigger.Collider.enabled = isActivate;
            pearlTrigger.gameObject.SetActive(isActivate);
            innerLight.enabled = isActivate;
        }
    }

    protected override void StartInvokeInternal() {
        ActivateLockTriggerStage(false);
    }

    protected override void DeactivateTriggerInternal() {
        //Debug.LogWarning("DeacTivate pearl " + gameObject.name);
        ActivateLockTriggerStage(false);
        animator.Play(FLOWER_REVERSE_ANIM_NAME);
    }

    protected override void ActivateTriggerInternal() {
        if (gameObject == null)
            return;

        //Debug.LogWarning("ACTivate pearl " + gameObject.name);
        if (animator != null)
            animator.Play(FLOWER_ANIM_NAME);
        ActivateLockTriggerStage(true);
    }
}
