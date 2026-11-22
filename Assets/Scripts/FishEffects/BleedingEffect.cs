

//slowly damage fish
public class BleedingEffect : Effect {
    private const float DAMAGE_INTERVAL = 3f;
    private const int DAMAGE_AMOUNT = 1;
    private float currentTime = 0f;

    protected override void OnApply() {
        targetFish.TakeDamage(DAMAGE_AMOUNT);

        if (targetFish.Health <= 0)
            //Enabled = false;
            DeactivateEffect();
    }

    protected override void OnExpire() { }

    public override void UpdateTimer() {
        base.UpdateTimer();
        currentTime += DJTime.DeltaTime;

        if (currentTime >= DAMAGE_INTERVAL && !GameManager.IsGamePaused) {
            currentTime = 0f;

            targetFish.TakeDamage(DAMAGE_AMOUNT);

            if (targetFish.Health <= 0)
                //Enabled = false;
                DeactivateEffect();
        }
    }
}
