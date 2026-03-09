using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShopItemToBuyBar : MonoBehaviour
{
    [Header("Item Slots")]
    [SerializeField] private List<ItemHolder> m_CustomizableItemHolders = new List<ItemHolder>();
    [SerializeField] private List<ItemHolder> m_CharmItemHolder = new List<ItemHolder>();
    [SerializeField] private DiceCustomizationBar m_DiceCustomizationBar;
    [SerializeField] private TextMeshProUGUI m_RerollCostText;

    private int m_CurrentRerollCost;

    private void OnEnable()
    {
        foreach (ItemHolder customizableItemHolder in m_CustomizableItemHolders)
            customizableItemHolder.OnItemClicked += OnItemClicked;

        foreach (ItemHolder charmItemHolder in m_CharmItemHolder)
            charmItemHolder.OnItemClicked += OnItemClicked;
    }

    private void OnDisable()
    {
        foreach (ItemHolder customizableItemHolder in m_CustomizableItemHolders)
            customizableItemHolder.OnItemClicked -= OnItemClicked;

        foreach (ItemHolder charmItemHolder in m_CharmItemHolder)
            charmItemHolder.OnItemClicked -= OnItemClicked;
    }

    public void OnShopOpen()
    {
        ClearShop();

        foreach(ItemHolder customizableItemHolder in m_CustomizableItemHolders)
        {
            var item = ItemLookup.Instance.GetRandomCustomizableItem(Rarity.Common);
            SetupShopItem(customizableItemHolder, item);
        }

        foreach (ItemHolder charmItemHolder in m_CharmItemHolder)
        {
            var item = ItemLookup.Instance.GetRandomCharm(Rarity.Common);
            SetupShopItem(charmItemHolder, item);
        }

        m_CurrentRerollCost = 0;
        IncreaseRerollCost();
    }

    private void IncreaseRerollCost()
    {
        m_CurrentRerollCost += 3;
        m_RerollCostText.text = "$" + m_CurrentRerollCost.ToString(); 
    }

    void ClearShop()
    {
        foreach (ItemHolder customizableItemHolder in m_CustomizableItemHolders)
        {
            customizableItemHolder.ClearAndDestroyItem();
        }

        foreach (ItemHolder charmItemHolder in m_CharmItemHolder)
        {
            charmItemHolder.ClearAndDestroyItem();
        }
    }

    private void SetupShopItem(ItemHolder holder, ScriptableObject item)
    {
        if (item is not IShopVisualizable visualizable)
        {
            Debug.LogWarning($"Item {item.name} is not visualizable!");
            return;
        }

        GameObject prefab = visualizable.GetVisualizerPrefab();
        GameObject visualizer = Instantiate(prefab);
        visualizable.ApplyVisualizerData(visualizer);

        var customizationItem = visualizer.GetComponent<DiceCustomizationItem>();
        if (customizationItem != null)
            customizationItem.SetupDiceCustomizationItem(item as DiceCustomization);

        var charmItem = visualizer.GetComponent<CharmItem>();
        if (charmItem != null)
            charmItem.SetupCharmEffect(item as CharmEffectSO);

        holder.SetItem(visualizer, true);
    }

    private void OnItemClicked(ItemHolder holder, GameObject item)
    {
        if (item.TryGetComponent<DiceCustomizationItem>(out var customizationItem))
        {
            DiceCustomization customization = customizationItem.GetCustomizationItem();
            IPurchasable purchasable = customization as IPurchasable;
            if (purchasable == null)
                return;

            var purchaseResult = purchasable.TryPurchase();
            if(purchaseResult.Item1 == true)
            {
                if(customization != null)
                {
                    m_DiceCustomizationBar.GiveItem(item);
                    GameState.Instance.RemoveCash(purchaseResult.Item2);
                    holder.ClearItem();
                    return;
                }
            }
        }

        if(item.TryGetComponent<CharmItem>(out var charmItem))
        {
            CharmEffectSO charmEffect = charmItem.GetCharmEffect();
            IPurchasable purchasable = charmEffect as IPurchasable;
            if (purchasable == null)
                return;

            var purchaseResult = purchasable.TryPurchase();
            if (purchaseResult.Item1 == true)
            {
                charmEffect.Apply();
                GameState.Instance.RemoveCash(purchaseResult.Item2);
                holder.ClearAndDestroyItem();
                return;
            }
        }
    }

    public void ReRollShop()
    {
        if (GameState.Instance.GetCurrentCashAmount() < m_CurrentRerollCost)
            return;

        GameState.Instance.RemoveCash(m_CurrentRerollCost);

        ClearShop();

        foreach (ItemHolder customizableItemHolder in m_CustomizableItemHolders)
        {
            var item = ItemLookup.Instance.GetRandomCustomizableItem(Rarity.Common);
            SetupShopItem(customizableItemHolder, item);
        }

        foreach (ItemHolder charmItemHolder in m_CharmItemHolder)
        {
            var item = ItemLookup.Instance.GetRandomCharm(Rarity.Common);
            SetupShopItem(charmItemHolder, item);
        }

        IncreaseRerollCost();
    }
}
