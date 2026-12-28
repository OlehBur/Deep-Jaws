using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;


public static class EnemyPoolExtensions {
    public static GameObject Get(this GameObject[,] pool, FishLevel level, int index)
        => pool[(int)level, index];
    public static GameObject Set(this GameObject[,] pool, FishLevel level, int index, GameObject value)
        => pool[(int)level, index] = value;
    public static FishStatsController Get(this FishStatsController[,] pool, FishLevel level, int index)
        => pool[(int)level, index];
    public static FishStatsController Set(this FishStatsController[,] pool, FishLevel level, int index, FishStatsController value)
        => pool[(int)level, index] = value;
}


public class EnemyPoolService : PoolServise, IEnemyFishPoolService {
    private GameObject[,] _enemyPool;
    private FishStatsController[,] _enemyPoolComp;
    private Transform _weakFishSpawnPointsParent;
    private Transform _strongFishSpawnPointsParent;
    private Transform _sharkSpawnPointsParent;

    public event Action<FishStatsController> OnFishDie;
    public event Action OnPoolInitialSpawnCompleted;
    public bool IsInitialSpawnCompleted { get; private set; } = false;

    private readonly IPlayerFishPoolService _playerPoolProvider;
    private readonly List<Transform> _allSpawnPoints = new();

    private static readonly float[] SPAWN_WEIGHTS_EASY = { .5f, .35f, .15f };
    private static readonly float[] SPAWN_WEIGHTS_EASY_START = { .65f, .33f, .02f };
    private static readonly float[] SPAWN_WEIGHTS_MEDIUM = { .4f, .4f, .2f };
    private static readonly float[] SPAWN_WEIGHTS_HARD = { .34f, .33f, .33f };

    private int _levels;
    private int _perLevel;
    public int Count => _levels * _perLevel;


    [Inject]
    public EnemyPoolService(IPlayerFishPoolService playerPoolProvider, FishPrefabsInfo fishPrefabs, IObjectResolver resolver) : base(fishPrefabs, resolver) {
        _playerPoolProvider = playerPoolProvider;
    }

    public FishStatsController GetAt(int index) {
        int level = index / _perLevel;
        int idx = index % _perLevel;

        return _enemyPoolComp[level, idx];
    }

    public IEnumerator<FishStatsController> GetEnumerator() {
        for (int l = 0; l < _levels; l++)
            for (int i = 0; i < _perLevel; i++)
                yield return _enemyPoolComp[l, i];
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public static IEnumerable<(FishLevel level, int index)> EnumerateEnemies() {
        for (FishLevel level = FishLevel.Crab; level <= GameStaticInfo.MAX_FISH_LEVEL; level++) {
            for (int i = 0; i < GameStaticInfo.ENEMY_POOL_SIZE; i++) {
                yield return (level, i);
            }
        }
    }

    public void Init(Transform fishPoolParent) {
        _fishPoolParent = fishPoolParent;
        _savedWorldData = ProgressSaver.LoadWorldData();
        _enemyPool = new GameObject[GameStaticInfo.ENEMY_LEVELS_POOL_SIZE, GameStaticInfo.ENEMY_POOL_SIZE];
        _enemyPoolComp = new FishStatsController[GameStaticInfo.ENEMY_LEVELS_POOL_SIZE, GameStaticInfo.ENEMY_POOL_SIZE];
        GameObject prefab;
        FishStatsController enemyFish;

        foreach (var (level, index) in EnumerateEnemies()) {
            prefab = _resolver.Instantiate(_fishPrefabs.GetFishPrefabByType(level), _fishPoolParent);
            _enemyPool.Set(level, index, prefab);
            enemyFish = prefab.GetComponent<FishStatsController>();
            _enemyPoolComp.Set(level, index, enemyFish);
            enemyFish.OnFishDie += FishDieAct;

            if (prefab.TryGetComponent(out FishAnim fishAnim))
                fishAnim.Init();

            prefab.SetActive(false);
        }
        //Debug.LogWarning("mega pool enable and spawn disable");

        _levels = _enemyPoolComp.GetLength(0);
        _perLevel = _enemyPoolComp.GetLength(1);
    }

    public void FixedTick() {
        foreach (var (level, i) in EnumerateEnemies()) {
            FishStatsController enemyFish = _enemyPoolComp.Get(level, i);
            if (enemyFish != null && enemyFish.gameObject.activeInHierarchy)
                enemyFish.FixedTick();
        }
    }

    public void Tick() {
        foreach (var (level, i) in EnumerateEnemies()) {
            FishStatsController enemyFish = _enemyPoolComp.Get(level, i);
            if (enemyFish != null && enemyFish.gameObject.activeInHierarchy)
                enemyFish.Tick();
        }
    }

    public void LateTick() {
        foreach (var (level, i) in EnumerateEnemies()) {
            FishStatsController enemyFish = _enemyPoolComp.Get(level, i);
            if (enemyFish != null && enemyFish.gameObject.activeInHierarchy)
                enemyFish.LateTick();
        }
    }

    public void SetSpawnPoints(Transform weakFishSpawnPointsParent, Transform strongFishSpawnPointsParent, Transform sharkSpawnPointsParent) {
        _weakFishSpawnPointsParent = weakFishSpawnPointsParent;
        _strongFishSpawnPointsParent = strongFishSpawnPointsParent;
        _sharkSpawnPointsParent = sharkSpawnPointsParent;

        _allSpawnPoints.Clear();
        AddChildrenToList(_weakFishSpawnPointsParent);
        AddChildrenToList(_strongFishSpawnPointsParent);
        AddChildrenToList(_sharkSpawnPointsParent);
    }

    private void AddChildrenToList(Transform parent) {
        if (parent == null)
            return;
        for (int i = 0; i < parent.childCount; i++)
            _allSpawnPoints.Add(parent.GetChild(i));
    }

    public void InitialSpawnPrefabs() {
        IsInitialSpawnCompleted = true;
        OnPoolInitialSpawnCompleted?.Invoke();
    }

    public FishStatsController RentFish(FishLevel level, Vector3 pos, float progress) {
        GameObject enemyPrefab = GetFishFromPool(level, out int index);
        if (enemyPrefab == null)
            return null; //in case more fish inside visible raius

        enemyPrefab.transform.position = pos;

        FishController enemyControl = enemyPrefab.GetComponent<FishController>();
        FishStatsController enemyFish = _enemyPoolComp.Get(level, index);
        enemyFish.IsPlayer = false;
        enemyFish.CopyData(enemyFish.DefaultInfo.MaxHealth, progress);
        //enemyFish.SetRandomProgress();
        //Debug.LogWarning("turn random progress back");
        enemyControl.ReInit();

        PrefabNamingTaging(enemyPrefab, enemyFish.Level, GameStaticInfo.NAME_ENEMY, GameStaticInfo.TAG_ENTITY);
        enemyPrefab.SetActive(true);

        return enemyFish;
    }

    public void ReturnFishToPool(FishStatsController fish) {
        fish.gameObject.SetActive(false);
        fish.IsAlreadySelected = false;//witout OnFishDie call
    }

    void SpawnEnemyFish(FishLevel lvl, int index, bool isRandomPos = false) {
        GameObject enemyPrefab = GetFishFromPool(lvl, out _);
        enemyPrefab.transform.position = GetRandSpawnPosition(lvl, isRandomPos);

        FishController enemyControl = enemyPrefab.GetComponent<FishController>();
        FishStatsController enemyFish = _enemyPoolComp.Get(lvl, index);//enemyPrefab.GetComponent<Fish>();
        enemyFish.IsPlayer = false;
        enemyFish.SetRandomProgress();
        enemyControl.ReInit();

        PrefabNamingTaging(enemyPrefab, enemyFish.Level, GameStaticInfo.NAME_ENEMY, GameStaticInfo.TAG_ENTITY);

        enemyPrefab.SetActive(true);
    }

    public bool IsSpawnPointsValid() {
        if (_weakFishSpawnPointsParent == null || _strongFishSpawnPointsParent == null || _sharkSpawnPointsParent == null) {
            Debug.LogWarning("Spawn points are not initialized! Call SetSpawnPoints() to resolve the issue.");
            return false;
        }
        return true;
    }

    public Vector3 GetRandSpawnPosition(FishLevel lvl, bool isRandomPos = false) {//mwx lvl - 9
                                                                                  //const float MAX_DISTANCE_FROM_PLAYER = 200f; //to avoid spawn too far to player
        const float SPAWN_POINTS_WEIGHT = 0.33f; //to get index in range [0; 2] for spawn points
        const float WEIGHT_FIXER = 0.01f; //to control some fish spawn points distribution
        int currentSpawnPointIndex = (int)((int)lvl * SPAWN_POINTS_WEIGHT + WEIGHT_FIXER);

        if (!IsSpawnPointsValid())
            return Vector3.zero;

        Transform preferredPoints = currentSpawnPointIndex switch {
            0 => _weakFishSpawnPointsParent,
            1 => _strongFishSpawnPointsParent,
            2 => _sharkSpawnPointsParent,
            _ => _weakFishSpawnPointsParent
        };

        if (isRandomPos || _playerPoolProvider.PlayerCurrentFish == null) {
            int randIdx = UnityEngine.Random.Range(0, preferredPoints.childCount);
            return preferredPoints.GetChild(randIdx).position + GameStaticInfo.RandomXZOffset();
        }

        Vector3 playerPos = _playerPoolProvider.PlayerCurrentFish.transform.position;
        float minDist = GameStaticInfo.PLAYER_MAX_DISTANCE_VIEW;
        float maxDist = GameStaticInfo.PLAYER_MAX_DISTANCE_ACTIVITY;

        //in target biome aroind player
        if (TryFindPointInRing(preferredPoints, playerPos, minDist, maxDist, 20, out Vector3 foundPos)) 
            return foundPos;

        // Fallback, if plauer far from target biome - get any near point
        if (TryFindPointInRing(_allSpawnPoints, playerPos, minDist, maxDist, 30, out foundPos)) 
            return foundPos;

        //in some alien case - absolutely randiom
        int fallbackIdx = UnityEngine.Random.Range(0, _allSpawnPoints.Count);
        return _allSpawnPoints[fallbackIdx].position + GameStaticInfo.RandomXZOffset();
    }

    private bool TryFindPointInRing(Transform pointsParent, Vector3 center, float minDist, float maxDist, int attempts, out Vector3 result) {
        result = Vector3.zero;
        int count = pointsParent.childCount;
        if (count == 0)
            return false;

        float minSqr = minDist * minDist;
        float maxSqr = maxDist * maxDist;

        for (int i = 0; i < attempts; i++) {
            Vector3 pos = pointsParent.GetChild(UnityEngine.Random.Range(0, count)).position;
            float distSqr = (pos - center).sqrMagnitude;
            if (distSqr >= minSqr && distSqr <= maxSqr) {
                result = pos + GameStaticInfo.RandomXZOffset();
                return true;
            }
        }
        return false;
    }

    private bool TryFindPointInRing(List<Transform> pointsList, Vector3 center, float minDist, float maxDist, int attempts, out Vector3 result) {
        result = Vector3.zero;
        int count = pointsList.Count;
        if (count == 0)
            return false;

        float minSqr = minDist * minDist;
        float maxSqr = maxDist * maxDist;

        for (int i = 0; i < attempts; i++) {
            Vector3 pos = pointsList[UnityEngine.Random.Range(0, count)].position;
            float distSqr = (pos - center).sqrMagnitude;
            if (distSqr >= minSqr && distSqr <= maxSqr) {
                result = pos + GameStaticInfo.RandomXZOffset();
                return true;
            }
        }
        return false;
    }

    GameObject GetFishFromPool(FishLevel level, out int index) {
        index = -1;

        for (int i = 0; i < GameStaticInfo.ENEMY_POOL_SIZE; i++) {
            //Debug.Log(level);
            GameObject obj = _enemyPool.Get(level, i);

            if (!obj.activeInHierarchy && !_enemyPoolComp.Get(level, i).IsAlreadySelected) {

                index = i;
                _enemyPoolComp.Get(level, i).IsAlreadySelected = true;

                return obj;
            }
        }
        return null;
    }

    public bool TryGetFish(GameObject fishObject, out FishStatsController fish) {
        fish = null;

        foreach (var (level, i) in EnumerateEnemies())
            if (_enemyPool.Get(level, i) == fishObject) {
                fish = _enemyPoolComp.Get(level, i);
                return true;
            }

        return false;
    }

    void FishDieAct(GameObject gameObject, FishLevel level) {
        int prefabIndex = GetObjIndexFromPool(level, gameObject);

        if (prefabIndex >= 0) {
            FishStatsController enemyFish = _enemyPoolComp.Get(level, prefabIndex);

            OnFishDie?.Invoke(enemyFish);

            if (enemyFish.CurrentNode != null) {
                enemyFish.CurrentNode.IsAlive = false;
                enemyFish.CurrentNode.RespawnTimer = 3f;
                enemyFish.CurrentNode.ActiveFish = null;
            }
            ReturnFishToPool(enemyFish);
        }
        //else
        //    Debug.LogWarning($"{gameObject.name} out of array pool", gameObject);
    }

    int GetObjIndexFromPool(FishLevel level, GameObject obj) {
        for (int i = 0; i < GameStaticInfo.ENEMY_POOL_SIZE; i++) {
            if (_enemyPool.Get(level, i) == obj)
                return i;
        }

        return -1;
    }

    public void RespawnEnemy(FishStatsController currentFish, int index) {//Attempted to realize spawn by weight respawn
        //spawn die particles
        OnFishDie?.Invoke(currentFish);

        FishLevel currnentRandLvl = GetRandSpawnLevel();
        SpawnEnemyFish(currnentRandLvl, index, false);
    }

    public FishLevel GetRandSpawnLevel() {
        FishLevel playerLvl = _playerPoolProvider.PlayerCurrentFish.Level;

        const int ALLOWED_LVLS_CNT = 3;
        int[] allowedLevels = new int[ALLOWED_LVLS_CNT] {
            Math.Max((int) playerLvl - 1, 0),
            (int) playerLvl,
            Math.Min((int)playerLvl + 1, (int)GameStaticInfo.MAX_FISH_LEVEL)
        };
        float random = UnityEngine.Random.value;//0 to 1
        float currentWeight = 0f;
        float[] spawnWeight = (playerLvl == FishLevel.SeaBass) ?
            SPAWN_WEIGHTS_EASY_START : SPAWN_WEIGHTS_EASY;//easy enemies for beginner players
                                                          //weight by gamemode

        if (IGameModeController.CurrentMode == GameMode.None) {
            Debug.LogWarning("Activate fast game scene start!");

            if (ProgressSaver.IsWorldDataExist)
                IGameModeController.GamemodeInitSet(ProgressSaver.LoadWorldData().gameMode);

            if (IGameModeController.CurrentMode == GameMode.None) {
                IGameModeController.GamemodeInitSet(GameMode.Easy);
                Debug.LogWarning("Gamemode selection System doesnt work properly!");
            }
        }
        spawnWeight = IGameModeController.CurrentMode switch {
            GameMode.Easy => spawnWeight,
            GameMode.Medium => SPAWN_WEIGHTS_MEDIUM,
            GameMode.Hard => SPAWN_WEIGHTS_HARD,
            _ => SPAWN_WEIGHTS_EASY,
        };

        for (int i = 0; i < ALLOWED_LVLS_CNT; i++) {
            currentWeight += spawnWeight[i];

            if (random < currentWeight)
                return (FishLevel)allowedLevels[i];
        }

        return (FishLevel)allowedLevels[0];
    }

    public void OnDestroy() {
        foreach (var (level, i) in EnumerateEnemies()) {
            FishStatsController enemyFish = _enemyPoolComp.Get(level, i);

            if (enemyFish != null)
                enemyFish.OnFishDie -= FishDieAct;
        }
    }
}
