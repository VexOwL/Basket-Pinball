using System.Collections;
using System.Threading.Tasks;
using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;

public class TrackingUserExperience : MonoBehaviour
{
    public static TrackingUserExperience Instance;

    [Header("Events names")]
    [SerializeField] private string _eventLevelStart = "e_level_start";
    [SerializeField] private string _eventLevelEnd = "e_level_end";
    [SerializeField] private string _eventScreenChange = "e_screen_change";

    [Header("Parameters events names")]
    //_parameterLevelIndex -> Type Parameter - Integer
    [SerializeField] private string _parameterLevelIndex = "p_level_index";
    //_parameterLevelResult -> Type Parameter - Boolen
    [SerializeField] private string _parameterLevelResult = "p_level_result";
    //_parameterLevelScore -> Type Parameter - Integer
    [SerializeField] private string _parameterLevelScore = "p_level_score";
    //_parameterNameScreen -> Type Parameter - string
    [SerializeField] private string _parameterNameScreen = "p_nameView";

    private Task _initializeTask;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        _initializeTask = UnityServices.InitializeAsync();
        StartCoroutine(WaitForInitialization());
    }

    private IEnumerator WaitForInitialization()
    {
        yield return new WaitUntil(() => _initializeTask.IsCompleted);
        AnalyticsService.Instance.StartDataCollection();
    }

    void Start()
    {
        AnalyticsService.Instance.StartDataCollection();
    }

    public enum NameView
    {
        MenuScreen,
        GameScreen,
        LevelsScreen,
        SettingsScreen,
        LeaderboardScreen,
        TutorialScreen
    }

    /// <summary>
    /// Sending a level start event.
    /// </summary>
    /// <param name="numberLvl">The level index (default = -1, if there are no levels in the game).</param>
    public void StartLevel(int numberLvl = -1)
    {
        if(!_initializeTask.IsCompleted) return;
        
        CustomEvent myEvent = new CustomEvent(_eventLevelStart)
        {
            {_parameterLevelIndex, numberLvl}
        };

        AnalyticsService.Instance.RecordEvent(myEvent);
        AnalyticsService.Instance.Flush();

        Debug.Log($"[Analytics] Event sent: {_eventLevelStart} | Parameters: {_parameterLevelIndex} = {numberLvl}");
    }

    /// <summary>
    /// Sending an event about the results.
    /// </summary>
    /// <param name="isWin">The result of the game. Victory is "true", Defeat is "false".</param>
    /// <param name="score">Level Result.</param>
    /// <param name="numberLvl">The level index (default = -1, if there are no levels in the game).</param>
    public void ResultLevel(bool isWin = true, int score = 0, int numberLvl = -1)
    {
        if(!_initializeTask.IsCompleted) return;
        
        CustomEvent myEvent = new CustomEvent(_eventLevelEnd)
        {
            {_parameterLevelIndex, numberLvl},
            {_parameterLevelResult, isWin},
            {_parameterLevelScore, score}
        };

        AnalyticsService.Instance.RecordEvent(myEvent);
        AnalyticsService.Instance.Flush();

        Debug.Log($"[Analytics] Event sent: {_eventLevelEnd} | Parameters: {_parameterLevelIndex} = {numberLvl}; " +
            $"{_parameterLevelResult} = {isWin}; {_parameterLevelScore} = {score}");
    }

    /// <summary>
    /// Sending a screen change event.
    /// </summary>
    /// <param name="nameView">Screen name.</param>
    public void ScreenСhange(NameView nameView)
    {
        if(!_initializeTask.IsCompleted) return;

        CustomEvent myEvent = new CustomEvent(_eventScreenChange)
        {
            {_parameterNameScreen, nameView.ToString()}
        };

        AnalyticsService.Instance.RecordEvent(myEvent);
        AnalyticsService.Instance.Flush();

        Debug.Log($"[Analytics] Event sent: {_eventScreenChange} | Parameters: {_parameterNameScreen} = {nameView.ToString()}");
    }
}
