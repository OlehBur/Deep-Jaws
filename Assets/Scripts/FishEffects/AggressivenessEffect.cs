public class AggressivenessEffect : Effect {
    private readonly EffectManager _em;
    /// <summary>
    /// TODO PARTICLES
    /// </summary>

    public AggressivenessEffect(EffectManager em) {
        _em = em;
    }

    protected override void OnApply() {
        targetFish.IsAggressive = true;
        
        if(_em.ActiveEffects.TryGetValue(FishEffectType.Bleeding, out Effect bleeding))
            bleeding.DeactivateEffect();
    }

    protected override void OnExpire() {//auto call in ondisable, so dont need manualy set false somewhere else
        targetFish.IsAggressive = false;
    }

    //public override void UpdateTimer() { }
}
