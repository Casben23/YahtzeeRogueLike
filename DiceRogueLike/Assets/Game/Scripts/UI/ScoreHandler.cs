using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.Rendering.DebugUI;
using Random = UnityEngine.Random;

public class ScoreContext
{
    public DiceController SourceDice;   
    public List<DiceController> AllDice;
    public DiceCombinationType Combination;
    public PipEffectSO LastPipEffectTriggered;
    public CharmEffectSO LastCharmEffectTriggered;
    public DiceMaterialEffectSO LastMaterialEffectTriggered;
    public CharmHolder LastCharmTriggered;
    public int DiceBaseValue;
    public int Points;
    public int Multiplier;
    public int RoundIndex;
    public ScoreHandler ScoreHandler;
    public float DelayBetweenEffects;
}

public struct ScoreResult
{
    public DiceCombinationType combinationType;
    public List<DiceController> contributingDice;
    public int totalScore;
}

public class ScoreHandler : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_ScoreTypeText;
    [SerializeField] private TextMeshProUGUI m_PointText;
    [SerializeField] private TextMeshProUGUI m_MultText;
    [SerializeField] private TextMeshProUGUI m_FinalScoreText;
    [SerializeField] private TextMeshProUGUI m_RoundScoreToBeatText;
    [SerializeField] private TextMeshProUGUI m_CurrentRoundScoreText;

    private ScoreConfigSO m_ScoreConfig;

    private int m_CurrentPoints = 0;
    private int m_CurrentMultiplier = 0;
    private int m_CurrentRoundScore = 0;
    private int m_CurrentRoundScoreToBeat = 0;
    private DiceCombinationType m_CurrentCombinationType;
    private List<DiceController> m_CurrentContributingDice;
    public void SetupScoreConfig(ScoreConfigSO InScoreConfig)
    {
        m_ScoreConfig = InScoreConfig;
        ClearScoreTexts();
    }

    public void UpdateScoreVisualizer()
    {
        List<DiceController> selectedDiceInPlay = DiceCollection.Instance.GetSelectedDiceInPlay();
        if(selectedDiceInPlay == null || selectedDiceInPlay.Count <= 0 )
            ClearScoreTexts();

        var values = selectedDiceInPlay.Select(d => d.GetCurrentTopFace().BasePoints).ToList();
        values.Sort();

        m_CurrentCombinationType = DetectCombination(values);

        ScoringRule rule = m_ScoreConfig.GetRule(m_CurrentCombinationType);
        if (rule == null)
        {
            ClearScoreTexts();
            return;
        }

        m_ScoreTypeText.text = rule.type.GetDescription();
        m_PointText.text = rule.baseScore.ToString();
        m_MultText.text = rule.multiplier.ToString();
    }

    public void SetRoundScoreToBeat(int InScoreTobeat)
    {
        m_CurrentRoundScoreToBeat = InScoreTobeat;
        m_RoundScoreToBeatText.text = InScoreTobeat.ToString();
        
        m_CurrentRoundScore = 0;
        m_CurrentRoundScoreText.text = "0";
    }

    private void ClearScoreTexts()
    {
        m_ScoreTypeText.text = string.Empty;
        m_PointText.text = "0";
        m_MultText.text = "0";
    }

    public void DisplayFinalScore()
    {
        List<DiceController> selectedDiceInPlay = DiceCollection.Instance.GetSelectedDiceInPlay();
        if (selectedDiceInPlay == null || selectedDiceInPlay.Count <= 0)
            return;

        var values = selectedDiceInPlay.Select(d => d.GetCurrentTopFace().BasePoints).ToList();

        m_CurrentCombinationType = DetectCombination(values);

        ScoringRule rule = m_ScoreConfig.GetRule(m_CurrentCombinationType);
        if (rule == null)
            return;

        m_CurrentPoints = rule.baseScore;
        m_CurrentMultiplier = rule.multiplier;

        var contributingValues = GetContributingValues(values, m_CurrentCombinationType);
        m_CurrentContributingDice = selectedDiceInPlay
            .Where(d => contributingValues.Contains(d.GetCurrentTopFace().BasePoints))
            .ToList();

        StartCoroutine(AnimateScoreSequence(m_CurrentContributingDice));
    }

    public DiceCombinationType DetectCombination(List<int> values)
    {
        if (values == null || values.Count == 0)
            return DiceCombinationType.None;

        values.Sort();

        var groups = values.GroupBy(v => v)
                           .Select(g => new { Value = g.Key, Count = g.Count() })
                           .OrderByDescending(g => g.Count)
                           .ToList();

        var counts = groups.Select(g => g.Count).ToList();

        bool isLargeStraight = IsLargeStraight(values);   
        bool isSmallStraight = IsSmallStraight(values); 

        if (counts[0] == 5)              
            return DiceCombinationType.Yahtzee;
        if (counts[0] == 4)               
            return DiceCombinationType.FourOfAKind;
        if (counts[0] == 3 && counts.Count == 2 && counts[1] == 2) 
            return DiceCombinationType.FullHouse;
        if (isLargeStraight)
            return DiceCombinationType.LargeStraight;
        if (isSmallStraight)
            return DiceCombinationType.SmallStraight;
        if (counts[0] == 3)               
            return DiceCombinationType.ThreeOfAKind;
        if (counts[0] == 2 && counts.Count >= 2 && counts[1] == 2) 
            return DiceCombinationType.TwoPair;
        if (counts[0] == 2)                
            return DiceCombinationType.Pair;

        return DiceCombinationType.HighestNumberDice;
    }

    private bool IsLargeStraight(List<int> sortedValues)
    {
        var distinct = sortedValues.Distinct().ToList();
        if (distinct.Count != 5) return false;

        return distinct.Max() - distinct.Min() == 4;
    }

    private bool IsSmallStraight(List<int> values)
    {
        var unique = values.Distinct().OrderBy(x => x).ToList();

        var runs = new List<int[]>
        {
            new int[]{1,2,3,4},
            new int[]{2,3,4,5},
            new int[]{3,4,5,6}
        };

        foreach (var run in runs)
        {
            if (run.All(r => unique.Contains(r)))
                return true;
        }
        return false;
    }

    private List<int> GetContributingValues(List<int> values, DiceCombinationType combo)
    {
        var counts = values.GroupBy(v => v)
                           .ToDictionary(g => g.Key, g => g.Count());

        switch (combo)
        {
            case DiceCombinationType.Pair:
                return counts.Where(c => c.Value >= 2).Select(c => c.Key).ToList();

            case DiceCombinationType.TwoPair:
                return counts.Where(c => c.Value >= 2).Select(c => c.Key).ToList();

            case DiceCombinationType.ThreeOfAKind:
                return counts.Where(c => c.Value >= 3).Select(c => c.Key).ToList();

            case DiceCombinationType.FourOfAKind:
                return counts.Where(c => c.Value >= 4).Select(c => c.Key).ToList();

            case DiceCombinationType.FullHouse:
                return counts.Where(c => c.Value >= 2).Select(c => c.Key).ToList();

            case DiceCombinationType.Yahtzee:
                return counts.Where(c => c.Value == 5).Select(c => c.Key).ToList();

            case DiceCombinationType.SmallStraight:
            case DiceCombinationType.LargeStraight:
                return values.Distinct().ToList();

            case DiceCombinationType.HighestNumberDice:
                int highest = values.Max();
                return new List<int> { highest };

            default:
                return new List<int>();
        }
    }

    private IEnumerator AnimateScoreSequence(List<DiceController> dice)
    {
        ScoreContext scoreContext = new ScoreContext();
        scoreContext.ScoreHandler = this;
        scoreContext.Combination = m_CurrentCombinationType;
        scoreContext.AllDice = dice;
        scoreContext.Multiplier = m_CurrentMultiplier;
        scoreContext.Points = m_CurrentPoints;
        scoreContext.DelayBetweenEffects = 0.3f;

        foreach (DiceController die in dice)
        {
            yield return StartCoroutine(die.StartScoreSequence(scoreContext));
        }

        List<CharmHolder> activeCharmHolders = CharmCollection.Instance.GetActiveCharms();
        foreach (CharmHolder charmHolder in activeCharmHolders)
        {
            yield return StartCoroutine(charmHolder.GetCharmEffect().TryTriggerEffect(scoreContext));
        }

        // All dice added — now count up final score
        int finalScore = Mathf.RoundToInt(m_CurrentPoints * m_CurrentMultiplier);
       
        yield return new WaitForSeconds(scoreContext.DelayBetweenEffects);

        AnimateFinalScore(0, finalScore, 2f);

        yield return new WaitForSeconds(5f);

        m_CurrentRoundScore += finalScore;

        if (m_CurrentRoundScore >= m_CurrentRoundScoreToBeat)
        {
            GameState.Instance.WinRound();
            ClearScoreTexts();
        }
        else
        {
            ClearScoreTexts();
            GameState.Instance.NextHand();
        }
    }

    private void AnimatePointsIncrease(int from, int to)
    {
        LeanTween.value(gameObject, from, to, 0.3f)
            .setOnUpdate((float val) =>
            {
                m_PointText.text = Mathf.RoundToInt(val).ToString();
            })
            .setEaseOutCubic();
    }

    private void AnimateFinalScore(int from, int to, float duration)
    {
        Vector3 targetScale = m_FinalScoreText.transform.localScale;
        m_FinalScoreText.transform.localScale = Vector3.zero;
        m_FinalScoreText.transform.LeanScale(targetScale, 0.4f).setEaseOutElastic();
        LeanTween.value(gameObject, from, to, duration)
            .setOnUpdate((float val) =>
            {
                m_FinalScoreText.text = Mathf.RoundToInt(val).ToString();
            })
            .setEaseOutCubic().setOnComplete(() =>
            {
                LeanTween.value(gameObject, to, 0, duration)
                .setOnUpdate((float val) =>
                {
                    m_FinalScoreText.text = Mathf.RoundToInt(val).ToString();
                }).setOnComplete(() =>
                {
                    m_FinalScoreText.text = "";
                });

                LeanTween.value(gameObject, m_CurrentRoundScore, m_CurrentRoundScore + to, duration)
                .setOnUpdate((float val) =>
                {
                    m_CurrentRoundScoreText.text = Mathf.RoundToInt(val).ToString();
                });
            });
    }

    public void UpdatePointsText(ScoreContext InScoreContext)
    {
        m_CurrentPoints = InScoreContext.Points;

        Vector3 originalScale = m_PointText.transform.localScale;
        LeanTween.scale(m_PointText.transform.gameObject, originalScale * 1.2f, 0.1f)
            .setEaseInQuad()
            .setOnComplete(() =>
            {
                Vector3 randDir = Random.insideUnitCircle * 4f;

                LeanTween.moveLocal(m_PointText.gameObject, m_PointText.transform.localPosition + randDir, 0.1f)
                    .setEaseShake();

                m_PointText.text = m_CurrentPoints.ToString();
                LeanTween.scale(m_PointText.transform.gameObject, originalScale, 0.15f)
                    .setEaseOutQuad();
            });
    }

    public void UpdateMultText(ScoreContext InScoreContext)
    {
        m_CurrentMultiplier = InScoreContext.Multiplier;

        Vector3 originalScale = m_MultText.transform.localScale;
        LeanTween.scale(m_MultText.transform.gameObject, originalScale * 1.2f, 0.1f)
            .setEaseInQuad()
            .setOnComplete(() =>
            {
                Vector3 randDir = Random.insideUnitCircle * 4f;

                LeanTween.moveLocal(m_MultText.gameObject, m_MultText.transform.localPosition + randDir, 0.1f)
                    .setEaseShake();

                m_MultText.text = m_CurrentMultiplier.ToString();
                LeanTween.scale(m_MultText.transform.gameObject, originalScale, 0.15f)
                    .setEaseOutQuad();
            });
    }

    public void AnimateBounce(Transform target)
    {
        Vector3 originalScale = target.localScale;
        LeanTween.scale(target.gameObject, originalScale * 1.2f, 0.1f)
            .setEaseInQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(target.gameObject, originalScale, 0.15f)
                    .setEaseOutQuad();
            });
    }

}
