using UnityEngine;
using UnityEngine.Advertisements;
using System.Collections;
#if PLATFORM_IOS
using Unity.Advertisement.IosSupport;
#endif

public class InitializeUnityAds : MonoBehaviour, IUnityAdsInitializationListener
{
    private string _GameId = "5980093";
    private bool _testMode = false;

    private InterstitialAd _interstitialAd;
    
    void Awake()
    {
        _interstitialAd = GetComponent<InterstitialAd>();
        
        InitializeAds();   
    }

    public void InitializeAds()
    {
        Debug.Log("ADs: initializing - ID: " + _GameId + " - Test: " + _testMode);

#if PLATFORM_IOS
        ATTracking(); 
#endif

        if (!Advertisement.isInitialized && Advertisement.isSupported)
            Advertisement.Initialize(_GameId, _testMode, this);
    }

    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads initialization complete.");
        if (Advertisement.isInitialized) 
        {
            _interstitialAd.LoadAd();
        }
        else
        {
            Debug.LogError("Ads not initialized!");
        }
    }
 
    public void OnInitializationFailed(UnityAdsInitializationError error, string message) =>
        Debug.Log($"Unity Ads Initialization Failed: {error} - {message}");


#if PLATFORM_IOS
    private void ATTracking()
    {
        var status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();

        switch (status)
        {
            case ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED:
                ATTrackingStatusBinding.RequestAuthorizationTracking();
                StartCoroutine(WaitForATTAndInit());
                break;
            case ATTrackingStatusBinding.AuthorizationTrackingStatus.AUTHORIZED:
                //InitializeAds();
                break;
            case ATTrackingStatusBinding.AuthorizationTrackingStatus.RESTRICTED:
                break;
        }
    }

    private IEnumerator WaitForATTAndInit()
    {
        while (ATTrackingStatusBinding.GetAuthorizationTrackingStatus() ==
               ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
        {
            yield return null;
        }

        var status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();
        ApplyPrivacySettings(status);
        InitializeAds();
    }


    void ApplyPrivacySettings(ATTrackingStatusBinding.AuthorizationTrackingStatus status)
    {
        if (status != ATTrackingStatusBinding.AuthorizationTrackingStatus.AUTHORIZED)
        {
            Debug.Log("ATT denied — disable personalized advertising");

            MetaData gdprMetaData = new MetaData("gdpr");
            gdprMetaData.Set("consent", "false");
            Advertisement.SetMetaData(gdprMetaData);

            MetaData privacyMetaData = new MetaData("privacy");
            privacyMetaData.Set("consent", "false");
            Advertisement.SetMetaData(privacyMetaData);

            MetaData ccpaMetaData = new MetaData("ccpa");
            ccpaMetaData.Set("consent", "false");
            Advertisement.SetMetaData(ccpaMetaData);
        }
        else
        {
            Debug.Log("ATT is allowed — personalized advertising is enabled");
        }
    }
#endif
}
