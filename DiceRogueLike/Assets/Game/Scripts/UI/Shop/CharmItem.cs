using UnityEngine;

public class CharmItem : MonoBehaviour
{
    [SerializeField] private CharmEffectSO m_CharmEffect;

    public void SetupCharmEffect(CharmEffectSO InCharmEffect)
    {
        m_CharmEffect = InCharmEffect;
    }

    public CharmEffectSO GetCharmEffect()
    {
        return m_CharmEffect;
    }
}
