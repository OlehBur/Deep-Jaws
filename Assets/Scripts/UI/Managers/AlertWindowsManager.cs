using System;
using UnityEngine;



public enum AlertWndType {
    AreUSureNew,
    AreUSureExit,
    Loading,
    NoInternetConnection,
    NewUpdate,
    LicenseFailed,
    Settings,
    Guidebook,
    Demo
}

public class AlertWindowsManager : MonoBehaviour, IAlertWindowsManager {
    [SerializeField] GameObject areUSureNewGameWnd;
    [SerializeField] GameObject areUSureExitGameWnd;
    [SerializeField] GameObject loadingPanel;
    [SerializeField] GameObject noInternetConnectionWnd;
    [SerializeField] GameObject newUpdWnd;
    [SerializeField] GameObject licenseFailedPanel;
    [SerializeField] GameObject guideBookWnd;

    [SerializeField] SettingsWnd settingsWnd;
    [SerializeField] DemoFinWnd demoFinWnd;

    public event Action<bool> OnAlerWndOpened;

    public bool IsOpenedAnyAlertWnd => areUSureNewGameWnd.activeInHierarchy
        || areUSureExitGameWnd.activeInHierarchy
        || loadingPanel.activeInHierarchy
        || noInternetConnectionWnd.activeInHierarchy
        || newUpdWnd.activeInHierarchy
        || licenseFailedPanel.activeInHierarchy
        || settingsWnd.isActiveAndEnabled
        || demoFinWnd.isActiveAndEnabled
        || guideBookWnd.activeInHierarchy;

    private Action _confirmNewGameAction;
    private Action _confirmExitGameAction;


    private void Awake() {
        AccountData accountData = ProgressSaver.IsAccountDataExist ?
    ProgressSaver.LoadAccountData() : new AccountData();

        if (accountData.firstOpenUpd_1_8 && newUpdWnd != null) {
            Debug.Log("Confirmed first open on New Update 1.7");
            ActivateNewUpdWnd(true);
            accountData.firstOpenUpd_1_8 = false;
            ProgressSaver.SaveData(accountData);
        }
    }

    public void NewGameConfirmTrigger() {
        _confirmNewGameAction?.Invoke();
        _confirmNewGameAction = null;
    }
    public void SaveExitGameTrigger() {
        _confirmExitGameAction?.Invoke();
        _confirmExitGameAction = null;
    }

    public void ActivateAreUSureNewGameWnd(bool isActive, Action onConfirm) {
        if (isActive)
            _confirmNewGameAction = onConfirm;

        ActivateAlertWndHandler(AlertWndType.AreUSureNew, isActive);
    }

    public void ActivateAreUSureExitGameWnd(bool isActive, Action onConfirm) {
        if (isActive)
            _confirmExitGameAction = onConfirm;

        ActivateAlertWndHandler(AlertWndType.AreUSureExit, isActive);
    }

    public void ActivateLoadingPanelWnd(bool isActive) =>
        ActivateAlertWndHandler(AlertWndType.Loading, isActive);

    public void ActivateAreUSureNewGameWnd(bool isActive) =>
        ActivateAlertWndHandler(AlertWndType.AreUSureNew, isActive);

    public void ActivateAreUSureExitGameWnd(bool isActive) =>
        ActivateAlertWndHandler(AlertWndType.AreUSureExit, isActive);

    public void ActivateLicenseFailedWnd(bool isActive) =>
        ActivateAlertWndHandler(AlertWndType.LicenseFailed, isActive);

    public void ActivateSettingsWnd(bool isActive) =>
        ActivateAlertWndHandler(AlertWndType.Settings, isActive);

    public void ActivateGuidebookWnd(bool isActive) =>
        ActivateAlertWndHandler(AlertWndType.Guidebook, isActive);
    public void ActivateDemoWnd(bool isActive) =>
        ActivateAlertWndHandler(AlertWndType.Demo, isActive);
    public void ActivateNewUpdWnd(bool isActive) =>
        ActivateAlertWndHandler(AlertWndType.NewUpdate, isActive);
    public void ActivateNoInternetWnd(bool isActive) =>
        ActivateAlertWndHandler(AlertWndType.NoInternetConnection, isActive);

    void ActivateAlertWndHandler(AlertWndType type, bool isActive) {
        GameObject currentWnd = type switch {
            AlertWndType.AreUSureNew => areUSureNewGameWnd,
            AlertWndType.AreUSureExit => areUSureExitGameWnd,
            AlertWndType.Loading => loadingPanel,
            AlertWndType.NoInternetConnection => noInternetConnectionWnd,
            AlertWndType.NewUpdate => newUpdWnd,
            AlertWndType.LicenseFailed => licenseFailedPanel,
            AlertWndType.Guidebook => guideBookWnd,
            _ => null
        };
        if (currentWnd != null) {
            currentWnd.SetActive(isActive);
        }
        else {
            WindowBase window = type switch {
                AlertWndType.Settings => settingsWnd,
                AlertWndType.Demo => demoFinWnd,
                _ => null
            };
            window.SetActivation(isActive);
        }

        OnAlerWndOpened?.Invoke(IsOpenedAnyAlertWnd);
    }

    public void FirstNoConnectionOpen() {
        AccountData accountData = ProgressSaver.IsAccountDataExist ?
            ProgressSaver.LoadAccountData() : new AccountData();

        if (accountData.isConfirmedNoInternetDisadvantages)
            return;

        ActivateNoInternetWnd(true);
        accountData.isConfirmedNoInternetDisadvantages = true;
        ProgressSaver.SaveData(accountData);
    }
}

