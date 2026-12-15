using UnityEngine;

public class CalmEffect : Effect {

    protected override void OnApply() {
        targetFish.IsCalm = true;
    }

    protected override void OnExpire() {
        if (targetFish != null)
            targetFish.IsCalm = false;
    }
}
