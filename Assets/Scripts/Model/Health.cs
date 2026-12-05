using System;
namespace DungeonThreeBlades.Model
{
    ///<summary>
    ///纯c#血量列，公用逻辑
    ///只管扣血/回血/死亡判定，其他由外部监听事件完成
    ///</summary>
    public class Health
    {
        public float Max {  get; private set; }
        public float Current {  get; private set; }
        public bool IsDead => Current <= 0f;
        public event Action<float, float> OnHealthChanged;//current,max
        public event Action OnDied;
        public Health(float max)
        {
            Setup(max);
        }
        public void Setup(float max)//对象池回收重置用
        {
            Max = max;
            Current = max;
        }
        public void SetMax(float newMax,bool KeepRatio = true)//keepRatio 按比例保留当前血量
        {
            float ratio = Max > 0f ? Current / Max : 1f;
            Max=newMax;
            Current=KeepRatio?Max*ratio:Math.Min(Current,Max);
            OnHealthChanged?.Invoke(Current, Max); 
        }
        public void TakeDamage(float amout)
        {
            if (IsDead || amout <= 0f) return;
            Current = Math.Max(0f, Current - amout);
            OnHealthChanged?.Invoke(Current, Max);
            if (IsDead) OnDied?.Invoke();
        }
        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f) return;
            Current = Math.Min(Max, Current + amount);
            OnHealthChanged?.Invoke(Current, Max);
        }
    }
}

