using DungeonThreeBlades.Data;
using System;
using System.Collections.Generic;


namespace DungeonThreeBlades.Model
{
    ///<summary>
    ///纯cs属性汇总：基础属性+当前武器+已装备饰品
    ///规则：先加固定值，再乘(1+百分比之和),最后加武器数值；
    ///</summary>
    public class PlayerStats
    {
        //基础属性
        public float BastAttack = 5f;
        public float BaseMaxHealth = 100f;
        public float BaseMoveSpeed = 3.2f;
        public float BaseCritChance = 0.05f;
        public float BaseDamageReduction = 0f;//减伤
        public float CritDamageMultiplier = 1.5f;
        //最终属性
        public float Attack { get;private set; }
        public float MaxHealth {  get; private set; }
        public float MoveSpeed {  get; private set; }
        public float CritChance {  get; private set; }
        public float DamageReduction {  get; private set; }
        public float AttackSpeedBonus {  get; private set; }//百分比攻速
        private readonly Dictionary<AccessorySlot,AccessoryData> _equipped=
            new Dictionary<AccessorySlot,AccessoryData>();
        public IReadOnlyDictionary<AccessorySlot,AccessoryData> Equipped=>
            _equipped;
        public event Action OnStatsChanged;
        public AccessoryData EquipAccessory(AccessoryData accessory)//装备饰品
        {
            if (accessory == null) return null;
            _equipped.TryGetValue(accessory.Slot, out var old);
            _equipped[accessory.Slot]=accessory;
            return old;
        }
        public void Recalculate(WeaponData currentWeapon)//武器切换或者饰品变化
        {
            //按属性累加：[0]=固定值合计，[1]=百分比合计
            var sums = new Dictionary<StatType, float[]>();
            foreach (var acc in _equipped.Values)
            {
                foreach (var mod in acc.Modifiers)
                {
                    if (!sums.TryGetValue(mod.Stat, out var pair))
                    {
                        pair = new float[2];
                        sums[mod.Stat] = pair;
                    }
                    pair[mod.Mode == ModifierMode.Falt ? 0 : 1] += mod.Value;
                }
            }
            float Flat(StatType t) => sums.TryGetValue(t, out var p) ? p[0] : 0f;
            float Pct(StatType t) => sums.TryGetValue(t, out var p) ? p[1] : 0f;
            float Apply(float baseValue, StatType t) => (baseValue + Flat(t)) * (1f + Pct(t));
            float weaponDamage = currentWeapon != null ? currentWeapon.Damage : 0f;
            float weaponCrit = currentWeapon != null ? currentWeapon.CritBonus : 0f;
            Attack = Apply(BastAttack + weaponDamage, StatType.Attcak);
            MaxHealth = Apply(BaseMaxHealth, StatType.MaxHealth);
            MoveSpeed = Apply(BaseMoveSpeed, StatType.MoveSpeed);
            CritChance = Apply(BaseCritChance + weaponCrit, StatType.CritChance);
            DamageReduction = Apply(BaseDamageReduction, StatType.DamageReduction);
            AttackSpeedBonus = Pct(StatType.AttackSpeed) + Flat(StatType.AttackSpeed);

            OnStatsChanged?.Invoke();
        }
        public float RollDamage(float random01,out bool isCrit)
        {
            isCrit = random01 < CritChance;
            return Attack * (isCrit ? CritDamageMultiplier : 1f);
        }
        public float ApplyDefense(float incoming)
        {
            return Math.Max(1f, incoming - DamageReduction);
        }
    }

}
