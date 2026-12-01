using System;
using UnityEngine;
using VContainer;
using VContainer.Unity;


public class PlayerScoreService : IStartable, IDisposable {
    private readonly IPlayerFishPoolService _playerPoolService;
    private readonly IGPGManager _gpgManager;

    private FishStatsController _player;

    public static long Score { get; private set; } = 0;
    private static int EasyDeaths { get; set; }
    public static event Action<long> OnChanged;

    private const string DEATHS_KEY = "Deaths";


    [Inject]
    public PlayerScoreService(IPlayerFishPoolService playerPoolService, IGPGManager gpgManager) {
        _playerPoolService = playerPoolService;
        _gpgManager = gpgManager;
    }

    public void Start() {
        _playerPoolService.OnPlayerRespawn += PlayerReconnect;
        EasyDeaths = PlayerPrefs.GetInt(DEATHS_KEY, 0);
        //Debug.LogWarning("Deaths: " + EasyDeaths);
    }

    void PlayerReconnect(FishStatsController player, bool isDie) {
        if (isDie) {
            if (_player != player) {//not same fish & not first init (is die never = true on first init)
                _player.OnFishEat -= OnScoreAdd;
                _player = player;
                _player.OnFishEat += OnScoreAdd;
            }

#if UNITY_ANDROID 
            if (IGameModeController.CurrentMode == GameMode.Easy) {
                EasyDeaths++;
                _gpgManager.OnSavePlayerDeathsToLeaderBoard(EasyDeaths);
            }
            else if (IGameModeController.CurrentMode == GameMode.Hard) {
                _gpgManager.OnSavePlayerScoreToLeaderBoard(GetLederboardByGameMode(), Score);
                Score = 0; // Reset score when the player is disabled
                           //Debug.Log("LeadBoardScore PlayerReconnect");
            }
#endif
        }
        else {
            if (_player == null) {//first init 
                _player = player;
                _player.OnFishEat += OnScoreAdd;
            }
            else {//new fish (lvl up)   this.player != null
                _player.OnFishEat -= OnScoreAdd;
                _player = player;
                _player.OnFishEat += OnScoreAdd;
            }
        }
    }

    public static void LoadSavedData() =>
        EasyDeaths = PlayerPrefs.GetInt(DEATHS_KEY, 0);


    public static void SaveLoadedData() =>
        PlayerPrefs.SetInt(DEATHS_KEY, EasyDeaths);


    private void OnScoreAdd(int score) {
        Score += score;
        //Debug.Log($"Player score: {this.score}");

        OnChanged?.Invoke(Score);
    }

    public void OnPauseMenuOpen() {//save score when the pause menu is opened
#if UNITY_ANDROID
        _gpgManager.OnSavePlayerScoreToLeaderBoard(GetLederboardByGameMode(), Score);
        //Score = 0; // Reset score when the player is disabled
        //Debug.Log("LeadBoardScore OnDisable");
#endif
    }

    public void OnResetScore() => Score = 0;

    public void Dispose() {
#if UNITY_ANDROID 
        _gpgManager.OnSavePlayerScoreToLeaderBoard(GetLederboardByGameMode(), Score);
        Score = 0; // Reset score when the player is disabled
        //Debug.Log("OnApplicationQuit");
#endif

        PlayerPrefs.SetInt(DEATHS_KEY, EasyDeaths);
        //Debug.LogWarning("Deaths: " + easyDeaths);

        if (_player != null)
            _player.OnFishEat -= OnScoreAdd;
        if (_playerPoolService != null)
            _playerPoolService.OnPlayerRespawn -= PlayerReconnect;
    }

    string GetLederboardByGameMode() {
        return IGameModeController.CurrentMode switch {
            GameMode.Easy => GPGSIds.leaderboard_harbor_breeze_appetite,
            GameMode.Medium => GPGSIds.leaderboard_ocean_voyage_appetite,
            GameMode.Hard => GPGSIds.leaderboard_deadly_maelstrom_appetite,
            _ => GPGSIds.leaderboard_harbor_breeze_appetite,
        };
    }
}
