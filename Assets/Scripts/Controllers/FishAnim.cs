using UnityEngine;
using VContainer;


[RequireComponent(typeof(FishStatsController))]
public class FishAnim : MonoBehaviour {
    [SerializeField] FishStatsController fish;
    [SerializeField] Animator animator; // animator for fish animations (crab has no animator and dartfish)
    [SerializeField] Renderer fishSkinnedMesh; //To get Mesh material
    [SerializeField] Transform editableTransform;
    [SerializeField] EffectManager effectManager;

    public Animator FishAnimator { get { return animator; } private set { animator = value; } }
    public Renderer FishSkinnedMesh => fishSkinnedMesh;
    public bool IsInited { get; private set; } = false;

    //private FishAdditionalCompManager fishAddCompMngr;
    private MaterialPropertyBlock matPropBlock;
    private float matDefSprintSpeed; // default sprint speed in the material
    private float maxShapeRotationVal;

    [Inject] private readonly IAudioPlayService _audioManager;
    [Inject] private readonly IVFXPoolService _fishAddCompMngr;

    private const float BUBBLE_INIT_X_OFFSET = 0;
    private const float SPRINT_SPEED_MULTIPLIER = 2f; // multiplier for sprint speed


    public void Init() {
        if (fish.IsPlayer)
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;

        IsInited = true;
    }

    void OnEnable() {
        //init set prop block
        if (fishSkinnedMesh == null) {
            matDefSprintSpeed = 1f;
        }
        else {
            InitPropBlock(ref matPropBlock, ref fishSkinnedMesh);
            matDefSprintSpeed = fish.DefaultInfo.MaxShaderFrequencyVal; // get the default sprint speed from the material
            //if (fish.IsPlayer)
            //    Debug.LogWarning(fish.DefaultInfo.MaxShaderFrequencyVal);
        }

        if (!fish.DefaultInfo.IsUseRotShader)
            return;

        fish.OnFishEat += FishEatAnim;

        maxShapeRotationVal = (fishSkinnedMesh == null) ?
            0f : fish.DefaultInfo.MaxShaderRotationVal;

        if (animator != null && fish.Level != FishLevel.Pufferfish) {
            animator.ResetTrigger(GameStaticInfo.BITE_ANIMATOR_TRIGGER);
            animator.Rebind();  // reset all to def stage (fix open mouth death)

            // restart animator            
            animator.Play(GameStaticInfo.FISH_ANIMATOR_IDLE_STATE, 0, 0f);
            animator.Update(0f);//force apply fisrt keyframe of anim
        }
    }

    private static void InitPropBlock(ref MaterialPropertyBlock matPropBlock, ref Renderer skinnedMesh) {
        matPropBlock = new MaterialPropertyBlock();
        SetMaterialProp(ref skinnedMesh, ref matPropBlock, GameStaticInfo.FISH_WAVING_FREQUENCY_PROP, skinnedMesh.sharedMaterial.GetFloat(GameStaticInfo.FISH_WAVING_FREQUENCY_PROP));
        SetMaterialProp(ref skinnedMesh, ref matPropBlock, GameStaticInfo.FISH_WAVING_MAX_ROT_PROP, skinnedMesh.sharedMaterial.GetFloat(GameStaticInfo.FISH_WAVING_MAX_ROT_PROP));
        SetMaterialProp(ref skinnedMesh, ref matPropBlock, GameStaticInfo.FISH_WAVING_ROT_PROP, skinnedMesh.sharedMaterial.GetFloat(GameStaticInfo.FISH_WAVING_ROT_PROP));
    }

    public static void SetMaterialProp(ref Renderer renderer, ref MaterialPropertyBlock mapBlock, int paramId, float value = 0) {
        //Debug.LogWarning(renderer + " " + mapBlock);
        renderer.GetPropertyBlock(mapBlock);
        mapBlock.SetFloat(paramId, value);
        renderer.SetPropertyBlock(mapBlock);
    }

    public static float GetMaterialProp(ref Renderer renderer, ref MaterialPropertyBlock mapBlock, int paramId) {
        renderer.GetPropertyBlock(mapBlock);

        return mapBlock.GetFloat(paramId);
    }

    /// <summary>
    /// enable sprint animation boost if the fish is sprinting, itherwise set the default speed
    /// </summary>
    public void SprintAnimation(bool isSprinting = true) {
        if (isSprinting)
            SetMaterialProp(ref fishSkinnedMesh, ref matPropBlock, GameStaticInfo.FISH_WAVING_FREQUENCY_PROP, matDefSprintSpeed * SPRINT_SPEED_MULTIPLIER);
        else
            SetMaterialProp(ref fishSkinnedMesh, ref matPropBlock, GameStaticInfo.FISH_WAVING_FREQUENCY_PROP, matDefSprintSpeed);
    }

    public void RotateAnimation(Vector3 fromDir, Vector3 toDir, float deltaTime) {
        if (!fish.DefaultInfo.IsUseRotShader)
            return;

        float angle = Vector3.SignedAngle(fromDir, toDir, Vector3.up);
        float currentAngleProgress = GetMaterialProp(ref fishSkinnedMesh, ref matPropBlock, GameStaticInfo.FISH_WAVING_ROT_PROP);
        float angleProgress = Mathf.LerpUnclamped(0, maxShapeRotationVal, angle / fish.DefaultInfo.AngRotDetect); // progress from -1 to 1 (LerpUnclamped allows to go beyond the range)
        angleProgress = Mathf.Clamp(angleProgress, -maxShapeRotationVal, maxShapeRotationVal); // clamp the value to avoid exceeding the max rotation value     

        //if (fish.IsPlayer && angle != .0f)
        //    Debug.Log("angle: " + angle + " currentAngProgress: " + currentAngleProgress + " angleProgress:" + angleProgress);                                                                                                                              //angleProgress, ref rotAnimVelocity, enemyAnimDeltaMultiplier, Mathf.Infinity, deltaTime);

        //Math PErfect Smooth: 1f - Mathf.Exp(...)
        float smoothT = 1f - Mathf.Exp(-fish.DefaultInfo.SmoothRotSpeed * deltaTime);
        angleProgress = Mathf.Lerp(currentAngleProgress, angleProgress, smoothT);
        SetMaterialProp(ref fishSkinnedMesh, ref matPropBlock, GameStaticInfo.FISH_WAVING_ROT_PROP, angleProgress);

        GameObject bubbleShield = effectManager.ShieldObj;
        if (bubbleShield != null && fish.DefaultInfo.BubbleXoffset != 0 && bubbleShield.activeInHierarchy) {
            //enlargement of the scale of the bubble by width while turning the model 
            Vector3 bp = bubbleShield.transform.localPosition;

            //x pos change from -BUBBLE_INIT_X_OFFSET to +BUBBLE_INIT_X_OFFSETbubbleMaxXoffset
            float newXOffset = Mathf.LerpUnclamped(BUBBLE_INIT_X_OFFSET, fish.DefaultInfo.BubbleXoffset, angleProgress / maxShapeRotationVal);
            bubbleShield.transform.localPosition = new Vector3(newXOffset, bp.y, bp.z);
        }
    }

    void FishEatAnim(int score) => ActivateBiteAnimation();

    public void ActivateBiteAnimation(bool isNeedParticles = true) {
        if (fish.IsVisible && fish.IsActive) {
            if (animator != null)
                animator.SetTrigger(GameStaticInfo.BITE_ANIMATOR_TRIGGER); // play bite animation

            if (isNeedParticles) //for optimization
                _fishAddCompMngr.ActivateObjectFromPool(FishVFX.BiteParticle,
                    editableTransform,
                    fish.DefaultInfo.BiteParticleLocPos,
                    Vector3.one,
                    Quaternion.identity);

            if (fish.IsPlayer) {//only player
                _audioManager.PlayVFX(VFX_clip.Bite);
                //Debug.LogWarning("Player Bite | " + Time.time);
            }
        }
    }

    private void OnDisable() {
        if (!fish.DefaultInfo.IsUseRotShader)
            return;

        SetMaterialProp(ref fishSkinnedMesh, ref matPropBlock, GameStaticInfo.FISH_WAVING_ROT_PROP, 0f);
        fish.OnFishEat -= FishEatAnim;
    }
}
