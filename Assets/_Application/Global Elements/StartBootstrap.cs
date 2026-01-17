using UnityEngine;

public class StartBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        try
        {
            double screenRefreshRate = Screen.currentResolution.refreshRateRatio.value;
            Application.targetFrameRate = (int)screenRefreshRate;

            Debug.Log("Target frame rate: " + Application.targetFrameRate);
        }
        catch (System.Exception exception)
        {
            Debug.LogError(exception);
            
            Application.targetFrameRate = 60;
        }
    }

}