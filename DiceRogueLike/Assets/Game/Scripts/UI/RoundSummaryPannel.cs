using System.Collections;
using TMPro;
using UnityEngine;

public class RoundSummaryPannel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Transform m_OnRoundWonPosition;
    [SerializeField] private TextMeshProUGUI m_RoundCashGainedText;
    [SerializeField] private TextMeshProUGUI m_HandsLeftCashGainedText;
    [SerializeField] private TextMeshProUGUI m_InterestCashGained;
    [SerializeField] private GameObject m_ContinueButton;

    [Header("Animation Settings")]
    [SerializeField] private float m_MoveDuration = 0.6f;
    [SerializeField] private float m_CountDuration = 1.2f;
    [SerializeField] private float m_DelayBetweenCounts = 0.5f;

    private Vector3 m_HiddenPosition;
    private int m_TotalCashGained = 0;

    private void Awake()
    {
        m_ContinueButton.SetActive(false);
        m_HiddenPosition = transform.localPosition;
    }

    public void ShowEndOfRoundSummary(int InCurrentCashAmount, int InHandsLeft)
    {
        m_ContinueButton.SetActive(false);
        m_RoundCashGainedText.text = "$";
        m_HandsLeftCashGainedText.text = "$";
        m_InterestCashGained.text = "$";

        int roundCash = 3;
        int handsLeftCash = InHandsLeft;
        int interestCash = Mathf.FloorToInt(InCurrentCashAmount / 5f);

        m_TotalCashGained = roundCash + handsLeftCash + interestCash;

        StartCoroutine(ShowSummaryRoutine(InCurrentCashAmount, InHandsLeft));
    }

    private IEnumerator ShowSummaryRoutine(int InCurrentCashAmount, int InHandsLeft)
    {
        Vector3 startPos = transform.position;
        Vector3 targetPos = m_OnRoundWonPosition.position;
        float elapsed = 0f;

        while (elapsed < m_MoveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / m_MoveDuration);
            transform.position = Vector3.Lerp(startPos, targetPos, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        yield return new WaitForSeconds(0.3f);

        int roundCash = 3;
        yield return StartCoroutine(CountUpText(m_RoundCashGainedText, roundCash));

        yield return new WaitForSeconds(m_DelayBetweenCounts);

        int handsLeftCash = InHandsLeft;
        yield return StartCoroutine(CountUpText(m_HandsLeftCashGainedText, handsLeftCash));

        yield return new WaitForSeconds(m_DelayBetweenCounts);

        int interestCash = Mathf.FloorToInt(InCurrentCashAmount / 5f);
        yield return StartCoroutine(CountUpText(m_InterestCashGained, interestCash));

        yield return new WaitForSeconds(0.3f);

        m_ContinueButton.SetActive(true);
    }

    private IEnumerator CountUpText(TextMeshProUGUI textField, int targetAmount)
    {
        float elapsed = 0f;
        int current = 0;

        while (elapsed < m_CountDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / m_CountDuration);
            current = Mathf.RoundToInt(Mathf.Lerp(0, targetAmount, t));
            textField.text = "$" + current.ToString();
            yield return null;
        }

        textField.text = "$" + targetAmount;
    }

    public void OnContinuePressed()
    {
        transform.localPosition = m_HiddenPosition;
        m_ContinueButton.SetActive(false);
        GameState.Instance.GiveCash(m_TotalCashGained);
        GameState.Instance.OpenShop();
    }
}
