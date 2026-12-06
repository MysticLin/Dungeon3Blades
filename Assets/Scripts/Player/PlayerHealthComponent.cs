using DungeonThreeBlades.Data;
using DungeonThreeBlades.Model;
using System.Collections;
using UnityEngine;
namespace DungeonThreeBlades.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerHealthComponent : MonoBehaviour,IDamageable
    {
        public const float HurtDuration = 0.15f;//持续时间
        public Health Health { get; private set; }  
        public bool IsDead=>Health!=null&&Health.IsDead;
        public bool IsHurt {  get; private set; }
        private PlayerController _controller;
        private PlayerStats _stats;
        private PlayerAnimatorBridge _anim;
        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _anim = GetComponent<PlayerAnimatorBridge>();
        }
        private void Start()
        {
            _stats=_controller.Stats;
            Health = new Health(_stats.MaxHealth);
            _stats.OnStatsChanged += () => Health.SetMax(_stats.MaxHealth);
            Health.OnDied += () => _anim?.PlayDeath();
        }
        public void TakeHit(DamageInfo info)
        {
            if (IsDead || Health == null) return;
            float finalDamage = _stats.ApplyDefense(info.Amount);
            Health.TakeDamage(finalDamage);
            if(IsDead)return;
            _controller.AddKnockback(info.KnockbackDir, info.KnockbackForce);
            _anim?.PlayHurt();
            StopAllCoroutines();
            StartCoroutine(HurtRoutine());
            Debug.Log("玩家受击，剩余血量：" + Health.Current);
        }
        private IEnumerator HurtRoutine()
        {
            IsHurt=true;
            yield return new WaitForSeconds(HurtDuration);
            IsHurt = false;
        }

    }
}

