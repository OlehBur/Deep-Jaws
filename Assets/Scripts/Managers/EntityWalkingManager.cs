using System.Collections.Generic;
using UnityEngine;



public class EntityWalkingManager : ParentsControllerManager<EntityWalking> {
    //[SerializeField] Transform[] modelsParent;

    //private readonly List<EntityWalking> _entitiesVisual = new();

    //void Awake() {
    //    foreach (Transform model in modelsParent)
    //        foreach (Transform possiblyEntity in model)
    //            if (possiblyEntity.TryGetComponent(out EntityWalking ew)) {
    //                ew.Init();
    //                _entitiesVisual.Add(ew);
    //            }
    //}

    //// Update is called once per frame
    //void Update() {
    //    foreach (EntityWalking ew in _entitiesVisual)
    //        if (ew.gameObject.activeInHierarchy)
    //            ew.Tick();
    //}
    protected override void InitializeController(EntityWalking controller) {
        controller.Init();
    }
}
