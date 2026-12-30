
using System;

public interface IGPGManager {
#if UNITY_ANDROID
    event Action<string> OnLoadKingOfDeeps;
    event Action<bool> OnSignInStatusChanged;
    bool IsAuthenticate { get; }
#endif

    void OnShowAchievements();
    void OnShowLeaderboard();
    void CheckFounderStatus(Action<bool> onComplete);
    void OnSign();

#if UNITY_ANDROID
    void OnTriggerAchievement(string achievementKey);
    void OnSavePlayerScoreToLeaderBoard(string leaderboard, long score);
    void OnSavePlayerDeathsToLeaderBoard(int deaths);
#endif
}
