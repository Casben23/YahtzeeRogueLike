using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using Unity.VisualScripting;
using ColorUtility = UnityEngine.ColorUtility;

public class StatTransitionCover : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text m_RoundText;
    [SerializeField] private TMP_Text m_RewardText;
    [SerializeField] private TMP_Text m_HandBonusText;
    [SerializeField] private TMP_Text m_InterestText;
    [SerializeField] private Button m_ContinueButton;

    [Header("Timings")]
    [SerializeField] private float m_DissolveDuration = 0.8f;
    [SerializeField] private float m_TextPopDuration = 0.3f;
    [SerializeField] private float m_StatDelay = 0.5f;
    [SerializeField] private LeanTweenType m_DissolveEase = LeanTweenType.easeInOutQuad;
    [SerializeField] private LeanTweenType m_PopEase = LeanTweenType.easeOutBack;

    [Header("Formatting")]
    [SerializeField] private Color MoneyColor = new Color(0.3f, 1f, 0.3f);
    [SerializeField] private Color LabelColor = Color.white;


    private Image m_Image;
    private Material m_CoverMaterial;
    private Action m_OnTransitionComplete;
    private bool m_IsShowingStats = false;

    private void Awake()
    {
        m_Image = gameObject.GetComponent<Image>();
        m_CoverMaterial = new Material(m_Image.material);
        m_Image.material = m_CoverMaterial;

        m_Image.enabled = false;

        m_RoundText.gameObject.SetActive(false);
        m_RewardText.gameObject.SetActive(false);
        m_HandBonusText.gameObject.SetActive(false);
        m_InterestText.gameObject.SetActive(false);
        m_ContinueButton.gameObject.SetActive(false);
    }
    public void StartTransition(bool InShowStats, Action OnCovered)
    {
        m_Image.enabled = true;
        m_IsShowingStats = InShowStats;
        m_OnTransitionComplete = OnCovered;
        StopAllCoroutines();
        StartCoroutine(DissolveSequence());
    }

    private IEnumerator DissolveSequence()
    {
        yield return LerpDissolve(0.1f, 0.7f);

        if (m_IsShowingStats)
        {
            yield return ShowStatsSequence();
        }
        else
        {
            m_OnTransitionComplete?.Invoke();
            yield return LerpDissolve(0.7f, 0.1f);
            m_Image.enabled = false;
        }
    }

    private IEnumerator LerpDissolve(float from, float to)
    {
        float currentValue = from;
        LeanTween.value(gameObject, from, to, m_DissolveDuration)
            .setEase(m_DissolveEase)
            .setOnUpdate((float val) =>
            {
                currentValue = val;
                m_CoverMaterial.SetFloat("_DissolveAmount", val);
            });

        yield return new WaitForSeconds(m_DissolveDuration);
        m_CoverMaterial.SetFloat("_DissolveAmount", to);
    }

    private IEnumerator ShowStatsSequence()
    {
        HideAllStats();

        int round = GameState.Instance.GetCurrentRound();
        int winReward = 3;
        int handsLeft = GameState.Instance.GetHandsLeft();
        int handBonus = handsLeft;
        int currentCash = GameState.Instance.GetCurrentCashAmount();
        int interest = Mathf.FloorToInt(currentCash / 5f);

        // Round number
        yield return PopInText(m_RoundText, $"ROUND {round} WON");
        yield return new WaitForSeconds(m_StatDelay);

        // Win Reward
        yield return PopInCountingText(m_RewardText, "Round Bonus ", 0, winReward);
        yield return new WaitForSeconds(m_StatDelay);

        // Hand Bonus
        yield return PopInCountingText(m_HandBonusText, "Hands Left ", 0, handBonus);
        yield return new WaitForSeconds(m_StatDelay);

        // Interest
        yield return PopInCountingText(m_InterestText, "Interest ", 0, interest);
        yield return new WaitForSeconds(m_StatDelay);

        // Continue button
        m_ContinueButton.gameObject.SetActive(true);
        m_ContinueButton.transform.localScale = Vector3.zero;
        LeanTween.scale(m_ContinueButton.gameObject, Vector3.one, m_TextPopDuration).setEase(m_PopEase);
        m_ContinueButton.onClick.RemoveAllListeners();
        m_ContinueButton.onClick.AddListener(() => StartCoroutine(ContinueAfterStats()));
    }

    private IEnumerator PopInText(TMP_Text textObj, string displayText)
    {
        textObj.text = displayText;
        textObj.gameObject.SetActive(true);
        textObj.transform.localScale = Vector3.zero;
        LeanTween.scale(textObj.gameObject, Vector3.one, m_TextPopDuration).setEase(m_PopEase);
        yield return new WaitForSeconds(m_TextPopDuration);
    }

    private string BuildColoredStatText(string label, int value)
    {
        string labelPart = $"<color=#{ColorUtility.ToHtmlStringRGB(LabelColor)}>{label}</color>";
        string moneyPart = $"<color=#{ColorUtility.ToHtmlStringRGB(MoneyColor)}>${value}</color>";
        return labelPart + moneyPart;
    }


    private IEnumerator PopInCountingText(TMP_Text textObj, string label, int from, int to)
    {
        textObj.gameObject.SetActive(true);
        textObj.transform.localScale = Vector3.zero;
        LeanTween.scale(textObj.gameObject, Vector3.one, m_TextPopDuration).setEase(m_PopEase);
        yield return new WaitForSeconds(m_TextPopDuration * 0.8f);

        float duration = 1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            int value = Mathf.RoundToInt(Mathf.Lerp(from, to, t));
            textObj.text = BuildColoredStatText(label, value);
            yield return null;
        }

        textObj.text = BuildColoredStatText(label, to);
    }

    private IEnumerator ContinueAfterStats()
    {
        m_OnTransitionComplete?.Invoke();
        HideAllStats();
        yield return LerpDissolve(0.7f, 0.1f);
        m_Image.enabled = false;
    }

    private void HideAllStats()
    {
        m_RoundText.gameObject.SetActive(false);
        m_RewardText.gameObject.SetActive(false);
        m_HandBonusText.gameObject.SetActive(false);
        m_InterestText.gameObject.SetActive(false);
        m_ContinueButton.gameObject.SetActive(false);
    }
}