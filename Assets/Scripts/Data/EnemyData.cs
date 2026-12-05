using UnityEngine;

namespace DungeonThreeBlades.Data
{
    [CreateAssetMenu(fileName ="Enemy" +"_",menuName ="ThreeBlades/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("基础")]
        public string Id;
        public string DisplayName;
        public bool IsBoss;
        [Header("数值(第一层基准)")]
        public float MaxHealth = 30f;
        public float MoveSpeed = 1.6f;
        public float Damage = 8f;//接触伤害
        public float DetectRange = 5f;//侦测半径
        public float AttackRange = 0.8f;//攻击范围
        public float AttackPause = 0.35f;//攻击前停顿时长
        [Range(0f, 1f)] public float KnockbackResistance = 0f;//0=全吃击退
        public float LeashRange = 9f;//脱战巨灵，超出回出生点
        [Header("表现")]
        public Sprite[] IdleFrames;
        public float IdleFps = 6f;
        public float Scale = 1f;
    }
}

