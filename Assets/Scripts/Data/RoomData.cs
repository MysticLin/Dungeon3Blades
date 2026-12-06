using System.Collections.Generic;
using UnityEngine;
namespace DungeonThreeBlades.Data
{
    [System.Serializable]
    public struct SpawnEntry
    {
        public EnemyData Enemy;
        public int Count;
    }
    /// <summary>
    /// 一层=一份roomdata，房间预制体里放刷怪点
    /// 只决定刷什么、刷几只
    /// </summary>
    [CreateAssetMenu(fileName ="Room_Floor",menuName ="ThreeBlades/Room Data")]
    public class RoomData : ScriptableObject
    {
        public int FloorIndex = 1;//第几层
        public GameObject RoomPrefab;
        public List<SpawnEntry> Spawns = new List<SpawnEntry>();
        public bool IsBossFloor;
    }

}
