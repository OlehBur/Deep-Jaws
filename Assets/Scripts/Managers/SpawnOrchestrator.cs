using System.Collections.Generic;
using UnityEngine;
using VContainer;




public class SpawnOrchestrator : MonoBehaviour, ISpawnOrchestrator {
    [Inject] private readonly IVFXPoolService _vfxPoolManager;
    [Inject] private readonly IAudioPlayService _audioPlayService;
    [Inject] private readonly IPlayerFishPoolService _playerSpawnService;
    [Inject] private readonly IEnemyFishPoolService _enemyPoolService;
    [Inject] private readonly IPermamentFishPoolService _permamentFishPoolService;
    [Inject] private readonly ISwimbaitPoolService _swimbaitPoolService;
    [Inject] private readonly IGPGManager _gpgManager;

    [SerializeField] Transform fishPoolParent;
    [SerializeField] Transform weakFishSpawnPointsParent;
    [SerializeField] Transform strongFishSpawnPointsParent;
    [SerializeField] Transform sharkSpawnPointsParent;
    [SerializeField] Transform pufferSpawnPointsParent;
    [SerializeField] Transform cuttleSpawnPointsParent;

    private readonly List<FishWorldData> _worldNodes = new();
    private float _simulationTimer = 0f;
    private const float SIMULATION_INTERVAL = 0.2f;



    public void Start() {
        //init
        _playerSpawnService.Init(fishPoolParent);
        _permamentFishPoolService.Init(fishPoolParent);
        _enemyPoolService.Init(fishPoolParent);
        _swimbaitPoolService.Init(fishPoolParent);
        _enemyPoolService.SetSpawnPoints(weakFishSpawnPointsParent, strongFishSpawnPointsParent, sharkSpawnPointsParent);
        _permamentFishPoolService.SetSpawnPoints(weakFishSpawnPointsParent, strongFishSpawnPointsParent, sharkSpawnPointsParent, pufferSpawnPointsParent, cuttleSpawnPointsParent);

        //first spawns
        _playerSpawnService.InitialSpawnPrefabs();
        _permamentFishPoolService.InitialSpawnPrefabs();
        _enemyPoolService.InitialSpawnPrefabs();

        GenerateWorldNodes();

        _playerSpawnService.OnPlayerLVLup += CheckPlayerLvlAchievements;//if current player respawn not called from save, check achievements maybe new lvl reached 
        _playerSpawnService.OnPlayerRespawn += HandlePlayerRespawn;

        _permamentFishPoolService.OnFishDie += EnemyFishSpawnDeadParticles;
        _enemyPoolService.OnFishDie += EnemyFishSpawnDeadParticles;

#if UNITY_ANDROID
        if (IGameModeController.CurrentMode == GameMode.Hard)
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_the_hard_way);
#endif
    }

    private void Update() {
        _simulationTimer += DJTime.DeltaTime;
        if (_simulationTimer >= SIMULATION_INTERVAL) {
            _simulationTimer = 0f;
            UpdateWorldSimulation();
        }

        _playerSpawnService.Tick();
        _permamentFishPoolService.Tick();
        _enemyPoolService.Tick();
    }

    private void FixedUpdate() {
        _playerSpawnService.FixedTick();
        _permamentFishPoolService.FixedTick();
        _enemyPoolService.FixedTick();
    }

    private void LateUpdate() {
        _playerSpawnService.LateTick();
        _permamentFishPoolService.LateTick();
        _enemyPoolService.LateTick();
    }

    private void GenerateWorldNodes() {
        _worldNodes.Clear();

        for (int i = 0; i < GameStaticInfo.WORLD_ENEMY_NODES_COUNT; i++) {
            FishLevel lvl = _enemyPoolService.GetRandSpawnLevel();
            _worldNodes.Add(new FishWorldData {
                Level = lvl,
                IsPermanent = false,
                Position = _enemyPoolService.GetRandSpawnPosition(lvl, true),
                Progress = Random.value,
                IsAlive = true
            });
        }

        AddPermanentNodes(FishLevel.Pufferfish, GameStaticInfo.PUFFERFISH_SPAWN_COUNT);
        AddPermanentNodes(FishLevel.Cuttlefish, GameStaticInfo.CUTTLEFISH_SPAWN_COUNT);
        AddPermanentNodes(FishLevel.Dartfish, GameStaticInfo.DARTFISH_SPAWN_COUNT);
    }

    private void AddPermanentNodes(FishLevel level, int count) {
        for (int i = 0; i < count; i++) {
            _worldNodes.Add(new FishWorldData {
                Level = level,
                IsPermanent = true,
                Position = _permamentFishPoolService.GetRandSpawnPosition(level),
                Progress = Random.value,
                IsAlive = true
            });
        }
    }

    private FishStatsController RentFromAppropriatePool(FishWorldData node) {
        if (node.IsPermanent)
            return _permamentFishPoolService.RentFish(node.Level, node.Position, node.Progress);
        else
            return _enemyPoolService.RentFish(node.Level, node.Position, node.Progress);
    }

    private void ReturnToAppropriatePool(FishStatsController fish, bool isPermanent) {
        if (isPermanent)
            _permamentFishPoolService.ReturnFishToPool(fish);
        else
            _enemyPoolService.ReturnFishToPool(fish);
    }

    // respawn after respawntimer
    private void RespawnVirtualNode(FishWorldData node) {
        node.IsAlive = true;
        node.Progress = Random.value;

        if (node.IsPermanent) {//same stats, but new pos
            node.Position = _permamentFishPoolService.GetRandSpawnPosition(node.Level);
        }
        else {
            //dynamic level & pos
            node.Level = _enemyPoolService.GetRandSpawnLevel();
            node.Position = _enemyPoolService.GetRandSpawnPosition(node.Level, false);
        }
    }

    // upd world after player lvl changing
    private void HandlePlayerRespawn(FishStatsController playerFish, bool isDie) {
        SpawnPlayerSpawnParticles(playerFish, isDie);

        FishLevel playerLvl = playerFish.Level;
        for (int i = 0; i < _worldNodes.Count; i++) {
            var node = _worldNodes[i];

            // if regular entity && no visual active & level not valid to player 
            if (node.ActiveFish == null) {
                if (!node.IsPermanent) {
                    if (isDie || Mathf.Abs((int)node.Level - (int)playerLvl) > 1) {
                        node.Level = _enemyPoolService.GetRandSpawnLevel();
                        node.Position = _enemyPoolService.GetRandSpawnPosition(node.Level, false);
                    }
                }
                else if (isDie && node.IsPermanent) {
                    // back permFish to curren player biom
                    if (node.Level == FishLevel.Dartfish)
                        node.Position = _permamentFishPoolService.GetRandSpawnPosition(FishLevel.Dartfish);
                    if (node.Level == FishLevel.Pufferfish)
                        node.Position = _permamentFishPoolService.GetRandSpawnPosition(FishLevel.Pufferfish);
                }
            }
        }
    }

    private void UpdateWorldSimulation() {
        if (_playerSpawnService.PlayerCurrentFish == null)
            return;

        _swimbaitPoolService.UpdatePool(SIMULATION_INTERVAL);

        Vector3 playerPos = _playerSpawnService.PlayerCurrentFish.Rb.position;
        float activeDistSqr = GameStaticInfo.PLAYER_MAX_DISTANCE_ACTIVITY * GameStaticInfo.PLAYER_MAX_DISTANCE_ACTIVITY;
        float visibleDistSqr = GameStaticInfo.PLAYER_MAX_DISTANCE_VIEW * GameStaticInfo.PLAYER_MAX_DISTANCE_VIEW;

        for (int i = 0; i < _worldNodes.Count; i++) {
            var node = _worldNodes[i];

            // respawn for eaten fish
            if (!node.IsAlive) {
                node.RespawnTimer -= 0.2f;

                if (node.RespawnTimer <= 0f)
                    RespawnVirtualNode(node);

                continue;
            }

            // get actual pos
            Vector3 currentPos = node.ActiveFish != null ? node.ActiveFish.Rb.position : node.Position;
            float distSqr = (playerPos - currentPos).sqrMagnitude;

            if (distSqr <= activeDistSqr) {
                // player close - if fish object not yet active (disabled) - get fr pool & active
                if (node.ActiveFish == null) {
                    node.ActiveFish = RentFromAppropriatePool(node);

                    if (node.ActiveFish != null)
                        node.ActiveFish.CurrentNode = node;
                }

                if (node.ActiveFish == null)
                    continue;

                node.ActiveFish.IsActive = true;
                node.ActiveFish.IsVisible = distSqr <= visibleDistSqr;
            }
            else {
                // player far - save fish data, disable obj & put to pool
                if (node.ActiveFish != null) {
                    node.Position = node.ActiveFish.Rb.position;
                    node.Progress = node.ActiveFish.Progress;
                    node.ActiveFish.CurrentNode = null;
                    ReturnToAppropriatePool(node.ActiveFish, node.IsPermanent);
                    node.ActiveFish = null;
                }
            }
        }
    }

    void SpawnPlayerSpawnParticles(FishStatsController playerFish, bool isDie) {
        FishVFX bubbleType = isDie ? FishVFX.DeadBubblesParticle : FishVFX.BubblesLvlUp;

        _vfxPoolManager.ActivateObjectFromPool(bubbleType, fishPoolParent,
            playerFish.transform.position, Vector3.one, Quaternion.identity);

        _audioPlayService.PlayVFX(VFX_clip.Respawn);
    }

    void EnemyFishSpawnDeadParticles(FishStatsController currentFish) {
        if (currentFish.IsVisible /*&& currentFish.IsActive*/) {
            _vfxPoolManager.ActivateObjectFromPool(FishVFX.SkeletonParticle, fishPoolParent,
                currentFish.transform.position, Vector3.one, Quaternion.identity);
            _vfxPoolManager.ActivateObjectFromPool(FishVFX.DeadBubblesParticle,
                fishPoolParent, currentFish.transform.position, Vector3.one, Quaternion.identity);
        }
    }

    public bool TryGetFish(GameObject fishObject, out FishStatsController fish) {
        return _playerSpawnService.TryGetFish(fishObject, out fish) ||//players
            _enemyPoolService.TryGetFish(fishObject, out fish) ||//default enemies
            _permamentFishPoolService.TryGetFish(fishObject, out fish);//cucttlefishes | dartfhis | pufferfish
    }

    public bool IsCollideWithFish(Collider possibleFishCollider, out FishStatsController fish, bool isNeedMouthCollision = true) {
        Transform parentFish = possibleFishCollider.attachedRigidbody.transform;
        fish = null;

        bool condition = isNeedMouthCollision == possibleFishCollider.isTrigger;

        if (condition//only mouth (trigger collider)
            && parentFish.CompareTag("Player")
            && TryGetFish(parentFish.gameObject, out fish))
            return true;

        return false;
    }

    void CheckPlayerLvlAchievements(FishLevel playerLvl) {
#if UNITY_ANDROID 
        switch (playerLvl) {
            case FishLevel.Mackerel:
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_so_thats_how_it_is);
            break;
            //case FishLevel.Moray://not 
            //    break;
            case FishLevel.Lionfish:
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_i_am_the_danger);
            break;
            case FishLevel.Barracuda:
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_mackerel_again);
            break;
            case FishLevel.Tuna:
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_finally_true_speed);
            break;
            case FishLevel.HammerShark:
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_got_a_hammer__now_bring_the_nails);
            break;
            case FishLevel.TigerShark:
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_grrr_meow);
            break;
            case FishLevel.WhiteShark:
            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_but_its_gray);
            break;
        }
#endif
    }

    private void OnDisable() {
        if (IGameModeController.CurrentMode != GameMode.Hard)//in case of death & automatic scene reload
            _playerSpawnService.SavePlayerData();

        if (_playerSpawnService != null) {
            _playerSpawnService.OnPlayerLVLup -= CheckPlayerLvlAchievements;//if current player respawn not called from save, check achievements maybe new lvl reached 
            _playerSpawnService.OnPlayerRespawn -= HandlePlayerRespawn/*SpawnPlayerSpawnParticles*/;
        }
        _permamentFishPoolService.OnFishDie -= EnemyFishSpawnDeadParticles;
        _enemyPoolService.OnFishDie -= EnemyFishSpawnDeadParticles;

        _playerSpawnService.OnDestroy();
        _permamentFishPoolService.OnDestroy();
        _enemyPoolService.OnDestroy();
    }
}
