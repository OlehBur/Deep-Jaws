using UnityEngine;
using VContainer;


public class CaviarController : BaseController {
    [SerializeField] GameObject caviarModel;

    private IPlayerFishPoolService _playeyPoolService;
    private ISpawnOrchestrator _spawnOrchestrator;
    private IGPGManager _gpgManager;

    private float _wavingAplitude;
    private float _current_reEnablerTime = 0f;
    private float _defaultY;
    private float _randinInitProgress;

    private const string KEY_STR = "caviar_time_";
    private const float WAVING_SPEED = 1.2f;
    private const float MAX_REENABLE_TIME = 300f; // max time to re-enable the caviar object
    private const int MAX_CAVIAR_EATEN_CNT = 35;//to trigger achievement Gourmet

    private static int PlayerEatedCaviarCnt { get; set; }

    public void Init(IPlayerFishPoolService playeyPoolService, ISpawnOrchestrator spawnOrchestrator, IGPGManager gpgManager) {
        _playeyPoolService = playeyPoolService;
        _spawnOrchestrator = spawnOrchestrator;
        _gpgManager = gpgManager;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        _wavingAplitude = (1.3f - transform.localScale.x) * .5f;
        _defaultY = transform.localPosition.y;
        _randinInitProgress = Random.Range(0f, 360f);
        _current_reEnablerTime = PlayerPrefs.GetFloat(KEY_STR + gameObject.name, 0f);
        caviarModel.SetActive(_current_reEnablerTime == 0f);
    }

    // Update is called once per frame
    public override void Tick() {
        float y = Mathf.Sin((Time.time + _randinInitProgress) * WAVING_SPEED) * _wavingAplitude;
        transform.localPosition = new Vector3(transform.localPosition.x, _defaultY + y, transform.localPosition.z);

        if (!caviarModel.activeInHierarchy)
            if (_current_reEnablerTime >= MAX_REENABLE_TIME)
                ActivateCaviar();
            else
                _current_reEnablerTime += DJTime.DeltaTime;
    }

    private void OnTriggerEnter(Collider other) {
        if (other.attachedRigidbody == null)
            return;

        if (caviarModel.activeInHierarchy
            && _spawnOrchestrator.IsCollideWithFish(other, out FishStatsController fish)) {
            fish.FeedCaviar();

            ++PlayerEatedCaviarCnt;

#if UNITY_ANDROID 
            if (PlayerEatedCaviarCnt >= MAX_CAVIAR_EATEN_CNT)
                _gpgManager.OnTriggerAchievement(GPGSIds.achievement_overseas_gourmet);
#endif

            caviarModel.SetActive(false);//disable caviar object
            _current_reEnablerTime = 0f;
        }
    }

    void OnDestroy() {
        PlayerPrefs.SetFloat(KEY_STR + gameObject.name, _current_reEnablerTime);
    }

    void ActivateCaviar() {
        if (_playeyPoolService.PlayerCurrentFish == null)
            return;

        if (Vector3.Distance(_playeyPoolService.PlayerCurrentFish.transform.position, transform.position) > GameStaticInfo.PLAYER_MAX_DISTANCE_VIEW)
            caviarModel.SetActive(true);
        else
            _current_reEnablerTime = 0f;
    }
}
