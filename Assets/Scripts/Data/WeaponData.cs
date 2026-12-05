using UnityEngine;

namespace DungeonThreeBlades.Data
{
    [CreateAssetMenu(fileName="Weapon_",menuName="ThreeBlades/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("基础")]
        public string Id;
        public string DisplayNaem;
        public Sprite Icon;
        [Header("数值")]
        public float Damage = 13f;//基础伤害
        public float AttackInterval = 0.42f;//两次攻击最小间隔
        [Range(0f, 0.5f)] public float CritBonus = 0.03f;//额外暴击率

        [Header("攻击(秒)")]
        public float Windup = 0.08f;//前摇
        public float Active = 0.10f;//判定段
        public float Recovery = 0.24f;//后摇
        public float TotalDuration => Windup + Active + Recovery;
        [Header("手感")]
        public float AnimSpeed = 1f;//挥剑速度
        public float Range = 1.25f;//判定半径
        public float KnockbackForce = 4f;
        public float HitStopTime = 0.03f;//顿帧
        public float SlashArcScale = 1f;
        public Color TrailColor=Color.white;//拖尾颜色


    }
}

