using UnityEngine;
using VContainer;


/// <summary>
/// checks for enemies in the area that pose a threat to the player and moves its gaze (with a pointer) to the nearest enemy
/// </summary>
public class EnemyDetector : MonoBehaviour {
    [SerializeField] GameObject pointer;

    //inject via IOresolver
    [Inject] private readonly IGameTip _gameTips;
    [Inject] private readonly ISpawnOrchestrator _spawnOrchestrator;
    [Inject] private readonly IPlayerFishPoolService _playerPoolService;

    private const float DETECTOR_RADIUS_MULTIPLIER = 1.8f; // multiplier for the detector radius to give the player a little advantage

    private readonly Collider[] _colliders = new Collider[35];


    private float GetDetectorRadius() => (_playerPoolService.PlayerCurrentFish == null) ?
    18f : _playerPoolService.PlayerCurrentFish.DefaultInfo.ResponseRadius * DETECTOR_RADIUS_MULTIPLIER;//a value larger than the maximum response radius in the some fishes (12), to give the player a little advantage)))

    void Update() {
        FishStatsController playerFish = _playerPoolService.PlayerCurrentFish;
        if (playerFish == null || !playerFish.IsActive)
            return;

        float detectorRadius = GetDetectorRadius();
        float minDistanceSqr = detectorRadius * detectorRadius;
        Vector3 playerPos = playerFish.transform.position;
        int cnt = Physics.OverlapSphereNonAlloc(playerPos, detectorRadius, _colliders, GameStaticInfo.EntityLayerMask);
        Vector3 closestEnemyPos = Vector3.zero;
        bool foundEnemy = false;

        for (int i = 0; i < cnt; i++) {
            if (_colliders[i] == null)
                continue;

            GameObject rootObj = _colliders[i].attachedRigidbody != null
                ? _colliders[i].attachedRigidbody.gameObject
                : _colliders[i].transform.root.gameObject;
            _spawnOrchestrator.TryGetFish(rootObj, out FishStatsController enemyFish);
            //_spawnOrchestrator.TryGetFish(_colliders[i].transform.parent.gameObject, out FishStatsController enemyFish);

            if (enemyFish == null || enemyFish == playerFish)
                continue;

            //bool isLegimate = enemyFish.IsLegitimateTarget(playerFish);
            //Debug.Log("Danger: " + isLegimate + ", cnt targets: " + cnt);

            if (enemyFish.IsLegitimateTarget(playerFish)) {
                float distSqr = (playerPos - enemyFish.transform.position).sqrMagnitude;
                if (distSqr < minDistanceSqr) {
                    minDistanceSqr = distSqr;
                    closestEnemyPos = enemyFish.transform.position;
                    foundEnemy = true;
                }
            }
        }

        if (foundEnemy/*minDistance != GetDetectorRadius()*/) {
            Vector3 lookPosInHorizontal = new(closestEnemyPos.x, transform.position.y, closestEnemyPos.z);

            transform.LookAt(lookPosInHorizontal, Vector3.up);
            pointer.SetActive(true);
            _gameTips.OnEnemyTip();
            GameStaticInfo.IS_ENEMY_DETECTOR_ENABLED = true;
        }
        else {
            pointer.SetActive(false);
            GameStaticInfo.IS_ENEMY_DETECTOR_ENABLED = false;
        }
        //else {
        //    pointer.SetActive(false);
        //    GameStaticInfo.IS_ENEMY_DETECTOR_ENABLED = false;
        //}
    }

}
