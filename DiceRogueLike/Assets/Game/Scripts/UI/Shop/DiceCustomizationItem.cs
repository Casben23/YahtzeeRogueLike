using UnityEngine;

public class DiceCustomizationItem : MonoBehaviour
{
    [SerializeField] private DiceCustomization m_DiceCustomization;

    public void SetupDiceCustomizationItem(DiceCustomization InCustomizationItem)
    {
        m_DiceCustomization = InCustomizationItem;
    }

    public DiceCustomization GetCustomizationItem()
    {
        return m_DiceCustomization;
    }
}
