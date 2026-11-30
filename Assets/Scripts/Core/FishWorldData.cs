using UnityEngine;


public class FishWorldData {
    public FishLevel Level;
    public bool IsPermanent;
    public Vector3 Position;
    public float Progress;
    public bool IsAlive = true;
    public float RespawnTimer;

    /// <summary>
    /// link to real instance fr scene, if =null -> fish sleep in pool
    /// </summary>
    public FishStatsController ActiveFish;
}