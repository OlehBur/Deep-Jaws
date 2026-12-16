using UnityEngine;



public interface ISwimbaitPoolService {
    void Init(Transform poolParent);
    void UpdatePool(in float simulationDelta);
    void SpawnSwimbaitNearPlayer();
}
