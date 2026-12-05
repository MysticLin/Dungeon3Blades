using System.Collections.Generic;
using UnityEngine;

namespace DungeonThreeBlades.Data
{
    public enum AccessorySlot {Ring,Necklace,Helmet,Armor,Shield }
    public enum Rarity { Common,Rare,Epic};
    public enum StatType { Attcak,MaxHealth,MoveSpeed,CritChance,
    DamageReduction,AttackSpeed};
    public enum ModifierMode { Falt,Percent};
    [System.Serializable]
    public struct StatModifier
    {
        public StatType Stat;
        public ModifierMode Mode;
        public float Value;
    }
    [CreateAssetMenu(fileName = "Accessory_", menuName = "ThreeBlades/AccessoryData")]
    public class AccessoryData : ScriptableObject
    {
        public string Id;
        public string DisplayName;
        public Sprite Icon;
        public AccessorySlot Slot;
        public Rarity Rarity = Rarity.Common;
        [TextArea] public string Description;
        public List<StatModifier> Modifiers = new List<StatModifier>();//属性列表
    }

}

