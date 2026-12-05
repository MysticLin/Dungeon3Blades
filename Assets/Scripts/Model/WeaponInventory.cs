using DungeonThreeBlades.Data;
using System;
using System.Collections.Generic;
namespace DungeonThreeBlades.Model
{
    ///<summary>
    ///纯cs武器背包：三个槽、当前武器、切换与拾取替换
    ///只管数据不管表现，hud和playercombat监听onweaponchanged自己刷新
    ///</summary>
    public class WeaponInventory
    {
        public const int SlotCount = 3;
        private readonly List<WeaponData> _slots = new List<WeaponData>();
        public IReadOnlyList<WeaponData> Slots=> _slots;
        public int CurrentIndex {  get; private set; }
        public WeaponData Current=>_slots.Count==0?null:_slots[CurrentIndex];
        public event Action<WeaponData, int> OnWeaponChanged;//当前武器，槽位
        private void Notify() => OnWeaponChanged?.Invoke(Current, CurrentIndex);
        public void Init(IEnumerable<WeaponData> startingWeapons)//开局发武器
        {
            _slots.Clear();
            foreach(var w in startingWeapons)
            {
                if(w!=null&&_slots.Count<SlotCount) _slots.Add(w);
            }
            CurrentIndex = 0;
            Notify();
        }
        public void SwitchTo(int index)
        {
            if(index<0||index>=_slots.Count||index==CurrentIndex)return;
            CurrentIndex=index;
            Notify();
        }
        public void SwitchNext()
        {
            if (_slots.Count < 2) return;
            CurrentIndex = (CurrentIndex + 1) % _slots.Count;
            Notify();
        }
        public bool Equip(WeaponData weapon)//拾取新武器：槽没满就加，已满替换当前槽位
        {
            if(weapon==null||_slots.Contains(weapon))return false;
            if (_slots.Count < SlotCount)
            {
                _slots.Add(weapon);
                CurrentIndex=_slots.Count-1;
            }
            else
            {
                _slots[CurrentIndex] = weapon;
            }
            Notify();
            return true;
        }
    }
}

