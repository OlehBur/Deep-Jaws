using UnityEngine;


public interface IEnemyFishPoolService : IFishPoolService {
    //void RespawnAllEnemies();
    void RespawnEnemy(FishStatsController currentFish, int index);
    //void SetPlayerProvider(IPlayerPoolService _playerSpawnService);
    void SetSpawnPoints(Transform weakFishSpawnPointsParent, Transform strongFishSpawnPointsParent, Transform sharkSpawnPointsParent);
    //bool IsPlayerPoolProviderValid();
    bool IsSpawnPointsValid();

    FishStatsController RentFish(FishLevel level, Vector3 pos, float progress);
    void ReturnFishToPool(FishStatsController fish);
    FishLevel GetRandSpawnLevel();
    Vector3 GetRandSpawnPosition(FishLevel lvl, bool isRandomPos = false);
}
