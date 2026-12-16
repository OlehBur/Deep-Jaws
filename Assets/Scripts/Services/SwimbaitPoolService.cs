using UnityEngine;
using VContainer;
using VContainer.Unity;



public class SwimbaitPoolService : ISwimbaitPoolService {
    private readonly IObjectResolver _resolver;
    private readonly IPlayerFishPoolService _playerPoolService;
    private readonly FishPrefabsInfo _fishPrefabs;

    private const float MIN_TIME_SPAWN = 30f;
    private const float MAX_TIME_SPAWN = 90f;
    private const float ACTIVE_DISTANCE_SQR = GameStaticInfo.PLAYER_MAX_DISTANCE_ACTIVITY * GameStaticInfo.PLAYER_MAX_DISTANCE_ACTIVITY;

    private GameObject _swimbaitObj;
    private float _currentTargetTime = 0f;
    private float _respawnTimer = 0f;


    [Inject]
    public SwimbaitPoolService(IObjectResolver resolver, IPlayerFishPoolService playerPoolService, FishPrefabsInfo fishPrefabs) {
        _resolver = resolver;
        _playerPoolService = playerPoolService;
        _fishPrefabs = fishPrefabs;
    }

    public void Init(Transform poolParent) {
        _swimbaitObj = _resolver.Instantiate(_fishPrefabs.Swimbait, poolParent);
        _swimbaitObj.SetActive(false);
    }

    public void UpdatePool(in float simulationDelta) {
        Vector3 playerPos = _playerPoolService.PlayerCurrentFish.Rb.position;
        Vector3 currentPos = _swimbaitObj.transform.position;
        float distSqr = (playerPos - currentPos).sqrMagnitude;
        bool isSwimbaitInActiveRange = distSqr <= ACTIVE_DISTANCE_SQR;

        if (_swimbaitObj.activeInHierarchy) {
            if ( !isSwimbaitInActiveRange)
                _swimbaitObj.SetActive(false);
        }
        else {
            if (_respawnTimer == 0) {
                _respawnTimer = Random.Range(MIN_TIME_SPAWN, MAX_TIME_SPAWN);
                _currentTargetTime = 0f;

                //Debug.LogWarning("Activate fast swimbait respawn");
                //_respawnTimer = Random.Range(4, 9);
            }

            _currentTargetTime += simulationDelta;
            if (_currentTargetTime >= _respawnTimer) {
                _respawnTimer = 0;
                SpawnSwimbaitNearPlayer();
            }
        }
    }

    public void SpawnSwimbaitNearPlayer() {
        if (_playerPoolService.PlayerCurrentFish != null) {
            _swimbaitObj.transform.position = _playerPoolService.PlayerCurrentFish.Rb.position;
            _swimbaitObj.SetActive(true);
        }
    }
}
