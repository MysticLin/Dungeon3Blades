using UnityEngine;
namespace DungeonThreeBlades.Data
{
    ///<summary>
    ///全局平衡只在一处调整：层数递增系数、饰品稀有度权重
    ///怪物变强=基础值*系数（生成时候计算），不改data本身
    ///</summary>
    [CreateAssetMenu(fileName ="GameConfig",menuName ="ThreeBlades/Game Config")]
    public class GameConfig:ScriptableObject
    {
        [Header("层数递增")]
        public int TotalFloors = 5;
        public float HpPerFloor = 0.35f;//血量=基础*（1+0.35*（层-1），第五层固定2.4倍）
        public float DamagePerFloor=0.15f;//伤害=基础*(1+0.15*(层-1))
        public int ExtraEnemiesPerFloor = 1;//每层多刷几只
        public int MaxEnemiesPerFloor = 10;
        [Header("饰品稀有度权重(三选一抽取)")]
        public float CommonWeight = 60f;
        public float RareWeight = 30f;
        public float EpicWeight = 10f;
        public float GetHpMultiplier(int floor) => 1f + HpPerFloor * (floor - 1);
        public float GetDamgeMultiplier(int floor) => 1f + DamagePerFloor * (floor - 1);
        public Rarity RollRarity()
        {
            float total = CommonWeight + RareWeight + EpicWeight;
            float roll = Random.Range(0f, total);
            if (roll < CommonWeight) return Rarity.Common;
            if(roll<CommonWeight+RareWeight)return Rarity.Rare;
            return Rarity.Epic;
        }
    }
}

