using DungeonThreeBlades.Data;
using DungeonThreeBlades.Model;
using System.Collections;
using UnityEngine;
namespace DungeonThreeBlades.Player
{
    public enum AttackPhase { None, Windup, Active, Recovery }
    [RequireComponent(typeof(PlayerController))]
    public class PlayerCombat : MonoBehaviour
    {
        [Header("判定")]
        [SerializeField] private Transform attackOrigin;//挥砍中心
        [SerializeField] private LayerMask enemyHurtboxMask;
        [Header("按键")]
        [SerializeField] private KeyCode attackKey = KeyCode.J;
        public AttackPhase Phase { get; private set; } =AttackPhase.None;
        public bool IsAttacking=>Phase!=AttackPhase.None;
        public bool IsAttackLocked=>Phase==AttackPhase.Windup||Phase==
            AttackPhase.Active;
        public WeaponData CurrentWeapon => _inventory?.Current;
        public event System.Action<DamageInfo, Vector2> OnAttackHit;
        public event System.Action<WeaponData> OnAttackStarted;
        private PlayerController _controller;
        private PlayerStats _stats;
        private WeaponInventory _inventory;
        private PlayerAnimatorBridge _anim;
        private float _nextAttackTime;
        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _anim = GetComponent<PlayerAnimatorBridge>();
        }
        private void Start()
        {
            _stats=_controller.Stats;
            _inventory = _controller.Inventory;
        }
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) _inventory.SwitchTo(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) _inventory.SwitchTo(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) _inventory.SwitchTo(2);
            if (Input.GetKeyDown(KeyCode.Q)) _inventory.SwitchNext();
            if ((Input.GetKeyDown(attackKey) || Input.GetMouseButtonDown(0)) && Time.time >= _nextAttackTime)
                TryAttack();
        }
        public void TryAttack()
        {
            var weapon= CurrentWeapon;
            if (weapon == null || IsAttacking) return;
            StartCoroutine(AttackRoutine(weapon));
        }
        private IEnumerator AttackRoutine(WeaponData weapon)
        {
            //冷却：间隔和三段总长取最大值，再吃攻速加成
            float interval=Mathf.Max(weapon.AttackInterval,weapon.TotalDuration);
            _nextAttackTime=Time.time+interval/(1f+_stats.AttackSpeedBonus);
            OnAttackStarted?.Invoke(weapon);
            _anim?.PlayAttack(weapon.AnimSpeed);
            Phase=AttackPhase.Windup;
            yield return new WaitForSeconds(weapon.Windup);
            Phase=AttackPhase.Active;
            DoHitCheck(weapon); 
            yield return new WaitForSeconds(weapon.Active);
            Phase=AttackPhase.Recovery;
           yield return new WaitForSeconds(weapon.Recovery);
            Phase=AttackPhase.None;
        }
        private void DoHitCheck(WeaponData weapon)
        {
            Vector2 origin=attackOrigin!=null?(Vector2) attackOrigin.position:
                (Vector2)transform.position;
            //判定中心往前走半个身位，圆半径=武器range
            Vector2 center = origin + _controller.Facing * weapon.Range * 0.5f;
            var hits = Physics2D.OverlapCircleAll(center, weapon.Range, enemyHurtboxMask);
            foreach(var hit in hits)
            {
                var target = hit.GetComponent<IDamageable>() ?? hit.
                    GetComponentInParent<IDamageable>();
                if(target==null)continue;
                float dmg = _stats.RollDamage(Random.value, out bool isCrit);
                Vector2 dir=((Vector2)hit.transform.position-(Vector2)transform.position)
                    .normalized;
                if (dir == Vector2.zero) dir = _controller.Facing;
                var info = new DamageInfo(dmg, dir, weapon.KnockbackForce, weapon.HitStopTime,
                    isCrit);
                target.TakeHit(info);
                OnAttackHit?.Invoke(info, hit.transform.position);
            }
        }
        private void OnDrawGizmosSelected()
        {
            var weapon = Application.isPlaying ? CurrentWeapon : null;
            if(weapon==null)return;
            Vector2 origin=attackOrigin!=null?(Vector2)attackOrigin.position:
                (Vector2)transform.position;
            Vector2 facing = _controller != null ? _controller.Facing : Vector2.right;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(origin + facing * weapon.Range * 0.5f, weapon.Range);
        }
    }
}
