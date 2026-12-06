using DungeonThreeBlades.Data;
using UnityEngine;
namespace DungeonThreeBlades.Enemy
{
    public class EnemyCodeAnimator : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Transform visual;
        [SerializeField] private bool spriteFacesLeft = true;
        private Sprite[] _frames;
        private float _fps = 6f;
        private float _frameTimer;
        private int _frameIndex;
        private bool _isMoving;
        private float _bobTime;

        private float _flashTimer;//受伤闪白
        private bool _windup; //攻击前摇：后仰加变红
        private float _deathTimer = -1f; //>=0表示死亡动画进行中
        private Vector3 _visualBaseScale=Vector3.one;
        private int _facingSign = 1;

        private static readonly Color FlashColor = new Color(2.5f, 2.5f, 2.5f);
        private static readonly Color WindupColor = new Color(1f, 0.4f, 0.4f);

        private const float FlashiDuration = 0.08f;
        private const float DeathFallDuration=0.25f;//0.25s倒地
        private const float DeathFadeDuration = 0.5f;
        private void Awake()
        {
            if (spriteRenderer == null) spriteRenderer =
                    GetComponentInChildren<SpriteRenderer>();
            if (visual == null && spriteRenderer != null) visual =
                    spriteRenderer.transform;
            if(visual!=null)_visualBaseScale=visual.localScale;
        }
        public void ResetVisual(EnemyData data)
        {
            _frames = data != null ? data.IdleFrames : null;
            _fps = data != null ? data.IdleFps : 6f;
            _frameIndex = 0;
            _frameTimer = 0f;
            _flashTimer = 0f;
            _windup = false;
            _deathTimer = -1f;
            if (visual != null)
            {
                visual.localPosition = Vector3.zero;
                visual.localRotation = Quaternion.identity;
                ApplyScale();
            }
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.white;
                if (_frames != null && _frames.Length > 0) spriteRenderer.sprite = _frames[0];
            }
        }
        public void SetMoving(bool moving)=>_isMoving=moving;
        public void SetFacing(int sign)
        {
            int effective=spriteFacesLeft?-sign:sign;
            _facingSign = effective >= 0 ? 1 : -1;
            ApplyScale();
        }
        public void PlayHurt() => _flashTimer = FlashiDuration;
        public void SetAttackWindup(bool on) => _windup = on;
        public void PlayDeath()
        {
            _windup = false;
            _deathTimer = 0f;
        }
        public void Tick(float dt)
        {
            if (spriteRenderer == null || visual == null) return;
            if (_deathTimer >= 0f) { TickDeath(dt); return; }
            if (_flashTimer > 0f)
            {
                _flashTimer -= dt;
                spriteRenderer.color = FlashColor;
                if (_flashTimer <= 0f) spriteRenderer.color = _windup ? WindupColor :
                        Color.white;
            }
            else
            {
                spriteRenderer.color = _windup ? WindupColor : Color.white;
            }
            ApplyScale();
            Vector3 p = visual.localPosition;
            p.x = _windup ? -0.08f * _facingSign : 0f;
            if(_isMoving)
            {
                _bobTime += dt;
                p.y = Mathf.Abs(Mathf.Sin(_bobTime * 8f)) * 0.06f;
            }
            else
            {
                p.y = 0f;
            }
            visual.localPosition = p;
            if (_frames != null && _frames.Length > 0)
            {
                _frameTimer += dt;
                float interval = 1f / Mathf.Max(1f, _fps);
                if (_frameTimer >= interval)
                {
                    _frameTimer -= interval;
                    _frameIndex = (_frameIndex + 1) % _frames.Length;
                    spriteRenderer.sprite = _frames[_frameIndex];
                }
            }
        }
        private void TickDeath(float dt)
        {
            _deathTimer += dt;
            float t = Mathf.Clamp01(_deathTimer / DeathFallDuration);
            visual.localRotation = Quaternion.Euler(0f, 0f, -90f * t * _facingSign);
            if (_deathTimer > DeathFallDuration)
            {
                float a = 1f - Mathf.Clamp01((_deathTimer - DeathFallDuration) / DeathFadeDuration);
                var c = spriteRenderer.color;
                c.a = a;
                spriteRenderer.color = c;
            }
        }
        private void ApplyScale()
        {
            if (visual == null) return;
            float squashY = _flashTimer > 0f ? 0.8f : 1f;
            visual.localScale=new Vector3(_visualBaseScale.x * _facingSign,
                _visualBaseScale.y * squashY, _visualBaseScale.z);
        }
    }
}

