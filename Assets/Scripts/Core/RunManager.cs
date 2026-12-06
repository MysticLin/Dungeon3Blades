using System;
using UnityEngine;
namespace DungeonThreeBlades.Core
{
    ///<summary>
    ///一局当前层、击杀数、用时、胜负
    ///</summary>
    public class RunManager : MonoBehaviour
    {
        public int CurrentFloor { get; private set; } = 1;
        public int Kills {  get; private set; }
        public float Elapsed {  get; private set; }
        public bool IsRunning {  get; private set; }
        //层数变化
        public event Action<int> OnFloorChanged;
        //是否获胜
        public event Action<bool,float,int> OnRunEnded;
        public void StartRun()
        {
            CurrentFloor = 1;
            Kills = 0;
            Elapsed = 0f;
            IsRunning = true;
            OnFloorChanged?.Invoke(CurrentFloor);
        }
        private void Update()
        {
            if (IsRunning) Elapsed += Time.deltaTime;
        }
        public void AddKill()=>Kills++;
        public void AdvanceFloor()
        {
            CurrentFloor++;
            OnFloorChanged?.Invoke(CurrentFloor);
        }
        public void Win() => EndRun(true);
        public void Lose()=>EndRun(false);
        private void EndRun(bool win)
        {
            if(!IsRunning)return;
            IsRunning=false;
            OnRunEnded?.Invoke(win, Elapsed, Kills);
        }
    }

}
