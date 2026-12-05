using UnityEngine;


namespace DungeonThreeBlades.Data
{
    ///<summary>
    ///一次命中的全部信息，由攻击方打包、受击方消费。
    ///受击方只认这里，不知道攻击者是谁
    ///</summary>>
    public struct DamageInfo
    {
        public float Amount;//最终伤害
        public Vector2 KnockbackDir;//击退方向
        public float KnockbackForce;//击退力度
        public float HitStopTime;//命中顿多少秒
        public bool IsCrit;//是否暴击（变色）
        public DamageInfo(float amount, Vector2 knockbackDir
         , float knockbackForce, float hitStopTime, bool isCrit)
        {
            Amount = amount;
            KnockbackDir = knockbackDir;
            KnockbackForce = knockbackForce;
            HitStopTime = hitStopTime;
            IsCrit = isCrit;
        }
    }

}
