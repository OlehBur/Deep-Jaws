using UnityEngine;
using System.Collections.Generic;


public abstract class ControllerManager<T> : MonoBehaviour
    where T : BaseController {
    private readonly List<T> _controllers = new();

    private void Awake() {
        foreach (T controller in CollectControllers()) {
            if (controller != null && !_controllers.Contains(controller))
                _controllers.Add(controller);
        }
    }

    private void Start() {
        foreach (T controller in _controllers)
            InitializeController(controller);
    }

    private void Update() {
        foreach (T controller in _controllers) {
            if (controller != null && controller.gameObject.activeInHierarchy)
                controller.Tick();
        }
    }

    protected abstract IEnumerable<T> CollectControllers();

    protected abstract void InitializeController(T controller);
}