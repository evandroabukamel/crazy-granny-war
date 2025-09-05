using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Client.Audio;

namespace Client.Menu
{
    public class SceneController : MonoBehaviour
    {
        public static SceneController Instance { get; private set; }

        [Header("Scene Names")] [SerializeField]
        private string menuSceneName = "Menu";

        [SerializeField] private string gameplaySceneName = "Arena01";

        [Header("Menu Prefab References")] 
       [SerializeField] private GameObject bottomMenu;
       [SerializeField] private GameObject canvasMenu;

        // Match status 
        public bool winMatch { get; set; }
        public bool endMacth { get; set; }
        
        [HideInInspector] public int playerBaseSize;
        [HideInInspector] public int enemyBaseSize;

        // Phase status control by GameUI script -> Clock 
        public bool firstPhase { get; set; } = true;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            AudioConstants.PlayMusic("music_menu");
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            Instance = null;
        }

        // Menu button functions
        public void LoadMenu()
        {
            AudioConstants.SetMusicVolume(0.5f);
            AudioConstants.PlayMusic("music_menu");
            canvasMenu.SetActive(true);
            SceneManager.UnloadSceneAsync(gameplaySceneName);

            // Reset phase status and match status
            firstPhase = true;
            endMacth = false;
            winMatch = false;
        }

        public void LoadGameplay()
        {
            AudioConstants.SetMusicVolume(0.5f);
            AudioConstants.PlayMusic("music_gameplay");
            canvasMenu.SetActive(false);
            StartCoroutine(LoadAndSetActiveRoutine(gameplaySceneName));
        }

        private IEnumerator LoadAndSetActiveRoutine(string sceneName)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            if (op == null)
            {
                yield break;
            }

            while (!op.isDone)
                yield return null;

            Scene loadedScene = SceneManager.GetSceneByName(sceneName);
            if (loadedScene.IsValid() && loadedScene.isLoaded)
            {
                SceneManager.SetActiveScene(loadedScene);
            }
        }

        public void LoadSquadScreen()
        {
            if (bottomMenu) bottomMenu.SetActive(false);
        }

        public void LoadMenuFromSquad()
        {
            if (bottomMenu) bottomMenu.SetActive(true);
        }

    }
}
