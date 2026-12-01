
using System;

public interface IGameHudController {
    event Action OnResultWndOpened;

    void ActivatePauseWnd(bool isActivate);
    void OnOpenDemoFin();
    void OnSureSaveExitGame();
    void ResetAndReloadGame_Hard();
    void DeactivateRespawnWnd();
}