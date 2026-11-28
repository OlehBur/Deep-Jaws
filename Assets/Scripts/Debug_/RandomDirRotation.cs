using UnityEngine;

public class RandomDirRotation : MonoBehaviour {
    private Vector3 _randomRotateDir;

    private const float MAX_AXIS_ANGLE_DIR = 45f;


    private void Start() {
        _randomRotateDir = new Vector3(
                UnityEngine.Random.Range(-MAX_AXIS_ANGLE_DIR, MAX_AXIS_ANGLE_DIR),
                UnityEngine.Random.Range(-MAX_AXIS_ANGLE_DIR, MAX_AXIS_ANGLE_DIR),
                UnityEngine.Random.Range(-MAX_AXIS_ANGLE_DIR, MAX_AXIS_ANGLE_DIR));
    }


    void Update() {
        if (gameObject.activeInHierarchy)
            transform.Rotate(_randomRotateDir * DJTime.DeltaTime);
    }
}
