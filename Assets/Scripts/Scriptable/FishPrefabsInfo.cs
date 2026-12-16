using UnityEngine;

[CreateAssetMenu(fileName = "FishPrefabs", menuName = "Scriptable Objects/FishPrefabs")]
public class FishPrefabsInfo : ScriptableObject {
    [field: SerializeField] public GameObject Pufferfish { get; private set; }
    [field: SerializeField] public GameObject Cuttlefish { get; private set; }
    [field: SerializeField] public GameObject Dartfish { get; private set; }
    [field: SerializeField] public GameObject Crab { get; private set; }
    [field: SerializeField] public GameObject SeaBass { get; private set; }
    [field: SerializeField] public GameObject Mackerel { get; private set; }
    [field: SerializeField] public GameObject Moray { get; private set; }
    [field: SerializeField] public GameObject Lionfish { get; private set; }
    [field: SerializeField] public GameObject Barracuda { get; private set; }
    [field: SerializeField] public GameObject Tuna { get; private set; }
    [field: SerializeField] public GameObject HammerShark { get; private set; }
    [field: SerializeField] public GameObject TigerShark { get; private set; }
    [field: SerializeField] public GameObject WhiteShark { get; private set; }
    [field: SerializeField] public GameObject EnemyDetector { get; private set; }
    [field: SerializeField] public GameObject Swimbait { get; private set; }



    public GameObject GetFishPrefabByType(FishLevel type) {
        return type switch {
            FishLevel.Dartfish => Dartfish,
            FishLevel.Crab => Crab,
            FishLevel.SeaBass => SeaBass,
            FishLevel.Mackerel => Mackerel,
            FishLevel.Moray => Moray,
            FishLevel.Lionfish => Lionfish,
            FishLevel.Barracuda => Barracuda,
            FishLevel.Tuna => Tuna,
            FishLevel.HammerShark => HammerShark,
            FishLevel.TigerShark => TigerShark,
            FishLevel.WhiteShark => WhiteShark,
            FishLevel.Cuttlefish => Cuttlefish,
            FishLevel.Pufferfish => Pufferfish,
            _ => null
        };
    }
}
