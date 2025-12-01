using System;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;

public class UgsBootstrap : MonoBehaviour
{
    // Diğer scriptler buraya await atabilir
    public static Task InitializationTask { get; private set; }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        if (InitializationTask == null)
        {
            InitializationTask = InitializeServicesAsync();
        }
    }

    private async Task InitializeServicesAsync()
    {
        try
        {
            await UnityServices.InitializeAsync();

            if (AuthenticationService.Instance.IsSignedIn)
                return;

#if UNITY_ANDROID
            // TODO: Google Play Games / Google Sign-In entegrasyonundan ID token al
            string googleIdToken = await GoogleSignInWrapper.GetIdTokenAsync();
            await AuthenticationService.Instance.SignInWithGoogleAsync(googleIdToken);
#elif UNITY_IOS
            // TODO: Apple Sign In entegrasyonundan ID token al
            string appleIdToken = await AppleSignInWrapper.GetIdTokenAsync();
            await AuthenticationService.Instance.SignInWithAppleAsync(appleIdToken);
#else
            // Editor veya başka platformlar için: şimdilik anonim login
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
#endif

            Debug.Log($"Auth success. PlayerId = {AuthenticationService.Instance.PlayerId}");
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }
}