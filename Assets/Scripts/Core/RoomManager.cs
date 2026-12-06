using System.Collections.Generic;
using DungeonThreeBlades.Data;
using DungeonThreeBlades.Enemy;
using DungeonThreeBlades.Player;
using DungeonThreeBlades.Systems;
using UnityEngine;
namespace DungeonThreeBlades.Core
{
    ///<summary>
    ///按roomdata刷怪、数尸体、清完开宝箱、选完饰品开楼梯、下层重来
    /// </summary>
    public class RoomManager : MonoBehaviour
    {
        [Header("数据")]
        [SerializeField] private List<RoomData> floors=new List<RoomData>();
        [SerializeField] private GameConfig config;
        [Header("引用")]
        [SerializeField] private ObjectPool enemyPool;
        [SerializeField] private DropSystem dropSystem;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private RunManager runManager;
        [SerializeField] private PlayerController player;
        [SerializeField] private Transform playerSpawnPoint;
        [Header("刷怪与交互物")]
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private InteractTrigger chest;     // 宝箱（平时失活）
        [SerializeField] private InteractTrigger stairs;    // 楼梯口（平时失活）
        private int _aliveCount;
        private RoomData _currentRoom;
        private void Awake()
        {
            if (chest != null)
            {
                chest.gameObject.SetActive(false);
                chest.OnPlayerEnter += _ => OpenChest();
            }
            if (stairs != null)
            {
                stairs.gameObject.SetActive(false);
                stairs.OnPlayerEnter += _ => GoNextFloor();
            }
        }
        public void StartFloor(int floor)
        {
            _currentRoom = floors.Find(r => r.FloorIndex == floor);
            if(_currentRoom == null)return;
            enemyPool.DeactivateAll();
            chest.gameObject.SetActive(false);
            stairs.gameObject.SetActive(false);
            chest.ResetTrigger();
            stairs.ResetTrigger();
            if (player != null && playerSpawnPoint != null)
            player.transform.position=playerSpawnPoint.position;
            //本层怪数量
            int totalBase = 0;
            foreach (var s in _currentRoom.Spawns) totalBase += s.Count;
            int extra = config != null ? config.ExtraEnemiesPerFloor * (floor - 1) : 0;
            int totalCap=config!=null?config.MaxEnemiesPerFloor:totalBase+extra;
            int extraApplied = _currentRoom.IsBossFloor?
                0:
                Mathf.Min(extra, Mathf.Max(0, totalCap - totalBase));
            _aliveCount = 0;
            int pointIndex = 0;
            for(int e = 0; e < _currentRoom.Spawns.Count; e++)
            {
                var entry=_currentRoom.Spawns[e];
                int count = entry.Count + (e == 0 ? extraApplied : 0);
                for(int i = 0; i < count; i++)
                {
                    var spawnPos = GetSpawnPosition(pointIndex++);
                    SpawnEnemy(entry.Enemy, floor, spawnPos);
                }
            }
        }
        private Vector2 GetSpawnPosition(int index)
        {
            if(spawnPoints==null||spawnPoints.Length==0)return transform.position;
            var p = spawnPoints[index%spawnPoints.Length].position;
            return (Vector2)p + Random.insideUnitCircle * 0.4f;
        }
        private void SpawnEnemy(EnemyData data, int floor, Vector2 pos)
        {
            var go = enemyPool.Get();
            var enemy = go.GetComponent<EnemyController>();
            if(enemy == null) return;
            int setupFloor=data.IsBoss ? 1 :floor;
            enemy.Setup(data, setupFloor, config, pos);
            enemy.Health.OnDied -= HandleEnemyDied;
            enemy.Health.OnDied += HandleEnemyDied;
            _aliveCount++;
        }
        private void HandleEnemyDied()
        {
            runManager?.AddKill();
            _aliveCount--;
            if(_aliveCount>0)return;
            if (_currentRoom != null && _currentRoom.IsBossFloor)
            {
                runManager?.Win();
                return;
            }
            chest.gameObject.SetActive(true);  
        }
        private void OpenChest()
        {
            chest.gameObject.SetActive(false);
            var options = dropSystem.RollThree();
            gameManager.BeginChoice(options, chosen =>
            {
                if (chosen != null && player != null)
                {
                    player.Stats.EquipAccessory(chosen);
                    player.Stats.Recalculate(player.Inventory.Current);
                }
                stairs.gameObject.SetActive(true);
            });
        }
        private void GoNextFloor()
        {
            runManager?.AdvanceFloor();
            StartFloor(runManager != null ? runManager.CurrentFloor : 1);
        }
    }

}


