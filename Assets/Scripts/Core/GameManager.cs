using DungeonThreeBlades.Data;
using DungeonThreeBlades.UI;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace DungeonThreeBlades.Core
{
    public enum GameState { Playing,ChoosingAccessory,Win,Lose}
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private RunManager runManager;
        [SerializeField] private RoomManager roomManager;
        [SerializeField] private AccessoryChoicePanel choicePanel;
        [SerializeField] private Player.PlayerHealthComponent playerHealth;

        public GameState State { get; private set; } = GameState.Playing;
        public event Action<bool> OnGameEnded;
        private Action<AccessoryData> _choiceCallback;
        private bool _deathSubscribed;
        private void Start()
        {
            if (runManager != null)
                runManager.OnRunEnded+= HandleRunEnded;
            Time.timeScale = 1f;
            runManager?.StartRun();
            roomManager?.StartFloor(runManager != null ? runManager.CurrentFloor : 1);
        }
        private void Update()
        {
            if (!_deathSubscribed && playerHealth != null && playerHealth.Health != null)
            {
                playerHealth.Health.OnDied += HandlePlayerDied;
                _deathSubscribed = true;
            }
        }
        private void HandlePlayerDied()
        {
            runManager?.Lose();
        }
        private void HandleRunEnded(bool win, float time, int kills)
        {
            State = win ? GameState.Win : GameState.Lose;
            Time.timeScale = 0f;
            OnGameEnded?.Invoke(win);
        }
        //开宝箱：暂停，三选一
        public void BeginChoice(List<AccessoryData> options, Action<AccessoryData> onChosen)
        {
            if (options == null || options.Count == 0)
            {
                onChosen?.Invoke(null);
                return;
            }
            State=GameState.ChoosingAccessory;
            Time.timeScale = 0f;
            _choiceCallback=onChosen;
            choicePanel.Show(options, HandleChosen);
        }
        private void HandleChosen(AccessoryData chosen)
        {
            choicePanel.Hide();
            State=GameState.Playing;
            Time.timeScale = 1f;
            var cb=_choiceCallback;
            _choiceCallback = null;
            cb?.Invoke(chosen);
        }
        public void Resetart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}

