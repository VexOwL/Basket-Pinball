using System.Collections;
using UnityEngine;
using UnityEngine.Advertisements;

public class InterstitialAd : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener
{
    [SerializeField] string _AdUnitId = "Interstitial_iOS"; // for ANDROID "Interstitial_Android"

    private bool _isAdLoaded = false;
    
    public static InterstitialAd Instance { get; private set; }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        LoadAd();
    }

    public void LoadAd()
    {
        Debug.Log("Loading Ad: " + _AdUnitId);
        Advertisement.Load(_AdUnitId, this); 
    }

    public void ShowAd()
    {
        Debug.Log("Try showing Ad");
        
        if (_isAdLoaded)
        {
            Debug.Log("ADs: loaded. Showing...");

            Advertisement.Show(_AdUnitId, this);
        }
        else
        {
            Debug.Log("ADs: not loaded. Waiting for load...");

            StartCoroutine(WaitAndLoad());
        }
    }

    public void OnUnityAdsAdLoaded(string adUnitId)
    {
        _isAdLoaded = true;
        Debug.Log($"ADs: {adUnitId} loaded");
    }

    public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message) =>
        Debug.Log($"Error loading Ad: {error} - {message}");
    
    public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message) =>
        Debug.Log($"Error showing Ad: {error} - {message}");
    
    public void OnUnityAdsShowStart(string adUnitId) { }
    public void OnUnityAdsShowClick(string adUnitId) { }
    public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState)
    {
        LoadAd();
    }

    private IEnumerator WaitAndLoad()
    {
        while (!_isAdLoaded)
            yield return new WaitForSeconds(1);

        ShowAd();

        Debug.Log("ADs: loaded. Showing...");
    }
}
