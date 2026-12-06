using DungeonThreeBlades.Data;
using DungeonThreeBlades.Model;
using DungeonThreeBlades.Player;
using System.Diagnostics.SymbolStore;
using System.IO.Compression;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.WindowsRuntime;
using TMPro.EditorUtilities;
using Unity.Profiling;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.Rendering;
namespace DungeonThreeBlades.Enemy
{
    /// <summary>
    /// 敌人根节点：数据+血量+受伤入口+移动
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyController : MonoBehaviour,IDamageable
    {
        [SerializeField] private EnemyData data;
        [SerializeField] private GameConfig config;
        [SerializeField] private int floor = 1;
        [Header("目标和判定")]
        [SerializeField] private Transform playerTransform;
        [SerializeField] private LayerMask playerHurtboxMask;
        [SerializeField] private float attackKnockbackForce = 3f;
        [SerializeField] private float attackCooldown = 0.8f;
        [SerializeField] private float hurtDuration = 0.2f;
        [SerializeField] private float knockbackDecay = 18f;
        public EnemyData Data=>data;
        public Health Health {  get; private set; }
        public EnemyStateMachine StateMachine { get; private set; }
        public EnemyCodeAnimator CodeAnimator { get; private set; }
        public bool IsDead=>Health!=null&&Health.IsDead;
        public float AttackCooldown=>attackCooldown;
        public float HurtDuration=>hurtDuration;

        public float MoveSpeed=>data!=null?data.MoveSpeed:0f;
        public float DetectRange=>data!=null?data.DetectRange:0f;
        public float AttackRange=>data!=null?data.AttackRange:0f;
        public float AttackPause => data != null ? data.AttackPause : 0f;
        public float LeashRange => data != null ? data.LeashRange : 0f;
        public float Damage => _damage;
        public Vector2 SpawnPosition { get; private set; }  
        public Transform PlayerTransform=>playerTransform;
        public Vector2 Facing { get; private set; }=Vector2.right;

        private Rigidbody2D _rb;
        private Collider2D[] _colliders;
        private Vector2 _moveVelocity;
        private Vector2 _knockbackVelocity;
        private float _damage;
        private bool _isSetup;
        private void Awake()
        {
           _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.freezeRotation=true;
            _colliders=GetComponentsInChildren<Collider2D>();
            CodeAnimator = GetComponent<EnemyCodeAnimator>();
            Health = new Health(1f);
            Health.OnDied += OnDied;
            StateMachine = new EnemyStateMachine(this);
            SpawnPosition = transform.position;
        }
        private void Start()
        {
            if (PlayerTransform == null)
            {
                var player = FindObjectOfType<PlayerController>();
                if(player!=null)playerTransform=player.transform;
            }
            if (!_isSetup && data != null) Setup(data, floor, config, transform.position);
        }
        private void Update()
        {
            StateMachine?.Tick(Time.deltaTime);
            CodeAnimator?.Tick(Time.deltaTime);
        }
        private void FixedUpdate()
        {
            _knockbackVelocity = Vector2.MoveTowards(_knockbackVelocity, Vector2.zero,
                knockbackDecay * Time.fixedDeltaTime);
            _rb.velocity = _moveVelocity + _knockbackVelocity;
        }
        ///<summary>
        ///生成敌人时候用：填数据，楼层、重置状态
        ///</summary>
       public void Setup(EnemyData newData,int floorNumber,GameConfig gameConfig,
           Vector2 spawnPos)
        {
            data = newData;
            floor = Mathf.Max(1, floorNumber);
            config = gameConfig;
            SpawnPosition = spawnPos;
            transform.position = spawnPos;
            float hpMul = config != null ? config.GetHpMultiplier(floor) : 1f;
            float dmgMul = config != null ? config.GetDamgeMultiplier(floor) : 1f;
            Health.Setup(data.MaxHealth * hpMul);
            _damage=data.Damage*dmgMul;
            //boss
            transform.localScale=Vector3.one*data.Scale;
            transform.rotation = Quaternion.identity;
            _moveVelocity = Vector2.zero;
            _knockbackVelocity = Vector2.zero;
            _rb.velocity = Vector2.zero;
            foreach (var c in _colliders) c.enabled = true;
            CodeAnimator?.ResetVisual(data);
            StateMachine?.ResetToIdle();
            _isSetup = true;
        }
        public void TakeHit(DamageInfo info)
        {
            if (IsDead || Health == null || data == null) return;
            Health.TakeDamage(info.Amount);
            if (IsDead) return;
            AddKnockback(info.KnockbackDir, info.KnockbackForce);
            StateMachine.EnterHurt();
        }
        private void OnDied()
        {
            _moveVelocity=Vector2.zero;
            _rb.velocity=Vector2.zero ;
            foreach(var c in _colliders)c.enabled=false;
            StateMachine.EnterDead();
            CodeAnimator?.PlayDeath();
        }
        //本帧的移动速度
        public void SetMoveVelocity(Vector2 velocity)=>_moveVelocity=velocity;
        public void AddKnockback(Vector2 dir,float force)
        {
            float resist = data != null ? data.KnockbackResistance : 0f;
            _knockbackVelocity += dir * force * (1f - resist);
        }
        public void FaceTowards(Vector2 worldPos)
        {
            Vector2 dir=worldPos-(Vector2)transform.position;
            if (dir.sqrMagnitude < 0.0001f) return;
            Facing=dir.normalized;
            if (Mathf.Abs(dir.x) > 0.01f) CodeAnimator?.SetFacing(dir.x > 0f ? 1 : -1);
        }
        public void TryHitPlayer()
        {
            if(playerTransform==null||IsDead) return;
            Vector2 center = (Vector2)transform.position + Facing * AttackRange * 0.5f;
            var hits = Physics2D.OverlapCircleAll(center, AttackRange, playerHurtboxMask);
            Debug.Log("敌人攻击判定，扫到：" + hits.Length);
            foreach (var hit in hits)
            {
                var target = hit.GetComponent<IDamageable>() ??
                    hit.GetComponentInParent<IDamageable>();
                if(target==null) continue;
                Vector2 dir = ((Vector2)hit.transform.position - (Vector2)transform.position).normalized;
                if (dir == Vector2.zero) dir = Facing;
                target.TakeHit(new DamageInfo(_damage, dir, attackKnockbackForce, 0.02f, false));
            }
        }
        private void OnDrawGizmosSelected()
        {
            if (data == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, data.DetectRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, data.AttackRange);
        }
    }
}

