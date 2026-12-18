using UnityEngine;
using VContainer;



public class HydrasManager : ChildrenControllerManager<HydraController> {
    [Inject] private readonly IAudioPlayService _audioManager;
    [Inject] private readonly ISpawnOrchestrator _spawnOrchestrator;


    protected override void InitializeController(HydraController controller) {
        controller.Init(_audioManager, _spawnOrchestrator);
    }
}
