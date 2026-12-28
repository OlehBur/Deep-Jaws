using UnityEngine;


public class HotSpringsManager : ChildrenControllerManager<HotSpringController> {
    protected override void InitializeController(HotSpringController controller) {
        controller.Init();
    }
}
