using DungeonThreeBlades.Data;
using DungeonThreeBlades.Model;
using UnityEngine;
namespace DungeonThreeBlades.Player
{
    ///<summary>
    ///玩家移动+朝向
    /// rigidbody2d驱动
    ///</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("开局武器（1/2/3切换，q轮换）")]
        [SerializeField] private WeaponData[] startingWeapons=new WeaponData[0];
        [Header("手感")]
        [SerializeField] private float knockbackDecay = 18f;//击退速度衰减
        public PlayerStats Stats { get; private set; }
        public WeaponInventory Inventory { get; private set; }
        public Vector2 MoveInput { get; private set; }
        public Vector2 Facing { get;private set; }=Vector2.right;
        public bool IsMoving => MoveInput.sqrMagnitude > 0.01f;
        private Rigidbody2D _rb;
        private PlayerCombat _combat;
        private PlayerHealthComponent _health;
        private PlayerAnimatorBridge _anim;
        private Vector2 _knockbackVelocity;
        private void Awake()
        {
            _rb=GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            Stats=new PlayerStats();
            Inventory = new WeaponInventory();
            Inventory.Init(startingWeapons);
            _combat = GetComponent<PlayerCombat>();
            _health = GetComponent<PlayerHealthComponent>();
            _anim = GetComponent<PlayerAnimatorBridge>();
        }
        private void Start()
        {
            Inventory.OnWeaponChanged +=(weapon,_) =>
            Stats.Recalculate(Inventory.Current);
            Stats.Recalculate(Inventory.Current);
        }
        private void Update()
        {
            if (IsDeadOrLocked())
                MoveInput = Vector2.zero;
            else
            {
                MoveInput=new Vector2(Input.GetAxisRaw("Horizontal"),
                    Input.GetAxisRaw("Vertical")).normalized;
                if (MoveInput.sqrMagnitude > 0.01f) Facing = MoveInput;
            }
            //朝向
            if (Mathf.Abs(MoveInput.x) > 0.01f)
            {
                var s = transform.localScale;
                s.x = Mathf.Abs(s.x) * Mathf.Sign(MoveInput.x);
                transform.localScale = s;
            }
            _anim?.SetMove(IsMoving ? Stats.MoveSpeed : 0f, IsMoving);
        }
        private void FixedUpdate()
        {
            Vector2 moveVel=CanMove()?MoveInput*Stats.MoveSpeed:Vector2.zero;
            _knockbackVelocity = Vector2.MoveTowards(_knockbackVelocity, Vector2.zero,
                knockbackDecay * Time.fixedDeltaTime);
            _rb.velocity = moveVel + _knockbackVelocity;
        }
        public bool CanMove()=>!IsDeadOrLocked();
        public void AddKnockback(Vector2 dir, float force)
        {
            _knockbackVelocity += dir * force;
        }
        private bool IsDeadOrLocked()
        {
            if (_health != null && _health.IsDead) return true;
            if (_health != null && _health.IsHurt) return true;
            if (_combat != null && _combat.IsAttackLocked) return true;
            return false;
        }
    }
}

