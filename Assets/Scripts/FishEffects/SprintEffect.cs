using UnityEngine;


public class SprintEffect : Effect {
    private GameObject trailObj;

    private readonly FishAnim _fishAnim;
    private readonly Vector3 _trailLocalPos;
    private readonly Transform _trailParent;
    private readonly IVFXPoolService _vfxPoolService;
    private readonly IAudioPlayService _audioManager;

    const float SPRINT_SPEED_MULTIPLIER = 1.5f;

    public SprintEffect(IVFXPoolService fishAddComp, IAudioPlayService audioManager, IGameTip gameTip, FishAnim fishAnim, Transform trailParent, Vector3 trailLocalPos) {
        _vfxPoolService = fishAddComp;
        _audioManager = audioManager;
        _trailLocalPos = trailLocalPos;
        _fishAnim = fishAnim;
        _trailParent = trailParent;

        Type = FishEffectType.SprintSpeed;

        gameTip.OnVictimTip();
    }

    protected override void OnApply() {
        trailObj = _vfxPoolService.ActivateObjectFromPool(FishVFX.PlayerSprintLine, _trailParent, _trailLocalPos, Vector3.one, Quaternion.identity);
        targetFish.ChangeSpeedMultiplier(SPRINT_SPEED_MULTIPLIER, FishSpeedModifierType.Sprint);
        //Debug.Log($"{target.name} has applied Speed Effect for {duration} s.");
        _fishAnim.SprintAnimation(); // enable sprint animation boost

        if (targetFish.IsPlayer) {
            _audioManager.PlayPlayerSprintAudioSource();
            //Debug.Log("EN");
        }
    }

    public override void UpdateTimer() {
        base.UpdateTimer();

        //dynamic audio sprint audio Volume
        if (!targetFish.IsPlayer)
            return;

        _audioManager.SetPlayerSourceVolumeByVelocity(targetFish.Rb.linearVelocity.magnitude);
    }

    protected override void OnExpire() {
        const float NORMAL_SPEED_MULTIPLIER = 1f;

        if (trailObj != null)
            trailObj.SetActive(false);

        targetFish.ChangeSpeedMultiplier(NORMAL_SPEED_MULTIPLIER, FishSpeedModifierType.Sprint);
        //Debug.Log($"{target.name} has expired Speed Effect after {duration} s.");
        _fishAnim.SprintAnimation(false); // disable sprint animation speed

        if (targetFish.IsPlayer) {
            _audioManager.StopPlayerSprintAudioSourceAnim();
            //Debug.Log("DIS");
        }
    }
}



