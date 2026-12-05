namespace DungeonThreeBlades.Data
{
    ///<summary>
    ///攻击方只认识这个接口，不认识目标是谁
    ///</summary>>
    public interface IDamageable
    {
        void TakeHit(DamageInfo info);
    }
}

