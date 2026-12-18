using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VContainer;


/// <summary>
/// to change the color of the cuttlefish's camouflage depending on the environment and to release poisonous ink when in danger
/// </summary>
public class СuttlefishController : MonoBehaviour {
    [SerializeField] FishStatsController fish;
    [SerializeField] MeshRenderer mesh;
    [SerializeField] Transform rotationTransform;

    private MaterialPropertyBlock matPropBlock;
    //private int OVERLAP_LAYER_MASK;
    private readonly Collider[] _hitObjects = new Collider[10];
    private Color _prev_targetColor = Color.black;
    private Color _targetColor = Color.black;
    private bool _isAllowOverlapping = true;
    private bool _isNeedReverseProgress = false;
    private float _curentPoisonCooldown = 0f;

    [Inject] private readonly IAudioPlayService _audioManager;
    [Inject] private readonly ISpawnOrchestrator _spawnOrchestrator;
    [Inject] private readonly IVFXPoolService _vfxService;

    private static readonly WaitForSeconds SHADER_UPD_WAIT = new(SHADER_UPDATE_INTERVAL);
    private static readonly Dictionary<string, Color> TAG_COLORS = new() {
    { "Gray", Color.gray },
    { "Green", Color.green },
    { "Pink", new Color(1f, 0f, 0.9190922f, 1f) },
    { "Orange", new Color(1f, 0.6761332f, 0.3066038f, 1f) },
    { "Red", Color.red },
    { "Yellow", Color.yellow },
    { "Blue", Color.blue },
    { "Turquoise", new Color(0f, 1f, .9052942f, 1f) },
    { "Violete", new Color(.4672455f, 0f, 1f, 1f) }
    };

    private const float SHADER_UPDATE_INTERVAL = .1f;
    private const float OVERLAP_RADIUS = 20f;
    private const float POISON_COOLDOWN = 10f;


    //public void Init(AudioManager audioManager, VFXpoolService fishAddComp) {
    //    this._audioManager = audioManager;
    //    this._vfxService = fishAddComp;
    //}

    private void Awake() {
        //shaderMat = mesh.material;
        InitPropBlock(ref mesh, ref matPropBlock);
        //shaderMat.SetFloat("_Progress", 0);
        //OVERLAP_LAYER_MASK = LayerMask.GetMask("Default", "Obstacle");wfw
    }

    static void InitPropBlock(ref MeshRenderer renderer, ref MaterialPropertyBlock matBlock) {
        matBlock = new MaterialPropertyBlock();
        SetMatPropBlock(ref renderer, ref matBlock, GameStaticInfo.CUTTLEFISH_PROGRESS_PROP, 0);
        SetMatPropBlock(ref renderer, ref matBlock, GameStaticInfo.CUTTLEFISH_COLOR_PROP, Color.black);
        //fishSkinnedMesh.material.SetFloat("_RotationRad", 0f);// test
    }

    static float GetMatPropBlock(ref MeshRenderer renderer, ref MaterialPropertyBlock mapBlock, int paramId) {
        renderer.GetPropertyBlock(mapBlock);
        return mapBlock.GetFloat(paramId);
    }

    static void SetMatPropBlock(ref MeshRenderer renderer, ref MaterialPropertyBlock mapBlock, int paramId, float value = 0) {
        renderer.GetPropertyBlock(mapBlock);

        //return mapBlock.GetFloat(paramName);
        mapBlock.SetFloat(paramId, value);
        renderer.SetPropertyBlock(mapBlock);
    }

    static void SetMatPropBlock(ref MeshRenderer renderer, ref MaterialPropertyBlock mapBlock, int paramId, Color color) {
        renderer.GetPropertyBlock(mapBlock);

        mapBlock.SetColor(paramId, color);
        renderer.SetPropertyBlock(mapBlock);
    }

    public void FixedTick() {
        if (fish.IsActive && _isAllowOverlapping)
            Overlapping();

        _curentPoisonCooldown = (_curentPoisonCooldown - DJTime.FixedDeltaTime < 0) ? 0 : _curentPoisonCooldown - DJTime.FixedDeltaTime;
    }

    private void OnTriggerEnter(Collider other) {
        TriggerInkBehaviour(other);
    }

    private void OnTriggerStay(Collider other) {
        TriggerInkBehaviour(other);
    }

    void TriggerInkBehaviour(Collider other) {
        if (other.attachedRigidbody == null)
            return;

        if (_curentPoisonCooldown == 0 && fish.IsVisible
           && _spawnOrchestrator.IsCollideWithFish(other, out FishStatsController enemyFish)
           && enemyFish.Level > GameStaticInfo.PEACEFUL_FISH_LVL) {

            _audioManager.PlayVFX(VFX_clip.Cuttlefish);
            _curentPoisonCooldown = POISON_COOLDOWN;
            _vfxService.ActivateObjectFromPool(FishVFX.InkParticles, transform.parent, transform.localPosition, Vector3.one, rotationTransform.rotation/*, transform.rotation*/);
        }
    }

    void Overlapping() {
        int count = Physics.OverlapSphereNonAlloc(transform.position, OVERLAP_RADIUS, _hitObjects, GameStaticInfo.CuttlefishOverlapLayerMask);

        Collider nearest = null;
        float minDist = float.MaxValue;

        for (int i = 0; i < count; i++) {
            float currDist = (_hitObjects[i].transform.position - transform.position).sqrMagnitude;
            if (currDist < minDist) {
                minDist = currDist;
                nearest = _hitObjects[i];
            }
        }

        if (nearest != null) {
            //Debug.Log("Nearest: " + nearest.name); //The Component.tag property allocates managed memory.
            //string tag = nearest.tag;

            //targetColor = tag switch {
            //    "Gray" => Color.gray,
            //    "Green" => Color.green,
            //    "Pink" => new Color(1f, 0f, 0.9190922f, 1f),
            //    "Orange" => new Color(1f, 0.6761332f, 0.3066038f, 1f),
            //    "Red" => Color.red,
            //    "Yellow" => Color.yellow,
            //    "Blue" => Color.blue,
            //    "Turquoise" => new Color(0f, 1f, .9052942f, 1f),
            //    "Violete" => new Color(.4672455f, 0f, 1f, 1f),
            //    _ => Color.black
            //};

            foreach (KeyValuePair<string, Color> tagColor in TAG_COLORS) {
                if (nearest.CompareTag(tagColor.Key)) {
                    _targetColor = tagColor.Value;
                    break;
                }
            }

        }
        else
            _targetColor = Color.black;//reset camouflage

        if (_prev_targetColor != _targetColor) {
            //Debug.Log("Color: " + nearest.tag);
            _isNeedReverseProgress = GetMatPropBlock(ref mesh, ref matPropBlock, GameStaticInfo.CUTTLEFISH_PROGRESS_PROP) >= 1; //shaderMat.GetFloat("_Progress") >= 1;
            //    isReverseProgress = true;

            StartCoroutine(CamouflageProgress(_isNeedReverseProgress, _targetColor == Color.black));
            _isAllowOverlapping = false;
            //isNewColor = true;
        }

        _prev_targetColor = _targetColor;
    }

    IEnumerator CamouflageProgress(bool isNeedReverse, bool isJustReset) {
        float progress = GetMatPropBlock(ref mesh, ref matPropBlock, GameStaticInfo.CUTTLEFISH_PROGRESS_PROP);//shaderMat.GetFloat("_Progress");

        while (isNeedReverse) {
            SetMatPropBlock(ref mesh, ref matPropBlock, GameStaticInfo.CUTTLEFISH_PROGRESS_PROP, Mathf.Clamp01(progress - SHADER_UPDATE_INTERVAL));
            //shaderMat.SetFloat("_Progress", Mathf.Clamp01(progress - SHADER_UPDATE_INTERVAL));
            progress = GetMatPropBlock(ref mesh, ref matPropBlock, /*"_Progress"*/GameStaticInfo.CUTTLEFISH_PROGRESS_PROP);// shaderMat.GetFloat("_Progress");
            if (progress <= 0f)
                break;

            yield return SHADER_UPD_WAIT;
        }

        if (isJustReset) {
            _isAllowOverlapping = true;
            yield break;
        }

        SetMatPropBlock(ref mesh, ref matPropBlock, GameStaticInfo.CUTTLEFISH_COLOR_PROP, _targetColor);
        //shaderMat.SetColor("_Color", targetColor);
        while (progress < 1f) {
            SetMatPropBlock(ref mesh, ref matPropBlock, GameStaticInfo.CUTTLEFISH_PROGRESS_PROP, Mathf.Clamp01(progress + SHADER_UPDATE_INTERVAL));
            //shaderMat.SetFloat("_Progress", Mathf.Clamp01(progress + SHADER_UPDATE_INTERVAL));
            progress = GetMatPropBlock(ref mesh, ref matPropBlock, GameStaticInfo.CUTTLEFISH_PROGRESS_PROP);//shaderMat.GetFloat("_Progress");
            yield return SHADER_UPD_WAIT/*new WaitForSeconds(SHADER_UPDATE_INTERVAL)*/;
        }

        _isAllowOverlapping = true;

        //if (!isNewColor && (progress >= 1 && !isReverseProgress) || (progress <= 0 && isReverseProgress)) {
        //    CancelInvoke(nameof(CamouflageProgress));
        //    isAllowOverlapping = true;
        //    isReverseProgress = !isReverseProgress;
        //    yield return null;
        //}

        //if (isReverseProgress) {
        //    shaderMat.SetFloat("_Progress", Mathf.Clamp01(progress - SHADER_UPDATE_INTERVAL));
        //}
        //else if (isNewColor) {
        //    shaderMat.SetColor("_Color", targetColor);
        //    shaderMat.SetFloat("_Progress", Mathf.Clamp01(progress + SHADER_UPDATE_INTERVAL));

        //    if (progress + SHADER_UPDATE_INTERVAL >= 1f)
        //        isNewColor = false;
        //}

        //Debug.Log("prog: " + shaderMat.GetFloat("_Progress"));

    }

    private void OnDrawGizmos() {
        Gizmos.color = _targetColor;
        Gizmos.DrawWireSphere(transform.position, OVERLAP_RADIUS);
    }
}
