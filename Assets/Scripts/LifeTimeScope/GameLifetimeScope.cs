using VContainer;
using VContainer.Unity;
using UnityEngine;



public class GameLifetimeScope : LifetimeScopeBase {
    [SerializeField] FishPrefabsInfo fishPrefabs;
    [SerializeField] VFX_PrefabsInfo vfxPrefabsInfo;
    [SerializeField] FishSkinInfo fishSkinInfo;


    protected override void Configure(IContainerBuilder builder) {
        InitAssets(builder);
        InitServices(builder);

        InitMultipleScripts(builder);
        InitSingleScripts(builder);
    }

    public override void InitAssets(IContainerBuilder builder) {
        //inject params
        builder.RegisterInstance(fishPrefabs);
        builder.RegisterInstance(vfxPrefabsInfo);
        builder.RegisterInstance(fishSkinInfo);
    }

    public override void InitServices(IContainerBuilder builder) {
        //special life cycle
        builder.RegisterEntryPoint<PlayerScoreService>();
        builder.RegisterEntryPoint<EffectsVisualizationService>()
            .As<IEffectsVisualizationService>();

        //services
        builder.Register<GameManager>(Lifetime.Singleton).AsImplementedInterfaces().As<IGameManager>();
        builder.Register<IVFXPoolService, VFXPoolService>(Lifetime.Singleton);
        builder.Register<IPlayerFishPoolService, PlayerPoolService>(Lifetime.Singleton);
        builder.Register<IEnemyFishPoolService, EnemyPoolService>(Lifetime.Singleton);
        builder.Register<IPermamentFishPoolService, PermamentPoolService>(Lifetime.Singleton);
        builder.Register<ISwimbaitPoolService, SwimbaitPoolService>(Lifetime.Singleton);

        //builder.RegisterComponentInHierarchy<IGameManager>();
        builder.RegisterComponentInHierarchy<IGameTip>();
        builder.RegisterComponentInHierarchy<ISpawnOrchestrator>();
        builder.RegisterComponentInHierarchy<IGameHudController>();
    }

    public override void InitMultipleScripts(IContainerBuilder builder) {
        //scripts to inject
        //MultipleInject<HydraController>(builder);
        MultipleInject<HealerFruitController>(builder);
        //MultipleInject<CaviarController>(builder);
        //MultipleInject<EchoaquaController>(builder);
        MultipleInject<JellyfishController>(builder);
        MultipleInject<NymphaeFlowerController>(builder);
        MultipleInject<BloodbloomController>(builder);
        MultipleInject<SonicPulseControl>(builder);
        MultipleInject<ZoneController>(builder);
        MultipleInject<EffectArea>(builder);
    }

    public override void InitSingleScripts(IContainerBuilder builder) {
        builder.RegisterComponentInHierarchy<PauseMenuNavigation>();

        //SingleInject<PlayerLeaderboardScore>(builder);
        SingleInject<CaviarManager>(builder);
        SingleInject<EchoaquasManager>(builder);
        SingleInject<HydrasManager>(builder);
        SingleInject<CameraFollower>(builder);
        SingleInject<SoundtrackController>(builder);
        SingleInject<DeadArea>(builder);
        SingleInject<FishHeartbeatsManager>(builder);
        //SingleInject<GameManager>(builder);
        SingleInject<PlayerUIController>(builder);
        SingleInject<EffectsBarView>(builder);
        SingleInject<GameResultWnd>(builder);
        SingleInject<RespawnWnd>(builder);
        SingleInject<CantCatchAchieveController>(builder);
        SingleInject<NoEscapeAchieveController>(builder);

        Debug.LogWarning("Debug Inject");
        SingleInject<SwimbaitController>(builder);
    }


}
