using Client.Audio;
using Client.UI;
using Client.UI.Home;
using Client.UI.Utils;
using UnityEngine;

namespace Client
{
    public class MainSceneController : MonoBehaviour
    {
        [SerializeField] private Transform uiRoot;
        [SerializeField] private SplashView splashView;
        [SerializeField] private AudioManager audioManager;
        
        private void Awake()
        {
            // update your target frame rate here
            Application.targetFrameRate = 60;
            
            UIFramework.InitializeWithAddressables(uiRoot);
            
            // register for dependency injection
            var platform = Platform.WildlifePlatform;
            var services = new Services.Services(platform);
            
            UIFramework.Resolver.Register(platform);
            UIFramework.Resolver.Register(services);
            UIFramework.Resolver.Register(audioManager);
        }

        private async void Start()
        {
            var homeView = await UIFramework.Factory.CreateSelfControlled<HomeView, HomeViewModel>(new HomeViewModel());
            
            HookUiEvents();
            
            await splashView.Hide();

            await UIFramework.Navigator.Present(homeView, true);
        }
        
        private void HookUiEvents()
        {
            CustomButton.OnPress -= OnButtonPress;
            CustomButton.OnPress += OnButtonPress;
            CustomButton.OnRollover -= OnRollover;
            CustomButton.OnRollover += OnRollover;
        }

        private void OnRollover(CustomButton obj)
        {
            if (obj.rolloverSound)
            {
                audioManager.PlaySound(obj.rolloverSound);
            }
            else
            {
                audioManager.PlaySound(AudioConstants.SfxButtonRollover);
            }
        }

        private void OnButtonPress(CustomButton obj)
        {
            if (obj.pressedSound)
            {
                audioManager.PlaySound(obj.pressedSound);
            }
            else
            {
                audioManager.PlaySound(AudioConstants.SfxButtonPress);
            }
        }
    }
}