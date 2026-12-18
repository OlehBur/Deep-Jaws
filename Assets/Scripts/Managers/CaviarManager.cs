using UnityEngine;
using VContainer;



public class CaviarManager : ChildrenControllerManager<CaviarController> {
    [Inject] private readonly IPlayerFishPoolService _playeyPoolService;
    [Inject] private readonly ISpawnOrchestrator _spawnOrchestrator;
    [Inject] private readonly IGPGManager _gpgManager;
    //private CaviarController[] caviars;


    protected override void InitializeController(
    CaviarController controller) {
        controller.Init(_playeyPoolService, _spawnOrchestrator, _gpgManager);
    }

    //private void Awake() {
    //    caviars = new CaviarController[transform.childCount];

    //    for (int i = 0; i < caviars.Length; i++)
    //        if (transform.GetChild(i).TryGetComponent(out CaviarController caviar))
    //            caviars[i] = caviar;
    //        else
    //            Debug.LogWarning("Caviar object doesnt have CaviarController ", transform.GetChild(i).gameObject);
    //}

    //void Start() {
    //    foreach (CaviarController c in caviars)
    //        c.Init(_playeyPoolService, _spawnOrchestrator, _gpgManager);
    //}

    //// Update is called once per frame
    //void Update() {
    //    foreach (CaviarController c in caviars)
    //        c.Tick();
    //}
}
