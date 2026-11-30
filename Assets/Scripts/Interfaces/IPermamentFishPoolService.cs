using UnityEngine;


public interface IPermamentFishPoolService : IFishPoolService {
    void SetSpawnPoints(Transform weakFishSpawnPointsParent, Transform strongFishSpawnPointsParent,
            Transform sharkSpawnPointsParent, Transform pufferfishPointsParent, Transform cuttlefishPointsParent);
    bool IsSpawnPointsValid();
    public FishStatsController RentFish(FishLevel level, Vector3 pos, float progress);
    public void ReturnFishToPool(FishStatsController fish);
    public Vector3 GetRandSpawnPosition(FishLevel level);
}