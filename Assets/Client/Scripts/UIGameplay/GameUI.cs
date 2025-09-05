using Client.Camera;
using Client.Gameplay;
using Client.Menu;
using Client.Player;
using TMPro;
using UnityEngine;

namespace Client.UIGameplay
{
    public class GameUI : MonoBehaviour
    {
        public static GameUI Singleton;
        
        [Header("Gameplay Prefab References")] //
        [SerializeField] private GameObject winView;
        [SerializeField] private GameObject loseView;
        [SerializeField] private GameObject resultsView;

        [Header("Clock Settings")] //
        [SerializeField] private TextMeshProUGUI clock;
        [SerializeField] private TextMeshProUGUI phaseIndicator;
        [SerializeField] private float firstPhaseTimeInSeconds = 60f;
        [SerializeField] private float secondPhaseTimeInSeconds = 45f;

        [Header("Construction")] //
        [SerializeField] private GameObject counters;
        [SerializeField] private TextMeshProUGUI materialStackCount;
        [SerializeField] private TextMeshProUGUI materialMaxStack;

        [Header("Joysticks")] //
        [SerializeField] private GameObject attackButtons;

        [Header("Camera")] //
        [SerializeField] private CameraFollow cameraFollow;
        
        private float _currentTime;
        private bool _gameEnded = false;
        private bool _isFirstPhase = true;
        private bool _phaseTransitionComplete = false;
        
        private void Awake()
        {
            if (Singleton == null)
            {
                Singleton = this;
            }
        }

        private void OnDestroy()
        {
            Singleton = null;
        }

        private void Start()
        {
            StartGame();
        }

        public void StartGame()
        {
            _gameEnded = false;
            _isFirstPhase = true;
            _phaseTransitionComplete = false;
            _currentTime = firstPhaseTimeInSeconds;
            materialMaxStack.text = $"/{MaterialCollector.StackLimit}";

            UpdateClockDisplay();
            UpdatePhaseUI();

            if (SceneController.Instance != null)
            {
                SceneController.Instance.endMacth = false;
            }
        }

        void Update()
        {
            if (!_gameEnded)
            {
                UpdateClock();
            }
        }

        // Update clock
        private void UpdateClock()
        {
            if (_currentTime > 0)
            {
                _currentTime -= Time.deltaTime;
                UpdateClockDisplay();
            }
            else
            {
                _currentTime = 0;

                if (_isFirstPhase && !_phaseTransitionComplete)
                {
                    TransitionToSecondPhase();
                }
                else
                {
                    _gameEnded = true;
                    GameplayEvents.MatchFinishEvent.Invoke();
                    
                    if (SceneController.Instance != null)
                    {
                        SceneController.Instance.endMacth = true;
                    }

                    ShowGameResults();
                }
            }
        }

        private void UpdateClockDisplay()
        {
            if (clock != null)
            {
                int minutes = Mathf.FloorToInt(_currentTime / 60);
                int seconds = Mathf.FloorToInt(_currentTime % 60);
                clock.text = string.Format("{0}:{1:00}", minutes, seconds);
            }
        }

        // Transition phase
        private void TransitionToSecondPhase()
        {
            _isFirstPhase = false;
            _phaseTransitionComplete = true;
            _currentTime = secondPhaseTimeInSeconds;
            cameraFollow.SetLookAt();
            UpdateClockDisplay();
            UpdatePhaseUI();
            GameplayEvents.TransitionToSecondPhaseEvent.Invoke();

            if (SceneController.Instance != null)
            {
                SceneController.Instance.firstPhase = false;
            }
        }

        private void UpdatePhaseUI()
        {
            if (phaseIndicator != null)
            {
                if (_isFirstPhase)
                {
                    phaseIndicator.text = "Build!";
                    counters.SetActive(true);
                    attackButtons.SetActive(false);
                }
                else
                {
                    phaseIndicator.text = "Attack!";
                    counters.SetActive(false);
                    attackButtons.SetActive(true);
                }
            }
        }

        //Menu control functions
        public void ShowGameResults()
        {
            resultsView.SetActive(true);

            if ((SceneController.Instance != null && SceneController.Instance.winMatch) ||
                (SceneController.Instance.playerBaseSize > SceneController.Instance.enemyBaseSize))
            {
                winView.SetActive(true);
            }
            else
            {
                loseView.SetActive(true);
            }
        }

        public void ToMenu()
        {
            if (winView != null) winView.SetActive(false);
            if (loseView != null) loseView.SetActive(false);
            if (resultsView != null) resultsView.SetActive(false);
            SceneController.Instance.LoadMenu();
        }

        public void SetMaterialStackCount(int newAmount)
        {
            materialStackCount.text = newAmount.ToString();
        }
    }
}
