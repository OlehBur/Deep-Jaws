using System;
using System.Collections.Generic;
using UnityEngine;


public interface IFishPoolService : IEnumerable<FishStatsController> {
    event Action<FishStatsController> OnFishDie;
    event Action OnPoolInitialSpawnCompleted;

    bool IsInitialSpawnCompleted { get; }
    int Count { get; }
    FishStatsController GetAt(int index);

    void Init(Transform poolParent);
    void InitialSpawnPrefabs();
    void Tick();
    void FixedTick();
    void LateTick();
    bool TryGetFish(GameObject fishObject, out FishStatsController fish);

    void OnDestroy();
}

