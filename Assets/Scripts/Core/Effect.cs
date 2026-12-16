using System;

public enum FishEffectType {//pos or neg (+/-) is visualize in ui (u) is visualize in world (w)
    StunInitiator=-2,   //+ 
    None = -1,
    Shield,             //+ u w
    CurrentSpeed,       //+ u w
    Stun,               //- u w
    SprintSpeed,        //+ u
    FreezeTime,         //+ u
    Poison,             //- u w
    Blindness,          //- u
    Bleeding,           //- u w
    Aggressiveness,     //+ u
    Calm                //+ u    
}


public abstract class Effect {
    /// <summary>
    /// value of effect duration in seconds (must be > 1s, because beacause)
    /// </summary>
    public float Duration { get; private set; }
    public FishEffectType Type { get; protected set; }

    public float LeftTime { get; private set; } // remaining time of the effect
    protected FishStatsController targetFish;
    public event Action<FishEffectType> OnEffeñtExpire;
    protected const float NORMAL_SPEED_MULTIPLIER = 1f;

    public bool Enabled { get; set; } = true;


    public void Init(FishStatsController target, float duration) {
        targetFish = target;
        Duration = duration;
        LeftTime = duration;

        targetFish.OnFishDie += TargetFishDieHandler;
        //if (type == FishEffectType.FreezeTime)
        //    Debug.Log(LeftTime);

        OnApply();
    }

    private void TargetFishDieHandler(UnityEngine.GameObject _, FishLevel __) =>
        DeactivateEffect();

    public virtual void UpdateTimer() {
        if (DJTime.TimeScale == 0f)//in pause menu effect must be freezed
            return;

        float delta = Type == FishEffectType.FreezeTime ?
            DJTime.UnscaledDeltaTime : DJTime.DeltaTime;

        LeftTime -= delta/*deltaTime*/;

        if (LeftTime <= 0f && Enabled != false) {
            DeactivateEffect();
        }
    }

    public void Refresh(float duration) {
        //if (LeftTime < 0f)
        //    OnApply();

        Duration = duration;
        LeftTime = duration;
    }

    protected abstract void OnApply();
    protected abstract void OnExpire();


    /// <summary>
    /// dont use by user, only after onenable = false set
    /// </summary>
    public void DeactivateEffect() {
        Enabled = false;
        OnExpire();
        OnEffeñtExpire?.Invoke(Type);
    }
}