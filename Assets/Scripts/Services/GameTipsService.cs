using UnityEngine;


public enum TipType {
    ControllMobile,
    ControllPC,
    Victim,
    Enemy,
    Effects,
    StageUp,
    ClearCorals,
    ClearSeaweed,
    AlgaesBarrier,
    DeepCoralBarrier
}

public interface IGameTip {
    void OnControllTip();
    void OnVictimTip();
    void OnEnemyTip();
    void OnEffectTip();
    void OnStageTip();
    void OnClearCoralTip();
    void OnClearSeaweedTip();
    void OnAlgaesBarrierTip();
    void OnDeepCoralsBarrierTip();
    void OnCloseTips();

}

public class GameTipsService : MonoBehaviour, IGameTip {
    [SerializeField] GameObject controllMobileTip;
    [SerializeField] GameObject controllPCTip;
    [SerializeField] GameObject victimTip;
    [SerializeField] GameObject enemyTip;
    [SerializeField] GameObject effectsTip;
    [SerializeField] GameObject stageTip;
    [SerializeField] GameObject clearCoralsTip;
    [SerializeField] GameObject clearSeaweedTip;
    [SerializeField] GameObject algaesBarrierTip;
    [SerializeField] GameObject deeepCoralBarrierTip;

    private const float TIP_TIME_SCALE = .2f;
    private const float CONTROLL_TIP_DELAY = 1f;

    private WorldData _worldData;


    void Awake() {
        _worldData = ProgressSaver.IsWorldDataExist ?
            ProgressSaver.LoadWorldData() : new WorldData();

        if (_worldData.IsAllTipsShowed() || IGameModeController.CurrentMode != GameMode.Easy)
            gameObject.SetActive(false);
        else
            if (!_worldData.isControllTipShowed)
            Invoke(nameof(OnDelayedControllTip), CONTROLL_TIP_DELAY);
    }

    public void OnDelayedControllTip() {
        GameManager.ChangeGameTime(TIP_TIME_SCALE);
        OnControllTip();
    }

    public void OnControllTip() {
#if !UNITY_STANDALONE_WIN
        if (GameManager.IsRunOnPC)
            ActivateStage(TipType.ControllPC, _worldData.isControllTipShowed);
        else
            ActivateStage(TipType.ControllMobile, _worldData.isControllTipShowed);
#else
        ActivateStage(TipType.ControllPC, _worldData.isControllTipShowed);
#endif
    }
    public void OnVictimTip() => ActivateStage(TipType.Victim, _worldData.isVictimTipShowed);
    public void OnEnemyTip() => ActivateStage(TipType.Enemy, _worldData.isEnemyTipShowed);
    public void OnEffectTip() => ActivateStage(TipType.Effects, _worldData.isEffectTipShowed);
    public void OnStageTip() => ActivateStage(TipType.StageUp, _worldData.isStageTipShowed);
    public void OnClearCoralTip() => ActivateStage(TipType.ClearCorals, _worldData.isClearCoralsTipShowed/*, false*/);
    public void OnClearSeaweedTip() => ActivateStage(TipType.ClearSeaweed, _worldData.isClearSeaweedShowed);
    public void OnAlgaesBarrierTip() => ActivateStage(TipType.AlgaesBarrier, _worldData.isAlgaesBarrierTipShowed);
    public void OnDeepCoralsBarrierTip() => ActivateStage(TipType.DeepCoralBarrier, _worldData.isDeepCoralBarrierTipShowed);

    void ActivateStage(TipType type, bool isShowed/*, bool isGamemodeDepend = true*/) {
        bool condition = (gameObject.activeInHierarchy && !isShowed);
        //condition = condition && (!isGamemodeDepend || IGameModeController.CurrentMode == GameMode.Easy);

        if (condition) {
            _worldData = ProgressSaver.IsWorldDataExist ?//load other prop in case changing by others scripts
                ProgressSaver.LoadWorldData() : new WorldData();

            //worldData set
            switch (type) {
                case TipType.ControllMobile:
                case TipType.ControllPC:
                _worldData.isControllTipShowed = true;
                break;
                case TipType.Victim:
                _worldData.isVictimTipShowed = true;
                break;
                case TipType.Enemy:
                _worldData.isEnemyTipShowed = true;
                break;
                case TipType.Effects:
                _worldData.isEffectTipShowed = true;
                break;
                case TipType.StageUp:
                _worldData.isStageTipShowed = true;
                break;
                case TipType.ClearCorals:
                _worldData.isClearCoralsTipShowed = true;
                break;
                case TipType.ClearSeaweed:
                _worldData.isClearSeaweedShowed = true;
                break;
                case TipType.AlgaesBarrier:
                _worldData.isAlgaesBarrierTipShowed = true;
                break;
                case TipType.DeepCoralBarrier:
                _worldData.isDeepCoralBarrierTipShowed = true;
                break;
            }

            ProgressSaver.SaveData(_worldData);

            GameManager.ChangeGameTime(TIP_TIME_SCALE);
            GetTip(type).SetActive(true);
        }
    }

    GameObject GetTip(TipType type) =>
        type switch {
            TipType.ControllMobile => controllMobileTip,
            TipType.ControllPC => controllPCTip,
            TipType.Victim => victimTip,
            TipType.Enemy => enemyTip,
            TipType.Effects => effectsTip,
            TipType.StageUp => stageTip,
            TipType.ClearCorals => clearCoralsTip,
            TipType.ClearSeaweed => clearSeaweedTip,
            TipType.AlgaesBarrier => algaesBarrierTip,
            TipType.DeepCoralBarrier => deeepCoralBarrierTip,
            _ => null
        };

    public void OnCloseTips() {
        controllPCTip.SetActive(false);
        controllMobileTip.SetActive(false);
        victimTip.SetActive(false);
        enemyTip.SetActive(false);
        effectsTip.SetActive(false);
        stageTip.SetActive(false);
        clearCoralsTip.SetActive(false);
        clearSeaweedTip.SetActive(false);
        algaesBarrierTip.SetActive(false);
        deeepCoralBarrierTip.SetActive(false);

        GameManager.ChangeGameTime(GameManager.DEFAULT_GAME_TIME);
    }
}
