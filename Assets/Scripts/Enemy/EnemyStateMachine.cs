using UnityEngine;
namespace DungeonThreeBlades.Enemy
{
    public enum EnemyState { Idle, Chase, Attack, Hurt, Dead }
    public class EnemyStateMachine
    {
        public EnemyState Current {  get; private set; }=EnemyState.Idle;
        private readonly EnemyController _enemy;
        private float _stateTime;
        private float _attackCooldownTimer;
        private bool _hasHitThisAttack;//一次冲刺只判定一次伤害
        private bool _returning;// 脱战返回出生点；
        private const float LungeDuration = 0.12f;//冲刺段时长
        private const float DeadAliveTime = 0.8f;
        public EnemyStateMachine(EnemyController enemy) { _enemy = enemy; }
        public void ResetToIdle()
        {
            _attackCooldownTimer = 0f;
            _returning = false;
            ChangeState(EnemyState.Idle);
        }
        //收到伤害入口
        public void EnterHurt()
        {
            if (Current == EnemyState.Dead) return;
            ChangeState(EnemyState.Hurt);
        }
        public void EnterDead() => ChangeState(EnemyState.Dead);
        private void ChangeState(EnemyState next)
        {
            if(Current==next)return;
            if (Current == EnemyState.Attack)
                _enemy.CodeAnimator?.SetAttackWindup(false);
            Current=next;
            _stateTime = 0f;
            if (next == EnemyState.Attack)
            {
                _hasHitThisAttack=false;
                _enemy.CodeAnimator?.SetAttackWindup(true);
            }
            if (next == EnemyState.Hurt) _enemy.CodeAnimator?. PlayHurt();
        }
        public void Tick(float dt)
        {
            _stateTime += dt;
            if (_attackCooldownTimer > 0f) _attackCooldownTimer -= dt;
            if (_enemy.Data == null) return;
            switch (Current)
            {
                case EnemyState.Idle: TickIdle(); break;
                case EnemyState.Chase: TickChase(); break;
                case EnemyState.Attack: TickAttack(); break;
                case EnemyState.Hurt: TickHurt(); break;
                case EnemyState.Dead: TickDead(); break;
            }
        }
        private float DistanceToPlayer()
        {
            if(_enemy.PlayerTransform==null)return float.MaxValue;
            return Vector2.Distance(_enemy.transform.position,
                _enemy.PlayerTransform.position);
        }
        private void TickIdle()
        {
            if (Vector2.Distance(_enemy.transform.position, _enemy.SpawnPosition) > 0.2f)
            {
                _enemy.CodeAnimator?.SetMoving(true);
                if (MoveToward(_enemy.SpawnPosition, _enemy.MoveSpeed))
                {
                    _enemy.SetMoveVelocity(Vector2.zero);
                    _enemy.CodeAnimator?.SetMoving(false);
                }
                return;
            }
            _enemy.SetMoveVelocity(Vector2.zero);
            _enemy.CodeAnimator?.SetMoving(false);
            if (DistanceToPlayer() <= _enemy.DetectRange) 
                ChangeState(EnemyState.Chase);
        }
        private void TickChase()
        {
            var player=_enemy.PlayerTransform;
            if (player==null)
            {
                ChangeState(EnemyState.Idle);
                return;
            }
            //脱战：离出生点太远
            float disFromSpawn = Vector2.Distance(_enemy.transform.position,
                _enemy.SpawnPosition);
            if (_returning || disFromSpawn > _enemy.LeashRange)
            {
                _returning = true;
                _enemy.CodeAnimator?.SetMoving(true);
                if (MoveToward(_enemy.SpawnPosition, _enemy.MoveSpeed))
                {
                    _returning = false;
                    ChangeState(EnemyState.Idle);
                }
                return;
            }
            float dist=DistanceToPlayer();
            if (dist > _enemy.DetectRange * 1.5f)
            {
               _returning= true;
                return;
            }
            if (dist <= _enemy.AttackRange&&_attackCooldownTimer<=0f)
            {
                ChangeState(EnemyState.Attack);
                return;
            }
            MoveToward(player.position, _enemy.MoveSpeed);
            _enemy.CodeAnimator?.SetMoving(true);
        }
        private bool MoveToward(Vector2 target,float speed)
        {
            Vector2 pos=_enemy.transform.position;
            Vector2 to=target-pos;
            if (to.sqrMagnitude<0.15f*0.15f)
            {
                _enemy.SetMoveVelocity(Vector2.zero);
                return true;
            }
            Vector2 dir=to.normalized;
            _enemy.SetMoveVelocity(dir * speed);
            _enemy.FaceTowards(target);
            return false;
        }
        private void TickAttack()
        {
            var player=_enemy.PlayerTransform;
            if (player == null) { ChangeState(EnemyState.Idle);return; }
            if (_stateTime < _enemy.AttackPause)//前摇
            {
                _enemy.SetMoveVelocity(Vector2.zero);
                _enemy.FaceTowards(player.position);
                return;
            }
            if (_stateTime < _enemy.AttackPause + LungeDuration)
            {
                _enemy.CodeAnimator?.SetAttackWindup(false);
                if (!_hasHitThisAttack)
                {
                    _hasHitThisAttack = true;
                    _enemy.TryHitPlayer();
                }
                Vector2 dir=((Vector2)player.position-
                    (Vector2)_enemy.transform.position).normalized;
                if (dir == Vector2.zero) dir = _enemy.Facing;
                _enemy.SetMoveVelocity(dir * _enemy.MoveSpeed * 3f);
                return;
            }
            //打完
            _attackCooldownTimer=_enemy.AttackCooldown;
            _enemy.SetMoveVelocity(Vector2.zero);
            ChangeState(EnemyState.Chase);
        }
        private void TickHurt()
        {
            if (_stateTime >= _enemy.HurtDuration)
                ChangeState(DistanceToPlayer() <= _enemy.DetectRange ? EnemyState.Chase
                    : EnemyState.Idle);
        }
        private void TickDead()
        {
            if(_stateTime>=DeadAliveTime)_enemy.gameObject.SetActive(false);
        }
    }


}
