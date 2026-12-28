using System;
using UnityEngine;
using VContainer;


public enum FishSpeedModifierType {
    Current,
    Sprint,
    StopTime,
    Poison,
}


public class FishStatsController : MonoBehaviour {
    [SerializeField] FishInfo fishInfo;
    [SerializeField] Transform visualSizeTransform; //for grow animation
    [field: SerializeField] public Transform RotationTransform { get; private set; }
    [SerializeField] Rigidbody rb;

    [SerializeField] FishController controller;
    [SerializeField] EffectManager effectManager;

    [Inject] private readonly ISanctuariesManager _sanctuariesManager;
    [Inject] private readonly IGPGManager _gpgManager;

    public FishWorldData CurrentNode { get; set; }
    public FishInfo DefaultInfo => fishInfo;
    public Transform VisualTransform => visualSizeTransform;
    public Rigidbody Rb => rb;
    public FishLevel Level => fishInfo.Level;
    public int Health { get { return _health; } protected set { _health = value; } }
    public float Speed => fishInfo.Speed * _speedMultiplier * _speedMultiplierSecond * _speedMultiplierThird * _speedMultiplierFourth;
    public float RotationSpeed => fishInfo.Speed * ROTATION_SPEED_MULTIPLIER;
    /// <summary>
    /// Random value in enemies during sparing
    /// </summary>
    public float Progress { get; protected set; }
    /// <summary>
    /// whether the fish object is active (depending on the distance to the player), for the corresponding calculation or wait in the scripts
    /// </summary>
    public bool IsActive { get; set; } = false;
    public bool IsVisible { get; set; } = false;
    public bool IsPlayer { get; set; } = false;
    public bool IsBiteProtected { get; set; } = false;
    public bool IsAggressive { get; set; } = false;
    public bool IsCalm { get; set; } = false;
    /// <summary>
    /// for game pool on delegates (async method)
    /// </summary>
    public bool IsAlreadySelected { get; set; } = false;

    public Vector3 ScaleModifier => new(1f, 1f, .66f + Mathf.Clamp01(Progress) * .34f); // scale modifier for fish, in start - fish looks like baby
    public float DeffaultAttackTime => Mathf.Min(MAX_ATTACK_INTERVAL, (1f / (float)Level) * ATTACK_INTERVAL_COEFFICIENT); // default attack time for fish
    public event Action<Vector3> OnFishUpdateSize;
    public event Action<GameObject, FishLevel> OnFishLvlUp;
    public event Action<GameObject, FishLevel> OnFishDie;
    /// <summary>
    /// for save new score and aute play bite animation
    /// </summary>
    public event Action<int> OnFishEat;
    public event Action OnFishDamage;
    public event Action OnHealthChanged;
    public event Action<ProgressEventArgs> OnProgressChanged;

    private int _health;
    private float _speedMultiplier = 1;
    private float _speedMultiplierSecond = 1;
    private float _speedMultiplierThird = 1;
    private float _speedMultiplierFourth = 1;

    private const float ROTATION_SPEED_MULTIPLIER = 40f; // multiplier for rotation speed
    private const float LEVEL_EAT_DEPEND_MULTIPLIER = .45f;
    private const float MIN_PROGRESS_GAIN_MULTIPLIER = 15f;
    public const float GROWTH_MULTIPLIER = 0.4f; // multiplier for fish scale growth
    private const float ATTACK_INTERVAL_COEFFICIENT = 3f;
    private const float MAX_ATTACK_INTERVAL = 1.1f; // maximum attack interval while fish stay collision with the victim
    private const float KING_ABYSS_PROGRESS = 1.5f; // progress for king abyss achievement


    private void Awake() {
        _health = fishInfo.MaxHealth;
    }

    private void OnEnable() {
        _speedMultiplier = 1f;
        _speedMultiplierSecond = 1f;
        _speedMultiplierThird = 1f;
        _speedMultiplierFourth = 1f;

        ActivateCinematic(false);// in case revive after cutscenes (like swimbait)

        OnHealthChanged?.Invoke();
        OnProgressChanged?.Invoke(new());
        UpdateGrowSize();
    }

    public void Tick() {
        effectManager.Tick();
    }

    public void FixedTick() {
        controller.FixedTick();
    }

    public void LateTick() {
        controller.LateTick();
    }

    //[SerializeField] FishControl fc;
    //[SerializeField][Range(0f, 1f)] float growProgress = 0;
    //private void OnValidate() {
    //    if (fc == null)
    //        return;
    //    prefabVisualTransform.localScale = new Vector3(1f, 1f, .66f + Mathf.Clamp01(growProgress) * .34f) * (1 + Mathf.Clamp01(growProgress) * GROWTH_MULTIPLIER);
    //    fc.OnUpdateCollider(prefabVisualTransform.localScale);
    //}

    public void ActivateCinematic(bool isActive) {//for cutscenes
        rb.isKinematic = isActive;
        rb.interpolation = isActive ?
            RigidbodyInterpolation.None
            : RigidbodyInterpolation.Interpolate;

        rb.constraints = isActive ?
           GameStaticInfo.CINEMATIC_FISH_RIGIDBODY_CONSTRAINTS
           : GameStaticInfo.DEFAULT_FISH_RIGIDBODY_CONSTRAINTS;
    }

    public void CopyData(int health, float progress) {
        Health = health;
        Progress = progress;
        OnHealthChanged?.Invoke();
        OnProgressChanged?.Invoke(new());
        UpdateGrowSize();//update in case of load data from save
    }

    public void ChangeSpeedMultiplier(float value, FishSpeedModifierType index) {
        switch (index) {
            case FishSpeedModifierType.Sprint:
            _speedMultiplier = value;
            break;
            case FishSpeedModifierType.Current:
            _speedMultiplierSecond = value;
            break;
            case FishSpeedModifierType.StopTime:
            _speedMultiplierThird = value;
            break;
            case FishSpeedModifierType.Poison:
            _speedMultiplierFourth = value;
            break;
            default:
            break;
        }
    }

    public void SetRandomProgress() {
        Progress = UnityEngine.Random.value;
        UpdateGrowSize(); // update scale after setting progress
    }

    /// <summary>
    /// return true if fish is alive, false if fish is dead
    /// </summary>
    /// <param name="victim"></param>
    public void Eat(FishStatsController victim, out bool isStillAlive) {
        if (victim.IsBiteProtected) {
            isStillAlive = true;
            return;
        }

        float entityCeiling = (float)GameStaticInfo.MAX_FISH_LEVEL - Mathf.Abs((float)victim.Level);
        float levelSpeedProgressing = (float)/*level*/fishInfo.Level * LEVEL_EAT_DEPEND_MULTIPLIER;
        float progressDivider = MIN_PROGRESS_GAIN_MULTIPLIER * levelSpeedProgressing + entityCeiling;//abs for unbeatable fishes
        float enemyProgressMultiplier = IsPlayer ? 1f : 3f;//progress tripl longer in enemies
        enemyProgressMultiplier = IGameModeController.CurrentMode != GameMode.Easy ?
            1f : enemyProgressMultiplier; // in easy mode - slow progress for enemies
        progressDivider *= enemyProgressMultiplier;

        //if (IsPlayer) {
        //    progressDivider = 2f;
        //    Debug.LogWarning("Activated fast progress!!!");
        //}

        Progress += 1f / progressDivider;
        if (!IsPlayer && Progress > 1f) //player can grow over 1f progress
            Progress = 1f;

        int playerDamageMultiplier = victim.IsPlayer && IGameModeController.CurrentMode == GameMode.Easy ? 1 : 3; // player gets 1/3 damage
        int damage = (int)/*level*/fishInfo.Level * playerDamageMultiplier;
        OnFishEat?.Invoke(damage);
        //Debug.Log($"{gameObject.name} ({Progress}) eats {victim.name} ({victim.Progress}).");

        UpdateGrowSize();
        OnProgressChanged?.Invoke(new());

        isStillAlive = victim.TakeDamage(damage);
        if (IsPlayer && IGameModeController.CurrentMode != GameMode.Easy && !isStillAlive)//die 
            _sanctuariesManager.SaveSanctuaryNueutralizedData(victim.Level);
    }

    public void FeedCaviar() {
        OnFeed(GameStaticInfo.CAVIAR_SCORE);
        OnProgressChanged?.Invoke(new(foodType: FoodType.Caviar));
    }

    public void FeedGroundbait() {
        OnFeed(GameStaticInfo.GROUNDBAIT_SCORE);
        OnProgressChanged?.Invoke(new(foodType: FoodType.Groundbait));
    }
    public void FeedSwimbait() {
        OnFeed(GameStaticInfo.SWIMBAIT_SCORE, false);
        OnProgressChanged?.Invoke(new(foodType: FoodType.Swimbait));
    }

    void OnFeed(int scoreMult, bool isScoreAddProgress = true) {
        float baseFeedProgress = MIN_PROGRESS_GAIN_MULTIPLIER + (float)fishInfo.Level * MIN_PROGRESS_GAIN_MULTIPLIER;

        if (isScoreAddProgress)
            Progress += 1 / (baseFeedProgress * scoreMult);

        OnFishEat?.Invoke(scoreMult);
        UpdateGrowSize();
    }

    /// <summary>
    /// return true when fish is alive after damage, false when fish is dead
    /// </summary>
    /// <param name="damage"></param>
    /// <returns></returns>
    public bool TakeDamage(int damage) {
        Health -= damage;
        OnFishDamage?.Invoke();
        OnHealthChanged?.Invoke();

        if (Health <= 0) {
            Die();
            return false; // fish is dead
        }

        return true; // fish is alive
    }

    public void Heal(int amount) {
        Health = Mathf.Min(Health + amount, fishInfo.MaxHealth);
        //OnInfoStatsChanged
        OnHealthChanged?.Invoke();
    }

    public void Die() {
        //Debug.Log($"{this.GetType().Name} has died.");
        Health = fishInfo.MaxHealth;
        gameObject.SetActive(false);
        IsAlreadySelected = false;

        OnFishDie?.Invoke(gameObject, Level);
    }

    public void UpdateGrowSize() {
        if (IsPlayer && Progress >= 1f && Level != GameStaticInfo.MAX_FISH_LEVEL) //player with max level will not grow
            OnFishLvlUp?.Invoke(gameObject, Level);
#if UNITY_ANDROID 
        else if (IsPlayer && Level == GameStaticInfo.MAX_FISH_LEVEL
            && IGameModeController.CurrentMode == GameMode.Hard && Progress >= KING_ABYSS_PROGRESS)

            _gpgManager.OnTriggerAchievement(GPGSIds.achievement_king_of_the_abyss);
#endif

        visualSizeTransform.localScale = ScaleModifier * (1 + Mathf.Clamp01(Progress) * GROWTH_MULTIPLIER);
        OnFishUpdateSize?.Invoke(visualSizeTransform.localScale);
    }

    /// <summary>
    /// whether the other fish is a legitimate target for attack
    /// [[
    /// - Hostile(enemy) fish are legitimate targets if they are weaker in level, or equal but weaker in progress.
    /// - In turn, hostile fish of the same level do not attack the player, except in cases when the fish 
    /// is a shark class. 
    /// - The player can attack all fish that have a lower level or lower progress if they are of the same level]].
    /// - Crab is a peaceful type of fish and does not attack anyone.
    /// </summary>
    /// <param name="other"></param>
    /// <returns></returns>
    public bool IsLegitimateTarget(FishStatsController other, bool withChance = false) {
        bool smallerLvl = other.Level < Level;//other - weaker 
        bool sameLevelLegimate = other.Level == Level && other.Progress <= Progress; // same level and <= progress
        bool allowSameLvlPlayerAtack = IGameModeController.CurrentMode == GameMode.Hard;
        bool isShark = Level >= GameStaticInfo.SHARK_INDEX_BARRIER;

        if (IsAggressive)//Aggressive fish may attack each other regardless of their level
            return true;
        else if (other.IsAggressive || IsCalm)//but non-aggressive (or calm) ones will not attack when encountering aggressive ones (regardless of size,  shark will be afraid of a bass)
            return false;

        if (IsPlayer)
            return (smallerLvl || sameLevelLegimate);//other is weaker or equal to player
        else {
            const float SAME_LVL_ATACK_CHANCE = .03f; // chance to attack same level fish

            if (other.Level <= GameStaticInfo.UNBEATABLE_FISH_LVL)//immortal fish that can't get harm (only by player) 
                return false;

            if (withChance && !other.IsPlayer)// chance only for enemies, not for player (enemy always attack player if same level and progress)
                return smallerLvl ||
                    (sameLevelLegimate && (UnityEngine.Random.value <= SAME_LVL_ATACK_CHANCE && //but not player and ran chance, or player or others if enemy fish is shark or hard mode
                            (!other.IsPlayer || isShark || allowSameLvlPlayerAtack)));
            else
                return smallerLvl ||
                    (sameLevelLegimate && (!other.IsPlayer || isShark || allowSameLvlPlayerAtack));
        }
    }
}

