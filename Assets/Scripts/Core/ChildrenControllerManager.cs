using System.Collections.Generic;
using UnityEngine;



public abstract class ChildrenControllerManager<T> : ControllerManager<T>
    where T : BaseController {
    protected override IEnumerable<T> CollectControllers() {
        foreach (Transform child in transform) {
            if (child.TryGetComponent(out T controller))
                yield return controller;
            else
                Debug.LogWarning(
                    $"{child.name} doesn't have {typeof(T).Name}",
                    child
                );
        }
    }
}