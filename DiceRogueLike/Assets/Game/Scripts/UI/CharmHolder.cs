using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharmHolder : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private CharmEffectSO m_CharmEffect;
    [SerializeField] private Vector3 m_HoverScale;

    private Image m_Image;
    private Vector3 m_StartScale;

    void Start()
    {
       if (m_CharmEffect == null)
           return;

       m_Image.sprite = m_CharmEffect.Icon;
    }

    public CharmEffectSO GetCharmEffect()
    {
        return m_CharmEffect;
    }

    public void SetupCharm(CharmEffectSO InCharmEffect)
    {
        m_StartScale = transform.localScale;
        m_Image = GetComponent<Image>();
        m_CharmEffect = InCharmEffect;
        m_Image.sprite = m_CharmEffect.Icon;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        LeanTween.cancel(gameObject);
        gameObject.LeanScale(m_HoverScale, 0.2f).setEaseOutElastic();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        LeanTween.cancel(gameObject);
        gameObject.LeanScale(m_StartScale, 0.2f).setEaseOutCubic();
    }
}
