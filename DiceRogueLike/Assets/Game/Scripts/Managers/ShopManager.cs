using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private DiceCustomizationHandler m_DiceCustomizationHandler;
    [SerializeField] private ShopItemToBuyBar m_ItemShop;

    public void InitShop()
    {
        if(m_DiceCustomizationHandler == null)
        {
            Debug.LogError("No DiceCustomizationHandler Found When Initializing Shop!");
            return;
        }

        m_DiceCustomizationHandler.OnShopOpen();
        m_ItemShop.OnShopOpen();
    }

    public void StartNewRound()
    {
        GameState.Instance.StartNewRound();
    }
}
