using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using VContainer;


/// <summary>
/// class for initializing fish heartbeat particles and managing components responsible for their display such as cameras and render textures
/// </summary>
public class FishHeartbeatsManager : MonoBehaviour {
    [SerializeField] ParticleSystem heartbeatPrefab;
    [SerializeField] RenderTexture heartbeatView;
    [SerializeField] RenderTexture defaultView;

    [Header("for otimization disabling")]
    [SerializeField] GameObject shaderCamerasParent;
    [SerializeField] Image uiShaderVisualize;

    //private SpawnManager spawnManager;
    private ParticleSystem[] _fishHeartbeatsParticlesPool = null;
    private Coroutine _heartBeatParticleCorutine = null;
    private Camera _cameraMain;

    [Inject] private readonly IEnemyFishPoolService _enemyPoolService;
    [Inject] private readonly IPermamentFishPoolService _permamentFishPoolService;
    [Inject] private readonly IPlayerFishPoolService _playerFishPoolService;
    private readonly WaitForSecondsRealtime _waitForParticleUpd = new(HERTBEAT_PARTICLES_UPDATE_INTERVAL);

    private static readonly Color WEAK_ENEMY_COLOR = Color.green;
    private static readonly Color SAME_ENEMY_COLOR = Color.yellow;
    private static readonly Color UNBEATABLE_ENEMY_COLOR = Color.orange;
    private static readonly Color STRONG_ENEMY_COLOR = Color.red;
    //private static readonly Color UNKNOWN_ENEMY_COLOR = Color.blue;
    private static readonly Color PLAYER_COLOR = new(.0f, .9f, 1f, 1f);

    private const int TEXTURE_SIZE_DIVIDER = 4; //â big texture resolution is expensive for mobile devices
    private const float HERTBEAT_PARTICLES_UPDATE_INTERVAL = 0.05f;



    void Start() {
        _cameraMain = Camera.main;

        gameObject.SetActive(false);
        _enemyPoolService.OnPoolInitialSpawnCompleted += ReInitPool;
        _permamentFishPoolService.OnPoolInitialSpawnCompleted += ReInitPool;
        _playerFishPoolService.OnPoolInitialSpawnCompleted += ReInitPool;
        InitRenderTextureSize(defaultView);
        InitRenderTextureSize(heartbeatView);
        SetActivateShaderPreparation(false);
    }

    void InitRenderTextureSize(RenderTexture texture) {
        if (texture != null) {
            texture.Release();               //release GPU-resources
            texture.width = Screen.width / TEXTURE_SIZE_DIVIDER;
            texture.height = Screen.height / TEXTURE_SIZE_DIVIDER;
            texture.Create();                // recreate texture
        }
    }

    bool IsAllPoolsAlreadySpawnedFish() =>
        _enemyPoolService.IsInitialSpawnCompleted
        && _permamentFishPoolService.IsInitialSpawnCompleted
        && _playerFishPoolService.IsInitialSpawnCompleted;

    void ReInitPool() {
        if (!IsAllPoolsAlreadySpawnedFish())    //if not yet initialized
            return;

        if (_fishHeartbeatsParticlesPool == null || _fishHeartbeatsParticlesPool.Length == 0) //if not inited
            InitPool();

        FishLevel playerLevel = _playerFishPoolService.PlayerCurrentFish.Level;
        ParticleSystem.MainModule particleMainModule;

        int index = 0;
        //Debug.LogWarning("HeartBeatDisabled");
        foreach (FishStatsController fish in _playerFishPoolService)
            InitParticleByFish(fish, ref index, ref particleMainModule, playerLevel);

        foreach (FishStatsController fish in _enemyPoolService)
            InitParticleByFish(fish, ref index, ref particleMainModule, playerLevel);
        //todo for all world nodes
        //foreach (var node in _spawnOrchestrator.WorldNodes) {
        //    if (!node.IsAlive)     continue;
        //    Vector3 pos = node.ActiveFish != null ? node.ActiveFish.transform.position : node.Position;
        //    InitParticleAt(pos, node.Level, isPlayer: false, ref index, playerLevel);        }

        foreach (FishStatsController fish in _permamentFishPoolService)
            InitParticleByFish(fish, ref index, ref particleMainModule, playerLevel);

        //disable others
        for (int i = index; i < _fishHeartbeatsParticlesPool.Length; i++) {
            if (_fishHeartbeatsParticlesPool[i].gameObject.activeSelf)
                _fishHeartbeatsParticlesPool[i].gameObject.SetActive(false);
        }
        //Debug.LogWarning(_playerFishPoolService.PlayerCurrentFish.Rb.position + "  " + _playerFishPoolService.PlayerCurrentFish.IsActive);
    }

    void InitPool() {
        int totalCapacity =
        _playerFishPoolService.Count +
        _enemyPoolService.Count +
        _permamentFishPoolService.Count;
        Debug.LogWarning($"Pools elems: {_playerFishPoolService.Count}, {_enemyPoolService.Count}, {_permamentFishPoolService.Count}.");

        _fishHeartbeatsParticlesPool = new ParticleSystem[totalCapacity];
        for (int i = 0; i < _fishHeartbeatsParticlesPool.Length; i++) {
            if (_fishHeartbeatsParticlesPool[i] == null) {
                _fishHeartbeatsParticlesPool[i] = Instantiate(heartbeatPrefab, transform);
                _fishHeartbeatsParticlesPool[i].gameObject.SetActive(false);
            }
        }
    }

    void InitParticleByFish(FishStatsController fish, ref int index, ref ParticleSystem.MainModule particleMainModule, FishLevel playerLevel) {
        if (index >= _fishHeartbeatsParticlesPool.Length) {
            //    Debug.LogError($"Index {index} out of bounds! Array size is {_fishHeartbeatsParticlesPool.Length}. Total entities mismatch!");
            return;
        }
        Color enemyFishColor;

        if (fish.IsActive) {
            particleMainModule = _fishHeartbeatsParticlesPool[index].main;
            enemyFishColor = (fish.Level <= GameStaticInfo.UNBEATABLE_FISH_LVL) ? UNBEATABLE_ENEMY_COLOR :
                (fish.Level == playerLevel) ? SAME_ENEMY_COLOR :
                (fish.Level < playerLevel) ? WEAK_ENEMY_COLOR :
                    STRONG_ENEMY_COLOR;

            enemyFishColor = (fish == _playerFishPoolService.PlayerCurrentFish) ?
                PLAYER_COLOR : enemyFishColor;

            particleMainModule.startColor = enemyFishColor;
            _fishHeartbeatsParticlesPool[index].transform.position = fish.transform.position;
            _fishHeartbeatsParticlesPool[index].gameObject.SetActive(true);

            ++index;
        }
        ;
    }

    public void SetActivateShaderPreparation(bool isActivate) {
        if (_heartBeatParticleCorutine != null)
            StopCoroutine(_heartBeatParticleCorutine);

        gameObject.SetActive(isActivate);
        if (isActivate)
            _heartBeatParticleCorutine = StartCoroutine(HeartBeatParticles());

        shaderCamerasParent.SetActive(isActivate);
        uiShaderVisualize.enabled = isActivate;
        RemoveEntityFromCamera(isActivate);
    }

    IEnumerator HeartBeatParticles() {
        while (true) {
            ReInitPool();
            yield return _waitForParticleUpd;
        }
    }

    void RemoveEntityFromCamera(bool isRemove) {
        int layer = GameStaticInfo.EntityLayerID;

        if (isRemove)
            _cameraMain.cullingMask &= ~(1 << layer);//subtract layer
        else
            _cameraMain.cullingMask |= (1 << layer);//add layer
    }

}
