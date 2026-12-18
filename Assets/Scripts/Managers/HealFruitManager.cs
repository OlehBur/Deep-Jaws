using UnityEngine;

public class HealFruitManager : ParentsControllerManager<HealerFruitController> {
    protected override void InitializeController(HealerFruitController controller) {
        controller.Init();
    }
}
