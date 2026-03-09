using System.Collections;
using TMPro;
using UnityEngine;

public class FeedbackText : MonoBehaviour
{
    TextMeshProUGUI m_TextComp;

    private void Start()
    {
        m_TextComp = GetComponent<TextMeshProUGUI>();
        StartCoroutine(ShowTextSequence());
    }

    public IEnumerator ShowTextSequence()
    {
        Vector3 targetScale = transform.localScale;
        transform.localScale = Vector3.zero;

        LeanTween.scale(gameObject, targetScale, 0.15f)
            .setEaseOutCubic();

        yield return new WaitForSeconds(0.4f);

        LeanTween.scale(gameObject, Vector3.zero, 0.1f)
            .setEaseInCubic();

        float alphaValue = m_TextComp.alpha;

        LeanTween.value(gameObject, alphaValue, 0, 0.1f)
           .setOnUpdate((float val) =>
           {
               m_TextComp.alpha= val;
           })
           .setEaseOutCubic();

        yield return new WaitForSeconds(0.5f);

        Destroy(gameObject);
    }
}
