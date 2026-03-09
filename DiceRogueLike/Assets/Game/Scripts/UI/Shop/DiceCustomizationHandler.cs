using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class DiceCustomizationHandler : MonoBehaviour
{
    [SerializeField] private ShopDiceBar m_ShopDiceBar;

    public void OnShopOpen()
    {
        m_ShopDiceBar.FillDiceBar();
    }
}
