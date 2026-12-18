using UnityEngine;
using System.Collections.Generic;



public abstract class ParentsControllerManager<T> : ControllerManager<T>
    where T : BaseController {
    [SerializeField] private Transform[] _parents;

    protected override IEnumerable<T> CollectControllers() {
        foreach (Transform parent in _parents) {
            if (parent == null)
                continue;

            foreach (Transform child in parent) {
                if (child.TryGetComponent(out T controller))
                    yield return controller;
            }
        }
    }
}