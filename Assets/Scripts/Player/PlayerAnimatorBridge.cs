using UnityEngine;
namespace DungeonThreeBlades.Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimatorBridge : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        private void Awake()
        {
            if(animator==null)animator=GetComponent<Animator>();
        }
        public void SetMove(float speed,bool isMoving)
        {
            if(animator==null)return;
            if (HasParam("MoveSpeed")) animator.SetFloat("MoveSpeed", speed);
            if (HasParam("IsMoving")) animator.SetBool("IsMoving", isMoving);
        }
        public void PlayAttack(float animSpeed)
        {
            if (animator == null) return;
            if (HasParam("AttackSpeed")) animator.SetFloat("AttackSpeed", animSpeed);
            if (HasParam("Attack")) animator.SetTrigger("Attack");
        }
        public void PlayHurt()
        {
            if(animator==null)return ;
            if (HasParam("Hurt")) animator.SetTrigger("Hurt");
        }
        public void PlayDeath()
        {
            if(animator==null)return ;
            if (HasParam("Die")) animator.SetTrigger("Die");
        }
        private bool HasParam(string name)
        {
            foreach(var p in animator.parameters)
                if(p.name==name)return true;
            return false;
        }
    }
}

