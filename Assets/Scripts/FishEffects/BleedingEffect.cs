


//slowly damage fish
using UnityEngine;

public class BleedingEffect : Effect {
    private const float DAMAGE_INTERVAL = 3f;
    private const int DAMAGE_AMOUNT = 1;
    private float _currentTime = 0f;
    private GameObject bleedingParticle;
    private readonly IVFXPoolService _vfxPoolService;

    public BleedingEffect(IVFXPoolService vfxPoolService) {
        _vfxPoolService = vfxPoolService;
    }

    protected override void OnApply() {
        bleedingParticle = _vfxPoolService.ActivateObjectFromPool(FishVFX.Bleeding,
            targetFish.transform,
            Vector3.zero, Vector3.one, Quaternion.identity);
        targetFish.TakeDamage(DAMAGE_AMOUNT);

        if (targetFish.Health <= 0)
            //Enabled = false;
            DeactivateEffect();
    }

    protected override void OnExpire() {
        bleedingParticle.SetActive(false);
    }

    public override void UpdateTimer() {
        base.UpdateTimer();
        _currentTime += DJTime.DeltaTime;

        if (_currentTime >= DAMAGE_INTERVAL && !GameManager.IsGamePaused) {
            _currentTime = 0f;

            targetFish.TakeDamage(DAMAGE_AMOUNT);

            if (targetFish.Health <= 0)
                //Enabled = false;
                DeactivateEffect();
        }
    }
}
