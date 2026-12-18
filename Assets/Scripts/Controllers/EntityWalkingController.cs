using UnityEngine;

public class EntityWalking : BaseController {
    [SerializeField] Transform movePoints;
    [SerializeField] float moveSpeed = 5f;//m\s
    [SerializeField] float rotateSpeed = 180f;//deg per sec

    [SerializeField] bool isHasFishShader;
    [SerializeField] bool isOnlyHorizontalRotation = false;
    [SerializeField] Renderer fishRenderer;

    private int _currentPointIndex = 0;
    private Vector3 _targetPoint;
    private Vector3 _directionToTarget;
    private MaterialPropertyBlock _matPropBlock;
    private float SHADER_MAX_ROT_VAL = 0f;

    private const float MAX_LOOK_ROTATION_DETECT = 90f;
    private const float TARGET_EPSILON = 0.1f;


    public void Init() {
        _targetPoint = movePoints.GetChild(_currentPointIndex).position;

        if (isHasFishShader) {
            _matPropBlock = new MaterialPropertyBlock();
            float defaultWaveRotation = fishRenderer.sharedMaterial.GetFloat(GameStaticInfo.FISH_WAVING_ROT_PROP);
            SHADER_MAX_ROT_VAL = fishRenderer.sharedMaterial.GetFloat(GameStaticInfo.FISH_WAVING_MAX_ROT_PROP);

            FishAnim.SetMaterialProp(ref fishRenderer, ref _matPropBlock,
                GameStaticInfo.FISH_WAVING_ROT_PROP, defaultWaveRotation);
        }
    }

    public override void Tick() {
        if (movePoints == null)
            return;

        //dir to targ
        _directionToTarget = _targetPoint - transform.position;
        if (isOnlyHorizontalRotation)
            _directionToTarget.y = 0f;//onl horiz

        Movement();
        Rotation();
        ShaderRotation();
    }

    void Movement() {
        //smooth move
        transform.position = Vector3.MoveTowards(
            transform.position,
            _targetPoint,
            moveSpeed * DJTime.DeltaTime
        );
    }

    void Rotation() {
        if (_directionToTarget.sqrMagnitude > TARGET_EPSILON) {//check if not same point
            Quaternion targetRotation = Quaternion.LookRotation(_directionToTarget.normalized);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotateSpeed * DJTime.DeltaTime
            );
            // checl ang (0 - look on targ, 180 - otherwise)
        }
        else {
            _currentPointIndex++;
            _currentPointIndex = _currentPointIndex < movePoints.childCount ?
                _currentPointIndex : 0;

            _targetPoint = movePoints.GetChild(_currentPointIndex).position;
        }

    }

    void ShaderRotation() {
        if (isHasFishShader) {
            float currentAngleToTarget = Vector3.SignedAngle(transform.forward, _directionToTarget, Vector3.up);
            float rotationSteepnessNormalized = currentAngleToTarget / MAX_LOOK_ROTATION_DETECT;

            FishAnim.SetMaterialProp(ref fishRenderer, ref _matPropBlock, GameStaticInfo.FISH_WAVING_ROT_PROP, /*shaderCurrentSmoothRot*/rotationSteepnessNormalized * SHADER_MAX_ROT_VAL);
            //Debug.Log(rotationSteepnessNormalized);
        }
    }
}



