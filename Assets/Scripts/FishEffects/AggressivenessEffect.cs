using UnityEngine;

public class AggressivenessEffect : Effect {
    private readonly EffectManager _effectManager;
    private readonly IVFXPoolService _vfxPoolService;

    private GameObject aggressivenesParticles;


    public AggressivenessEffect(EffectManager effectManager, IVFXPoolService vfxPoolService) {
        _effectManager = effectManager;
        _vfxPoolService = vfxPoolService;
    }

    protected override void OnApply() {
        targetFish.IsAggressive = true;

        if (_effectManager.ActiveEffects.TryGetValue(FishEffectType.Bleeding, out Effect bleeding))
            bleeding.DeactivateEffect();

        aggressivenesParticles = _vfxPoolService.ActivateObjectFromPool(FishVFX.Aggressiveness,
            targetFish.VisualTransform,
            Vector3.zero, Vector3.one, Quaternion.identity);
    }

    protected override void OnExpire() {//auto call in ondisable, so dont need manualy set false somewhere else
        aggressivenesParticles.SetActive(false);

        if (targetFish != null) {
            _vfxPoolService.ActivateObjectFromPool(FishVFX.AggressivenessExplode, targetFish.VisualTransform, Vector3.zero, Vector3.one, Quaternion.identity);
            targetFish.IsAggressive = false;
        }
    }

    //public override void UpdateTimer() { }
}
