using UnityEngine;

public interface ISpawnOrchestrator {
    bool TryGetFish(GameObject fishObject, out FishStatsController fish);
    bool IsCollideWithFish(Collider possibleMouth, out FishStatsController fish, bool isNeedMouthCollision = true);
}