using UnityEngine;
using VContainer;

public class BloodbloomController : EffectPlantBase {
    [SerializeField] Animator animator;
    [SerializeField] Collider bloodbloomSolidCollider;
    [SerializeField] EffectArea aggressivenessTrigger;
    [SerializeField] Light innerLight;

    [Inject] private readonly IVFXPoolService _vfxPoolService;
    [Inject] private readonly IAudioPlayService _audioManager;

    private const string PETALS_OPEN_ANIM_NAME = "Bloodbloom_Petals";
    private const string PETALS_CLOS_ANIM_NAME = "Bloodbloom_Petals_Revers";
    private const float MAX_RESPAWN_TIME = 12.0f;



    private void Start() {
        StartInvoke(MAX_RESPAWN_TIME);
        aggressivenessTrigger.OnSuccessfullyTriggered += SuccessTriggerHandler;
    }

    private void OnTriggerStay(Collider other) {//bloodbloom has also trigger zone collider
        if (other.attachedRigidbody == null)
            return;

        Transform parentFish = other.attachedRigidbody.transform;
        if (parentFish.CompareTag("Player") && !other.isTrigger && parentFish.TryGetComponent(out EffectManager effectManager)
            && effectManager.ActiveEffects.TryGetValue(FishEffectType.Bleeding, out Effect bleeding)
            && bleeding.Enabled) {

            animator.Play(PETALS_OPEN_ANIM_NAME);
            //_audioManager.PlayVFX(VFX_clip.aggr);    
            //_vfxPoolService.ActivateObjectFromPool(FishVFX.Aggr);
            bloodbloomSolidCollider.enabled = false;
            aggressivenessTrigger.Collider.enabled = true;
        }
    }

    void SuccessTriggerHandler(EffectManager effectManager) {
        TriggerDeactivateEvent();
        _vfxPoolService.ActivateObjectFromPool(FishVFX.AggressivenessExplode, null, aggressivenessTrigger.transform.position, Vector3.one, Quaternion.identity);
    }

    protected override void StartInvokeInternal() {
        bloodbloomSolidCollider.enabled = true;

        ActivateLockTriggerStage(false);
    }

    protected override void DeactivateTriggerInternal() {
        bloodbloomSolidCollider.enabled = true;

        ActivateLockTriggerStage(false);
        animator.Play(PETALS_CLOS_ANIM_NAME);
    }

    protected override void ActivateTriggerInternal() {
        ActivateLockTriggerStage(true);//auto start def anim (auto scaller comp)
    }

    void ActivateLockTriggerStage(bool isActivate) {
        if (aggressivenessTrigger != null && innerLight != null) {
            aggressivenessTrigger.Collider.enabled = isActivate;
            aggressivenessTrigger.gameObject.SetActive(isActivate);
            innerLight.enabled = isActivate;
        }
    }
}
