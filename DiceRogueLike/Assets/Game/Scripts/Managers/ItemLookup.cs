using Unity.VisualScripting;
using UnityEngine;

public enum Rarity : int
{
    Common = 0,
    Rare = 1,
    Epic = 2,
    Legendary = 3
}

public class ItemLookup : MonoBehaviour
{
    public static ItemLookup Instance { get; private set; }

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

    [SerializeField] private ItemDataLookupSO m_ItemDataContainer;

    public DiceCustomization GetRandomCustomizableItem(Rarity InRarity)
    {
        Rarity rolledRarity = RollRarity();

        ItemLookupListByRarity itemListByrarity = m_ItemDataContainer.DiceCustomizationItems.Find(item => item.Rarity == rolledRarity);
        while (itemListByrarity == null) 
        {
            if(rolledRarity <= 0)
            {
                Debug.LogWarning("No Customizable item List Found!");
                return null;
            }

            rolledRarity--;
            itemListByrarity = m_ItemDataContainer.DiceCustomizationItems.Find(item => item.Rarity == rolledRarity);
        }

        int randomItemIndex = Random.Range(0, itemListByrarity.ItemAssets.Count);
        DiceCustomization item = itemListByrarity.ItemAssets[randomItemIndex] as DiceCustomization;
        if (item == null)
            return null;

        return Instantiate(item);
    }

    public CharmEffectSO GetRandomCharm(Rarity InRarity)
    {
        Rarity rolledRarity = RollRarity();

        ItemLookupListByRarity itemListByrarity = m_ItemDataContainer.CharmEffectItems.Find(item => item.Rarity == rolledRarity);
        while (itemListByrarity == null) 
        {
            if(rolledRarity <= 0)
            {
                Debug.LogWarning("No Customizable item List Found!");
                return null;
            }

            rolledRarity--;
            itemListByrarity = m_ItemDataContainer.CharmEffectItems.Find(item => item.Rarity == rolledRarity);
        }

        int randomItemIndex = Random.Range(0, itemListByrarity.ItemAssets.Count);
        CharmEffectSO charm = itemListByrarity.ItemAssets[randomItemIndex] as CharmEffectSO;
        if (charm == null)
            return null;

        return Instantiate(charm);
    }

    public Material GetPipMaterialByValue(int InValue)
    {
        foreach (var pipMaterial in m_ItemDataContainer.PipNumberMaterials)
        {
            if (InValue == pipMaterial.Value)
                return pipMaterial.Material;
        }

        return null;
    }

    private Rarity RollRarity()
    {
        float commonWeight = 70f;
        float rareWeight = 25f;
        float epicWeight = 5f;
        float legendaryWeight = 0.5f;

        float roll = Random.Range(0f, commonWeight + rareWeight + epicWeight + legendaryWeight);

        if (roll < legendaryWeight)
            return Rarity.Legendary;
        if (roll < legendaryWeight + epicWeight)
            return Rarity.Epic;
        if (roll < legendaryWeight + epicWeight + rareWeight)
            return Rarity.Rare;
        return Rarity.Common;
    }
}
