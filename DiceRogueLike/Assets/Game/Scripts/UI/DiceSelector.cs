using UnityEngine;
using UnityEngine.EventSystems;

public class DiceSelector : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Camera m_PlayAreaCamera;
    [SerializeField] private RenderTexture m_RenderTexture;
    [SerializeField] private LayerMask m_LayerMask;

    private RectTransform m_RectTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_RectTransform = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData)
    {
        if (!m_RectTransform)
            return;

        if (!m_RenderTexture)
            return;

        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(m_RectTransform, eventData.position, eventData.pressEventCamera, out localPoint))
            return;

        Rect rect = m_RectTransform.rect;
        float u = (localPoint.x - rect.xMin) / rect.width;
        float v = (localPoint.y - rect.yMin) / rect.height;

        float pixelX = u * m_RenderTexture.width;
        float pixelY = v * m_RenderTexture.height;

        Ray ray = m_PlayAreaCamera.ScreenPointToRay(new Vector3(pixelX, pixelY, 0));

        Debug.DrawRay(ray.origin, ray.direction * 10f, Color.red, 2f);

        if (Physics.Raycast(ray, out RaycastHit hit, m_LayerMask))
        {
            DiceController hitDice = hit.transform.gameObject?.GetComponent<DiceController>();
            if (hitDice == null)
                return;

            if (hitDice.GetDiceStatus() != DiceStatus.Settled)
                return;

            hitDice.FlipSelection();
        }
    }
}
