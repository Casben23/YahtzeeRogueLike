using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static System.Net.Mime.MediaTypeNames;

public static class ColorTextFormatter
{
    private const string MultColorHex = "#FF0000";   
    private const string PointsColorHex = "#00E3FF"; 
    private const string CashColorHex = "#55FF55";   
    private const string KeywordColorHex = "#FFD700";

    public static string MultText(string text) => $"<color={MultColorHex}>{text}</color>";
    public static string PointsText(string text) => $"<color={PointsColorHex}>{text}</color>";
    public static string CashText(string text) => $"<color={CashColorHex}>{text}</color>";
    public static string Keyword(string text) => $"<color={KeywordColorHex}><b>{text}</b></color>";

    public static Color MultColor => HexToColor(MultColorHex);
    public static Color PointsColor => HexToColor(PointsColorHex);
    public static Color CashColor => HexToColor(CashColorHex);
    public static Color DefaultColor => HexToColor(KeywordColorHex);

    public static Color HexToColor(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
            return color;
        else
            return Color.magenta; // Fallback so you can spot issues easily
    }
}

public class FeedbackTextHandler : MonoBehaviour
{
    public static FeedbackTextHandler Instance { get; private set; }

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

    [SerializeField] private GameObject m_FeebackNumber;
    [SerializeField] private Camera m_DiceBoardCamera;
    [SerializeField] private RawImage m_BoardImage;

    public void ShowFeedbackOnDice(Vector3 InDiceWorldPosition, string InText, Color InColor)
    {
        Vector3 viewportPos = m_DiceBoardCamera.WorldToViewportPoint(InDiceWorldPosition);

        RectTransform boardRect = m_BoardImage.rectTransform;

        Vector2 anchoredPos = new Vector2((viewportPos.x - 0.5f) * boardRect.rect.width, (viewportPos.y - 0.5f) * boardRect.rect.height);

        GameObject feedBackTextObject = Instantiate(m_FeebackNumber, m_BoardImage.transform);
        RectTransform feedbackRect = feedBackTextObject.GetComponent<RectTransform>();
        feedbackRect.anchoredPosition = anchoredPos + Vector2.up * 10;

        TextMeshProUGUI textComp = feedBackTextObject.GetComponent<TextMeshProUGUI>();
        textComp.text = InText;
        textComp.color = InColor;
    }

    public void ShowFeedbackText(Vector2 InPosition, string InText, Color InColor)
    {
        GameObject feedBackTextObject = Instantiate(m_FeebackNumber, transform);
        feedBackTextObject.transform.position = InPosition + Vector2.up * 0.5f;

        RectTransform feedbackRect = feedBackTextObject.GetComponent<RectTransform>();
        feedbackRect.localPosition = new Vector3(feedbackRect.localPosition.x, feedbackRect.localPosition.y, 0f);

        TextMeshProUGUI textComp = feedBackTextObject.GetComponent<TextMeshProUGUI>();
        textComp.text = InText;
        textComp.color = InColor;
    }

    void Start()
    {
    }

    void Update()
    {
        
    }
}
