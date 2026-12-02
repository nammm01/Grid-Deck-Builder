using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct EnemySpawnData
{
    public Enemy enemyPrefab;
    public Vector2Int spawnPos;
}

[CreateAssetMenu(fileName = "NewStage", menuName = "My Data/Stage Data")]
public class StageData : ScriptableObject
{
    public string stageName;
    public Vector2Int playerSpawnPos;
    public List<EnemySpawnData> enemies = new List<EnemySpawnData>();
}