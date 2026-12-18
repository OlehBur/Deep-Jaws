# Deep Jaws (Unity 3D)

A high-performance 3D underwater action game developed and published independently on Google Play, featuring cross-platform support (Android & Google Play Games on PC). 

This repository showcases a clean, decoupled service-based architecture utilizing **VContainer (Dependency Injection)**, custom URP shaders, and strict optimization practices. 

*Note: The core architecture has been successfully refactored to a decoupled, service-based VContainer structure. Some minor legacy utilities and helper scripts are undergoing ongoing incremental cleanup.*

<img width="672" height="378" alt="Movie_108-ezgif com-resize" src="https://github.com/user-attachments/assets/256ec64b-5306-4bea-9df3-513ce70780fd" />

---

## Architecture & Naming Conventions

To maintain a scalable and modular codebase, the project follows strict naming conventions and architectural patterns:

* **`*Info` (Data Containers):** Read-only `ScriptableObject` configurations designed to store static game data and parameters safely without runtime modification.
* **`*Service` (Core Services):** Pure C# classes containing business logic and data processing. They are instantiated and injected across the project via VContainer.
* **`*LifetimeScope` (Dependency Injection Scopes):** VContainer scopes (Root and Scene-specific) responsible for wiring dependencies, bootstrapping, and initializing Entry Points.
- **`*Controller` (Gameplay Controllers):** Lightweight `MonoBehaviour` components attached to world objects to handle direct, localized gameplay behavior. Controllers with manager-driven updates inherit from `BaseController` and implement `Tick()`. Each controller defines its own `Init()` method according to its required dependencies.
- **`*Manager` (Global/Scene Managers):** Specialized `MonoBehaviour` systems responsible for coordinating gameplay controllers, overarching game loops, audio pipelines, effect pooling, and global state management. Managers responsible for groups of controllers should use the shared generic manager architecture to avoid duplicating lifecycle logic.
* **`*Wnd` (UI Window Controllers):** Dedicated UI panel controllers that manage view bindings, open/close animations, and panel state logic through a robust base class.
* **`*View` (UI Components):** Low-level UI elements and modular interface components.
* **`*Wrapper` (Serializable Component Groups):** Lightweight `[System.Serializable]` classes used to group related Inspector references (UI elements, colliders, transforms) into clean, collapsible structures without bloating parent scripts.

### Controller Lifecycle Architecture

Managers that initialize and update collections of gameplay controllers follow a reusable generic architecture based on inheritance, polymorphism, and the Template Method pattern.

**Core Classes:**
- **`BaseController`:** Abstract `MonoBehaviour` defining the shared `Tick()` contract. Concrete controllers implement their own `Init()` methods with type-specific dependencies.
- **`ControllerManager<T>`:** Abstract generic manager responsible for the shared controller lifecycle:
  - Collects controllers during `Awake()` using `CollectControllers()`.
  - Initializes controllers during `Start()` using `InitializeController(T controller)`.
  - Calls `Tick()` during `Update()` only for active controllers.
  - Prevents duplicate controller registrations.
- **`ChildrenControllerManager<T>`:** Specialized manager that automatically collects controllers from its immediate child `Transform` objects.
- **`ParentsControllerManager<T>`:** Specialized manager that collects controllers from the immediate children of explicitly assigned parent `Transform` references.

**Implementation Rules:**
1. Concrete controllers must inherit from `BaseController` and implement `Tick()`.
2. Controllers define their own `Init()` signatures based on their dependencies. A universal initialization signature is not required.
3. Group managers must inherit from `ChildrenControllerManager<T>`, `ParentsControllerManager<T>`, or directly from `ControllerManager<T>` when custom collection logic is needed.
4. Concrete managers implement `InitializeController(T controller)` to provide controller-specific initialization and dependencies.
5. Override `CollectControllers()` only when the existing collection strategies do not satisfy the requirements.
6. Do not duplicate controller discovery, initialization loops, or update loops in concrete managers.
7. Controller collections are built once during `Awake()`. Dynamically created controllers require explicit registration or a dedicated refresh mechanism.
8. Ensure dependencies are available before controller initialization in `Start()`.