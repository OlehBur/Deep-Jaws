using UnityEngine;



//only for scale animation during a poison attack
public class HydraController : BaseController {
    [SerializeField] Animator animator;

    private const string ANIMATION_NAME = "HydraBite";

    private IAudioPlayService _audioManager;
    private ISpawnOrchestrator _spawnOrchestrator;


    public void Init(IAudioPlayService audioManager, ISpawnOrchestrator spawnOrchestrator) {
        _audioManager = audioManager;
        _spawnOrchestrator = spawnOrchestrator;
    }

    public override void Tick() {
        // No implementation needed for Tick in this controller
    }

    private void OnTriggerEnter(Collider other) {
        if (other.attachedRigidbody == null)
            return;

        if (_spawnOrchestrator.IsCollideWithFish(other, out FishStatsController fish)
            && fish.IsVisible) {

            animator.Play(ANIMATION_NAME);

            if (fish.IsPlayer)
                _audioManager.PlayVFX(VFX_clip.Hydra);
        }
    }
}