using UnityEngine;


/// <summary>
/// activates a bubble at random intervals if no bubble is currently active.
/// </summary>
public class HotSpringController : BaseController {
    [SerializeField] GameObject bubbleChild;
    [SerializeField] Transform spawnPoint;

    private const float MAX_SPAWN_INTERVAL = 8f; // maximum time between bubble spawns
    private const float MIN_SPAWN_INTERVAL = 1.5f; // minimum time between bubble spawns

    private float _timeToSpawn;
    private float _currentTime;

    public void Init() {
        _timeToSpawn = Random.Range(MIN_SPAWN_INTERVAL, MAX_SPAWN_INTERVAL);
    }

    public override void Tick() {
        if (!bubbleChild.activeInHierarchy) {
            _currentTime += DJTime.DeltaTime;

            if (_currentTime >= _timeToSpawn) {
                _currentTime = 0f;
                _timeToSpawn = Random.Range(MIN_SPAWN_INTERVAL, MAX_SPAWN_INTERVAL);
                bubbleChild.transform.position = spawnPoint.position;
                bubbleChild.SetActive(true);
            }
        }
    }
}
