using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public enum RunState
{
    Round,
    OpeningShop,
    Shop
}

public enum RoundState
{
    Selecting,
    Rolling,
    Scoring
}

public class GameState : MonoBehaviour
{
    public static GameState Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    [SerializeField] private GameModeSO m_GameMode;

    [Header("Round Info Texts")]
    [SerializeField] private TextMeshProUGUI m_RoundText;
    [SerializeField] private TextMeshProUGUI m_HandText;
    [SerializeField] private TextMeshProUGUI m_RollsText;
    [SerializeField] private TextMeshProUGUI m_InRoundCashText;

    [Header("Scoring")]
    [SerializeField] private ScoreHandler m_ScoreHandler;
    [SerializeField] private ScoreConfigSO m_ScoreConfig;

    [Header("Cameras And Canvas")]
    [SerializeField] private Camera m_RoundCamera;
    [SerializeField] private GameObject m_RoundCanvas;
    [SerializeField] private GameObject m_RoundUIObjects;
    [SerializeField] private GameObject m_ShopUIObjects;
    [SerializeField] private StatTransitionCover m_StatCover;

    [Space]
    [Header("Shop")]
    [SerializeField] private ShopManager m_ShopManager;
    [SerializeField] private TextMeshProUGUI m_InShopCashText;

    [Header("Round")]
    [SerializeField] private RoundDiceBar m_RoundDiceBar;

    private RunState m_CurrentRunState = RunState.Round;
    private RoundState m_CurrentRoundState = RoundState.Selecting;

    private int m_RoundsToWin = 0;
    private int m_AttemptsPerRound = 0;
    private int m_RollsPerHand = 0;
    private float m_StartingRoundScoreToBeat = 50;

    private int m_CurrentRound = 0;
    private int m_AttemptsLeft = 0;
    private int m_RollsLeft = 0;

    private int m_CurrentCashAmount = 0;

    private List<DiceController> m_CurrentRollingDice = new List<DiceController>();

    private TransitionHandler m_TransitionHandler;

    void Start()
    {
        m_TransitionHandler = gameObject.GetComponent<TransitionHandler>();
        StartGame();
    }

    private void Update()
    {
        if (Keyboard.current.uKey.wasPressedThisFrame)
        {
           WinRound();
        }

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            m_CurrentCashAmount += 100;
        }

        if (m_CurrentRoundState == RoundState.Rolling)
        {
            foreach(DiceController controller in m_CurrentRollingDice)
            {
                if (controller.GetDiceStatus() == DiceStatus.Rolling)
                    return;
            }

            m_CurrentRollingDice.Clear();
            m_CurrentRoundState = RoundState.Selecting;
        }
    }

    public void StartGame()
    {
        if (!m_GameMode)
        {
            Debug.LogError("GameState Failed: Can't start game because no GameMode is chosen");
            return;
        }

        if (!m_ScoreHandler)
        {
            Debug.LogError("GameState Failed: No scorehandler found");
            return;
        }

        if (!m_ScoreConfig)
        {
            Debug.LogError("GameState Failed: No score config assigned");
            return;
        }

        m_RoundsToWin = m_GameMode.RoundsToWin;
        m_AttemptsPerRound = m_GameMode.AttemptsPerRound;
        m_RollsPerHand = m_GameMode.RollsPerHand;

        m_CurrentCashAmount = 0;
        GiveCash(3);

        m_ScoreHandler.SetupScoreConfig(m_ScoreConfig);
        DiceCollection.Instance.SetupStarterDice(m_GameMode);
        m_RoundUIObjects.SetActive(true);
        m_ShopUIObjects.SetActive(false);
        m_TransitionHandler.TriggerTransition("GameStart", true);

        StartFirstRound();
    }

    public void UpdateScoreHandler()
    {
        m_ScoreHandler.UpdateScoreVisualizer();
    }

    public RoundState GetRoundState()
    {
        return m_CurrentRoundState;
    }
    
    public void StartFirstRound()
    {
        m_RoundDiceBar.FillDiceBar();

        m_CurrentRound++;
        m_AttemptsLeft = m_AttemptsPerRound;
        m_RollsLeft = m_GameMode.RollsPerHand;

        m_CurrentRunState = RunState.Round;

        m_RoundCanvas.SetActive(true);
        m_RoundCamera.enabled = true;

        m_ScoreHandler.SetRoundScoreToBeat(Mathf.RoundToInt(m_StartingRoundScoreToBeat));
        UpdateText();
    }

    public void StartNewRound()
    {
        m_StatCover.StartTransition(false, OnCovered: () =>
        {
            SetupRoundUI();
        });
    }

    private void SetupRoundUI()
    {
        m_RoundDiceBar.FillDiceBar();

        m_CurrentRound++;
        m_AttemptsLeft = m_AttemptsPerRound;
        m_RollsLeft = m_GameMode.RollsPerHand;
        m_StartingRoundScoreToBeat *= 1.4f;

        m_CurrentRunState = RunState.Round;

        m_RoundCanvas.SetActive(true);
        m_RoundCamera.enabled = true;

        m_RoundUIObjects.SetActive(true);
        m_ShopUIObjects.SetActive(false);

        m_CurrentRoundState = RoundState.Selecting;
        m_ScoreHandler.SetRoundScoreToBeat(Mathf.RoundToInt(m_StartingRoundScoreToBeat));
        UpdateText();
    }

    public void SetRunState(RunState InRunState)
    {
        m_CurrentRunState = InRunState;
    }

    public void StartRollingDice()
    {
        if (!CanStartRollingDice())
            return;

        DiceRollManager.Instance.RollDice();

        List<DiceController> activeDice = DiceCollection.Instance.GetActiveDice();
        foreach (DiceController controller in activeDice)
        {
            if(controller.GetDiceStatus() == DiceStatus.Rolling)
                m_CurrentRollingDice.Add(controller);
        }

        m_RollsLeft--;

        UpdateText();
        m_CurrentRoundState = RoundState.Rolling;
    }

    public void NextHand()
    {
        m_RoundDiceBar.FillDiceBar();

        List<DiceController> activeDice = DiceCollection.Instance.GetActiveDice();
        foreach(DiceController controller in activeDice)
        {
            controller.ResetDice();
        }

        m_RollsLeft = m_RollsPerHand;
        m_AttemptsLeft--;
        m_CurrentRoundState = RoundState.Selecting;
        UpdateText();
    }

    public void WinRound()
    {
        m_RoundDiceBar.FillDiceBar();

        List<DiceController> activeDice = DiceCollection.Instance.GetActiveDice();
        foreach (DiceController controller in activeDice)
        {
            controller.ResetDice();
        }

        OpenShop();
    }

    public void OpenShop()
    {
        List<DiceController> activeDice = DiceCollection.Instance.GetActiveDice();
        foreach (DiceController controller in activeDice)
        {
            controller.ResetDice();
        }

        ShowShop();
    }

    public void GiveCash(int InCashGained)
    {
        m_CurrentCashAmount += InCashGained;
        m_InRoundCashText.text = "$" + m_CurrentCashAmount.ToString();
    }

    public void RemoveCash(int InCashRemoved)
    {
        m_CurrentCashAmount -= InCashRemoved;
        m_InRoundCashText.text = "$" + m_CurrentCashAmount.ToString();
    }

    public void ScoreDice()
    {
        if (DiceCollection.Instance.GetSelectedDice().Count <= 0)
            return;

        if (m_CurrentRoundState == RoundState.Scoring)
            return;

        m_CurrentRoundState = RoundState.Scoring;
        m_ScoreHandler.DisplayFinalScore();
    }

    private bool CanStartRollingDice()
    {
        if (m_CurrentRoundState != RoundState.Selecting)
            return false;

        if (!DiceCollection.Instance.IsAnyDiceSelected())
            return false;

        if (m_RollsLeft <= 0)
            return false;

        return true;
    }

    private void ShowShop()
    {
        m_CurrentRunState = RunState.Shop;

        m_StatCover.StartTransition(true, OnCovered: () =>
        {
            m_RoundUIObjects.SetActive(false);
            m_ShopUIObjects.SetActive(true);
            m_ShopManager.InitShop();
        });
    }

    public int GetCurrentCashAmount()
    {
        return m_CurrentCashAmount;
    }

    public int GetCurrentRound()
    {
        return m_CurrentRound;
    }

    public int GetHandsLeft()
    {
        return m_AttemptsLeft;
    }

    private void UpdateText()
    {
        m_RoundText.text = m_CurrentRound.ToString() + "/" + m_RoundsToWin;
        m_HandText.text = m_AttemptsLeft.ToString();
        m_RollsText.text = m_RollsLeft.ToString();
    }
}
