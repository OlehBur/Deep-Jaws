
public interface IGameModeController {
    static GameMode CurrentMode { get; private set; } = GameMode.None;
    static void GamemodeInitSet(GameMode gamemode) => CurrentMode = gamemode;


    WindowBase Window { get; }
    void OnGameModeSet(int gamemode);
    void ActivateGamemodesWnd(bool isActivate);
}