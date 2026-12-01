using System;
using UnityEngine;

public static class EnemyEvent
{
    public static event Action<Transform> SpawnLootRequestedAction;
    public static void RaiseSpawnLoot(Transform transform) => SpawnLootRequestedAction?.Invoke(transform);
}
