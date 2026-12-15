using UnityEngine;

/// <summary>
/// increases the scale of the object to the specified value starting from zero and disables 
/// the script when the initial scale is reached, if the component is disabled then the initial value will be restored
/// </summary>
public class AutoScalerToDef : MonoBehaviour {
    const float SCALE_EPSILON = 0.01f; // Threshold to consider the scale as "reached"

    [SerializeField] Vector3 defaultScale = Vector3.one;
    [SerializeField] float speed = .3f;
    [SerializeField] bool isInvertedScale = false;



    public void OnEnable() {
        if (isInvertedScale)
            transform.localScale = defaultScale;
        else
            transform.localScale = Vector3.zero;
    }

    void Update() {
        if (isInvertedScale) {
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, DJTime.DeltaTime / speed);

            if (V3Eq(Vector3.zero, transform.localScale))
                enabled = false;
        }
        else {
            transform.localScale = Vector3.Lerp(transform.localScale, defaultScale, DJTime.DeltaTime / speed);

            if (V3Eq(defaultScale, transform.localScale))
                enabled = false; // Disable this script when the scale reaches the default scale
        }
    }

    private void OnDisable() {
        if (isInvertedScale)
            transform.localScale = Vector3.zero;
        else
            transform.localScale = defaultScale;
    }

    bool V3Eq(Vector3 v1, Vector3 v2) {
        return Mathf.Abs(v1.x - v2.x) < SCALE_EPSILON &&
               Mathf.Abs(v1.y - v2.y) < SCALE_EPSILON &&
               Mathf.Abs(v1.z - v2.z) < SCALE_EPSILON;
    }
}
