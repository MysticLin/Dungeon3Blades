using DungeonThreeBlades.Player;
using System;
using UnityEngine;
namespace DungeonThreeBlades.Systems
{
    public class InteractTrigger : MonoBehaviour
    {
        public event Action<InteractTrigger> OnPlayerEnter;
        private bool _consumed;
        public void ResetTrigger()=>_consumed=false;
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if(_consumed)return;
            if(collision.GetComponentInParent<PlayerController>()==null)return;
            _consumed=true;
            OnPlayerEnter?.Invoke(this);
        }
    }

}
