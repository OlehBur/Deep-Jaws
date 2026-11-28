using System;
using UnityEngine;


public interface IEffectPlant {
    public event Action OnActivateEffectTrigger;
    public event Action OnDeactivateEffectTrigger;
    public bool IsActivationInvokeStarted { get; }

    float ActivateTime { get; }


    void StartInvoke(float activateTime);
    void TriggerActivateEvent();
    void ActivateTrigger();
    void DeactivateTrigger();
}


/// <summary>
/// A component of game objects that uses temporary,
/// unique (appearing and disappearing simultaneously across the entire map)
/// effect triggers throughout the map
/// </summary>
public abstract class EffectPlantBase : MonoBehaviour, IEffectPlant {
    public event Action OnActivateEffectTrigger;
    public event Action OnDeactivateEffectTrigger;
    public bool IsActivationInvokeStarted { get; private set; } = false;

    public float ActivateTime { get; private set; } = 0f;


    //[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    //private static void ResetStatic() {
    //    IsActivationInvokeStarted = false; //auto restart every start
    //    OnActivateEffectTrigger = null;
    //    OnDeactivateEffectTrigger = null;
    //}

    public void StartInvoke(float activateTime) {
        StartInvokeInternal();

        ActivateTime = activateTime;

        if (!IsActivationInvokeStarted) {
            Invoke(nameof(TriggerActivateEvent), ActivateTime);
            IsActivationInvokeStarted = true;
        }
    }

    public void TriggerActivateEvent() => OnActivateEffectTrigger?.Invoke();
    public void TriggerDeactivateEvent() => OnDeactivateEffectTrigger?.Invoke();

    public void ActivateTrigger() {
        ActivateTriggerInternal();
    }

    public void DeactivateTrigger() {
        DeactivateTriggerInternal();

        if (IsActivationInvokeStarted) {
            Invoke(nameof(ActivateTrigger), ActivateTime);
            IsActivationInvokeStarted = false;
        }
    }

    protected virtual void StartInvokeInternal() { }
    protected virtual void ActivateTriggerInternal() { }
    protected virtual void DeactivateTriggerInternal() { }


    void OnDestroy() {
        IsActivationInvokeStarted = false;
        OnActivateEffectTrigger -= ActivateTrigger;
        OnDeactivateEffectTrigger -= DeactivateTrigger;
    }

    private void OnEnable() {
        OnActivateEffectTrigger += ActivateTrigger;
        OnDeactivateEffectTrigger += DeactivateTrigger;
    }

    private void OnDisable() {
        OnActivateEffectTrigger -= ActivateTrigger;
        OnDeactivateEffectTrigger -= DeactivateTrigger;
    }
}
