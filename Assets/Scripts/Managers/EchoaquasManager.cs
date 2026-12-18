using UnityEngine;
using VContainer;



public class EchoaquasManager : ChildrenControllerManager<EchoaquaController> {
    //private EchoaquaController[] _echoaquas;

    [Inject] private readonly IAudioPlayService _audioManager;

    protected override void InitializeController(
        EchoaquaController controller) {
        controller.Init(_audioManager);
    }
    //private void Awake() {
    //    _echoaquas = new EchoaquaController[transform.childCount];
    //    for (int i = 0; i < transform.childCount; i++)
    //        if (transform.GetChild(i).TryGetComponent(out EchoaquaController echoaqua))
    //            _echoaquas[i] = echoaqua;
    //        else
    //            Debug.LogWarning("Echoaqua object doesnt have EchoaquaController.", transform.GetChild(i));
    //}

    //void Start() {
    //    foreach (EchoaquaController ec in _echoaquas)
    //        ec.Init(_audioManager);
    //}

    //void Update() {
    //    foreach (EchoaquaController ec in _echoaquas)
    //        if (ec.gameObject.activeInHierarchy)
    //            ec.Tick();
    //}
}
