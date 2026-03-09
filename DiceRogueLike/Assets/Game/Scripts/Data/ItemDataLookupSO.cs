using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ItemLookupListByRarity
{
    public Rarity Rarity;
    public List<ScriptableObject> ItemAssets;
}

[CreateAssetMenu(fileName = "ItemDataLookupSO", menuName = "Scriptable Objects/ItemDataLookupSO")]
public class ItemDataLookupSO : ScriptableObject
{

    [Header("Dice Customizables")]
    public List<ItemLookupListByRarity> DiceCustomizationItems;

    [Header("Charms")]
    public List<ItemLookupListByRarity> CharmEffectItems;

    [Header("Misc")]
    public List<PipNumberMaterial> PipNumberMaterials;
}

[Serializable]
public class PipNumberMaterial
{
    public int Value;
    public Material Material;
}
