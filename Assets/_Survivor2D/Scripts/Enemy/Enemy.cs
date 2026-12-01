using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject _Loot;
    Transform _LootParent;

    void Awake()
    {
        _LootParent = GameObject.FindWithTag("LootPool").transform;
    }

    void OnEnable() => EnemyEvent.SpawnLootRequestedAction += SpawnLoot;
    void OnDisable() => EnemyEvent.SpawnLootRequestedAction -= SpawnLoot;

    public void SpawnLoot(Transform _transform)
    {
        Instantiate(_Loot, _transform.position, Quaternion.identity, _LootParent);
    }
}
