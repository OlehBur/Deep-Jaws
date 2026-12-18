
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class PermamentPoolService : PoolServise, IPermamentFishPoolService {
    private GameObject[] _pufferfishPool;
    private GameObject[] _cuttlefishPool;
    private GameObject[] _dartfishPool;
    private FishStatsController[] _pufferfishPoolComp;
    private FishStatsController[] _cuttlefishPoolComp;
    private FishStatsController[] _dartfishPoolComp;
    private СuttlefishController[] _cuttlefishControllerPool;
    private Transform _weakFishSpawnPointsParent;
    private Transform _strongFishSpawnPointsParent;
    private Transform _sharkSpawnPointsParent;
    private Transform _pufferfishPointsParent;
    private Transform _cuttlefishPointsParent;

    public event Action<FishStatsController> OnFishDie;
    public event Action OnPoolInitialSpawnCompleted;
    public bool IsInitialSpawnCompleted { get; private set; } = false;

    private readonly IPlayerFishPoolService _playerPoolProvider;

    public int Count => _pufferfishPoolComp == null ?
        0 : _pufferfishPoolComp.Length + _cuttlefishPoolComp.Length + _dartfishPoolComp.Length;


    [Inject]
    public PermamentPoolService(FishPrefabsInfo fishPrefabs, IPlayerFishPoolService playerPoolProvider, IObjectResolver resolver) : base(fishPrefabs, resolver) {
        _playerPoolProvider = playerPoolProvider;
    }

    public FishStatsController GetAt(int index) {
        if (index < _pufferfishPoolComp.Length)
            return _pufferfishPoolComp[index];

        index -= _pufferfishPoolComp.Length;

        if (index < _cuttlefishPoolComp.Length)
            return _cuttlefishPoolComp[index];

        index -= _cuttlefishPoolComp.Length;

        return _dartfishPoolComp[index];
    }

    public IEnumerator<FishStatsController> GetEnumerator() {
        foreach (FishStatsController f in _pufferfishPoolComp)
            yield return f;

        foreach (FishStatsController f in _cuttlefishPoolComp)
            yield return f;

        foreach (FishStatsController f in _dartfishPoolComp)
            yield return f;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void Init(Transform fishPoolParent) {
        _fishPoolParent = fishPoolParent;

        _pufferfishPool = new GameObject[GameStaticInfo.PUFFERFISH_SPAWN_COUNT];
        _pufferfishPoolComp = new FishStatsController[GameStaticInfo.PUFFERFISH_SPAWN_COUNT];
        _cuttlefishPool = new GameObject[GameStaticInfo.CUTTLEFISH_SPAWN_COUNT];
        _cuttlefishPoolComp = new FishStatsController[GameStaticInfo.CUTTLEFISH_SPAWN_COUNT];
        _cuttlefishControllerPool = new СuttlefishController[GameStaticInfo.CUTTLEFISH_SPAWN_COUNT];
        _dartfishPool = new GameObject[GameStaticInfo.DARTFISH_SPAWN_COUNT];
        _dartfishPoolComp = new FishStatsController[GameStaticInfo.DARTFISH_SPAWN_COUNT];

        PrewarmPermamentPool(_fishPrefabs.Pufferfish, _pufferfishPool, _pufferfishPoolComp);
        PrewarmPermamentPool(_fishPrefabs.Cuttlefish, _cuttlefishPool, _cuttlefishPoolComp);
        PrewarmPermamentPool(_fishPrefabs.Dartfish, _dartfishPool, _dartfishPoolComp);
    }

    public void InitialSpawnPrefabs() {
        ////pufferfish
        //InitialSpawnPermamentFish(_fishPrefabs.Pufferfish, _pufferfishPointsParent, _pufferfishPool, _pufferfishPoolComp, GameStaticInfo.PUFFERFISH_SPAWN_COUNT);
        ////spawn cuttlefish
        //InitialSpawnPermamentFish(_fishPrefabs.Cuttlefish, _cuttlefishPointsParent, _cuttlefishPool, _cuttlefishPoolComp, GameStaticInfo.CUTTLEFISH_SPAWN_COUNT);
        ////dartfish
        //Transform spawnPoints = GetRandSpawnPointsByFishLevel(_playerPoolProvider.PlayerCurrentFish.Level);
        //InitialSpawnPermamentFish(_fishPrefabs.Dartfish, spawnPoints, _dartfishPool, _dartfishPoolComp, GameStaticInfo.DARTFISH_SPAWN_COUNT);
        IsInitialSpawnCompleted = true;
    }

    public void SetSpawnPoints(Transform weakFishSpawnPointsParent, Transform strongFishSpawnPointsParent, Transform sharkSpawnPointsParent,
        Transform pufferfishPointsParent, Transform cuttlefishPointsParent) {

        _weakFishSpawnPointsParent = weakFishSpawnPointsParent;
        _strongFishSpawnPointsParent = strongFishSpawnPointsParent;
        _sharkSpawnPointsParent = sharkSpawnPointsParent;
        _pufferfishPointsParent = pufferfishPointsParent;
        _cuttlefishPointsParent = cuttlefishPointsParent;
    }

    public void Tick() {
        for (int i = 0; i < _cuttlefishControllerPool.Length; i++)
            if (_cuttlefishPool[i].activeInHierarchy)
                _cuttlefishPoolComp[i].Tick();

        for (int i = 0; i < _dartfishPoolComp.Length; i++)
            if (_dartfishPool[i].activeInHierarchy)
                _dartfishPoolComp[i].Tick();

        for (int i = 0; i < _pufferfishPoolComp.Length; i++)
            if (_pufferfishPool[i].activeInHierarchy)
                _pufferfishPoolComp[i].Tick();
    }

    public void FixedTick() {
        for (int i = 0; i < _cuttlefishControllerPool.Length; i++)
            if (_cuttlefishPool[i].activeInHierarchy) {
                _cuttlefishControllerPool[i].FixedTick();
                _cuttlefishPoolComp[i].FixedTick();
            }

        for (int i = 0; i < _dartfishPoolComp.Length; i++)
            if (_dartfishPool[i].activeInHierarchy)
                _dartfishPoolComp[i].FixedTick();

        for (int i = 0; i < _pufferfishPoolComp.Length; i++)
            if (_pufferfishPool[i].activeInHierarchy)
                _pufferfishPoolComp[i].FixedTick();
    }

    public void LateTick() {
        for (int i = 0; i < _cuttlefishControllerPool.Length; i++)
            if (_cuttlefishPool[i].activeInHierarchy)
                _cuttlefishPoolComp[i].LateTick();

        for (int i = 0; i < _dartfishPoolComp.Length; i++)
            if (_dartfishPool[i].activeInHierarchy)
                _dartfishPoolComp[i].LateTick();

        for (int i = 0; i < _pufferfishPoolComp.Length; i++)
            if (_pufferfishPool[i].activeInHierarchy)
                _pufferfishPoolComp[i].LateTick();
    }

    public FishStatsController RentFish(FishLevel level, Vector3 pos, float progress) {
        (GameObject[] pool, FishStatsController[] compPool) = level switch {
            FishLevel.Pufferfish => (_pufferfishPool, _pufferfishPoolComp),
            FishLevel.Cuttlefish => (_cuttlefishPool, _cuttlefishPoolComp),
            FishLevel.Dartfish => (_dartfishPool, _dartfishPoolComp),
            _ => (null, null)
        };

        if (pool == null)
            return null;

        for (int i = 0; i < pool.Length; i++) {
            if (!pool[i].activeInHierarchy && !compPool[i].IsAlreadySelected) {
                compPool[i].IsAlreadySelected = true;
                pool[i].transform.position = pos;

                FishController ctrl = pool[i].GetComponent<FishController>();
                compPool[i].IsPlayer = false;
                compPool[i].CopyData(compPool[i].DefaultInfo.MaxHealth, progress);
                ctrl.ReInit();

                PrefabNamingTaging(pool[i], level, GameStaticInfo.NAME_PERMAMENT, GameStaticInfo.TAG_ENTITY);
                pool[i].SetActive(true);
                return compPool[i];
            }
        }
        return null;
    }

    public void ReturnFishToPool(FishStatsController fish) {
        fish.gameObject.SetActive(false);
        fish.IsAlreadySelected = false;
    }

    public Vector3 GetRandSpawnPosition(FishLevel level) {
        Transform spPoints = level switch {
            FishLevel.Pufferfish => _pufferfishPointsParent,
            FishLevel.Cuttlefish => _cuttlefishPointsParent,
            FishLevel.Dartfish => GetRandSpawnPointsByFishLevel(_playerPoolProvider.PlayerCurrentFish.Level),
            _ => _pufferfishPointsParent
        };

        int index = UnityEngine.Random.Range(0, spPoints.childCount);
        return spPoints.GetChild(index).position;
    }


    private void PrewarmPermamentPool(GameObject prefab, GameObject[] pool, FishStatsController[] compPool) {
        for (int i = 0; i < pool.Length; i++) {
            GameObject inst = _resolver.Instantiate(prefab, _fishPoolParent);
            FishStatsController stats = inst.GetComponent<FishStatsController>();
            stats.OnFishDie += FishDieAct;

            if (inst.TryGetComponent(out FishAnim anim))
                anim.Init();

            if (stats.Level == FishLevel.Cuttlefish && inst.TryGetComponent(out СuttlefishController cuttleController))
                _cuttlefishControllerPool[i] = cuttleController;

            pool[i] = inst;
            compPool[i] = stats;
            inst.SetActive(false);
        }
    }

    //enemy poolservice fishDieACt sim 
    private void FishDieAct(GameObject prefab, FishLevel level) {
        if (TryGetFish(prefab, out FishStatsController fish)) {
            OnFishDie?.Invoke(fish); //bubbles\skeleton partiucles
            if (fish.CurrentNode != null) {
                fish.CurrentNode.IsAlive = false;
                fish.CurrentNode.RespawnTimer = 5f;
                fish.CurrentNode.ActiveFish = null;
            }
            ReturnFishToPool(fish);
        }
    }

    /// <summary>
    /// for permanent fish that can spawn in any biome
    /// </summary>
    /// <param name="playerLvl"></param>
    /// <returns></returns>
    Transform GetRandSpawnPointsByFishLevel(FishLevel playerLvl) {
        Transform spawnPoints = playerLvl switch {
            FishLevel.SeaBass or FishLevel.Mackerel => _weakFishSpawnPointsParent,
            FishLevel.Moray or FishLevel.Lionfish or FishLevel.Barracuda => _strongFishSpawnPointsParent,
            FishLevel.HammerShark or FishLevel.TigerShark or FishLevel.WhiteShark => _sharkSpawnPointsParent,
            _ => _weakFishSpawnPointsParent,
        };
        return spawnPoints;
    }

    public void InitialSpawnPermamentFish(GameObject prefab, Transform spPoints, GameObject[] pool, FishStatsController[] fishCompPool, int maxCnt) {
        int currentInd = 0;
        int pointsMaxInd = spPoints.childCount - 1;
        int spawnPointIndex = (int)(UnityEngine.Random.value * pointsMaxInd);

        while (currentInd < maxCnt) {
            if (Vector3.Distance(_playerPoolProvider.PlayerCurrentFish.transform.position, spPoints.GetChild(spawnPointIndex).position) > GameStaticInfo.PLAYER_MAX_DISTANCE_VIEW) {
                GameObject prefabInst = pool[currentInd] = _resolver.Instantiate(prefab, spPoints.GetChild(spawnPointIndex).position /*+ RandomXZOffset()*/, Quaternion.identity, _fishPoolParent);
                FishController enemyPermControl = prefabInst.GetComponent<FishController>();
                FishStatsController fishPermament = prefabInst.GetComponent<FishStatsController>();

                PrefabNamingTaging(prefabInst, fishPermament.Level, GameStaticInfo.NAME_PERMAMENT, GameStaticInfo.TAG_ENTITY);
                enemyPermControl.ReInit();
                fishPermament.SetRandomProgress();
                fishPermament.OnFishDie += DeactivateRespawnPrefab;
                fishCompPool[currentInd] = fishPermament;
                pool[currentInd].SetActive(true);

                ++currentInd;
            }
            //try new rand spawn point
            spawnPointIndex = (int)(UnityEngine.Random.value * pointsMaxInd);
        }

        IsInitialSpawnCompleted = true;
        OnPoolInitialSpawnCompleted?.Invoke();
    }

    public bool IsSpawnPointsValid() {
        if (_weakFishSpawnPointsParent == null || _sharkSpawnPointsParent == null
            || _sharkSpawnPointsParent == null || _cuttlefishPointsParent == null || _pufferfishPointsParent == null) {
            Debug.LogWarning("Spawn points are not initialized! It is not possible to select spawn positions; call SetSpawnPoints() to resolve the issue.");
            return false;
        }

        return true;
    }

    void RespawnPermamentFish(int index, GameObject[] pool, FishStatsController[] fishCompPool, Transform spPoints) {
        if (!IsSpawnPointsValid())
            return;

        int pointsCnt = spPoints.childCount - 1;
        int spawnPointIndex = (int)(UnityEngine.Random.value * pointsCnt);
        GameObject prefabInst = pool[index];
        FishStatsController fish = fishCompPool[index];

        OnFishDie?.Invoke(fish);
        //spawn dead particles
        //if (fish.IsVisible) {
        //    fishAdditionalComponentManager.ActivateObjectFromPool(FishVFX.SkeletonParticle, fishPoolParent, fish.transform.localPosition, Vector3.one, Quaternion.identity);
        //    fishAdditionalComponentManager.ActivateObjectFromPool(FishVFX.DeadBubblesParticle, fishPoolParent, fish.transform.localPosition, Vector3.one, Quaternion.identity);
        //}

        fish.Heal(fish./*MaxHealth*/DefaultInfo.MaxHealth);//restore init parameters 
        fish.SetRandomProgress();
        prefabInst.SetActive(true);

        for (int attempt = 0; attempt <= pool.Length; attempt++) {
            if (Vector3.Distance(_playerPoolProvider.PlayerCurrentFish.transform.position, spPoints.GetChild(spawnPointIndex).position) > GameStaticInfo.PLAYER_MAX_DISTANCE_VIEW) {
                pool[index].transform.position = spPoints.GetChild(spawnPointIndex).position;

                return;
            }

            //try new rand spawn point
            spawnPointIndex = (int)(UnityEngine.Random.value * pointsCnt);
        }

    }

    private void DeactivateRespawnPrefab(GameObject prefab, FishLevel level) {
        int visIndex;
        //if (isPlayer)
        //Debug.LogWarning("Player died on level: " + level);

        switch (level) {
            case FishLevel.Pufferfish:
            visIndex = Array.IndexOf(_pufferfishPool, prefab);
            if (visIndex < 0)// if prefab not in pool, exit from method
                return;
            RespawnPermamentFish(visIndex, _pufferfishPool, _pufferfishPoolComp, _pufferfishPointsParent);
            break;

            case FishLevel.Cuttlefish:
            visIndex = Array.IndexOf(_cuttlefishPool, prefab);
            if (visIndex < 0)
                return;
            RespawnPermamentFish(visIndex, _cuttlefishPool, _cuttlefishPoolComp, _cuttlefishPointsParent);
            break;

            case FishLevel.Dartfish:
            visIndex = Array.IndexOf(_dartfishPool, prefab);
            if (visIndex < 0)
                return;
            Transform spawnPoints = GetRandSpawnPointsByFishLevel(_playerPoolProvider.PlayerCurrentFish.Level);
            RespawnPermamentFish(visIndex, _dartfishPool, _dartfishPoolComp, spawnPoints);
            break;
        }
    }

    public bool TryGetFish(GameObject fishObject, out FishStatsController fish) {
        if (TryGetPermamentFish(_pufferfishPool, _pufferfishPoolComp, fishObject, out fish)
            || TryGetPermamentFish(_dartfishPool, _dartfishPoolComp, fishObject, out fish)
            || TryGetPermamentFish(_cuttlefishPool, _cuttlefishPoolComp, fishObject, out fish))
            return true;

        return false;
    }

    bool TryGetPermamentFish(GameObject[] arrayObj, FishStatsController[] arrayComp, GameObject fishObject, out FishStatsController fish) {
        int index = Array.IndexOf(arrayObj, fishObject);
        if (index < 0) {
            fish = null;
            return false;
        }
        else {
            fish = arrayComp[index];
            return true;
        }
    }

    public void OnDestroy() {
        foreach (FishStatsController f in _pufferfishPoolComp)
            f.OnFishDie -= DeactivateRespawnPrefab;
        foreach (FishStatsController f in _cuttlefishPoolComp)
            f.OnFishDie -= DeactivateRespawnPrefab;
        foreach (FishStatsController f in _dartfishPoolComp)
            f.OnFishDie -= DeactivateRespawnPrefab;
    }
}
