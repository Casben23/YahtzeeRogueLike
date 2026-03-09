using UnityEngine;

public interface IPurchasable
{
    (bool, int) TryPurchase();
}

public interface IShopVisualizable
{
    GameObject GetVisualizerPrefab();
    void ApplyVisualizerData(GameObject visualizerObject);
}

public interface IDiceCustomizable
{
    void BeginDrag(DiceEditor InDiceEditor);
    void UpdateDrag(DiceEditor InDiceEditor);
    bool Apply(DiceEditor InDiceEditor);
    void EndDrag();
}

public abstract class DiceCustomization : ScriptableObject, IDiceCustomizable, IPurchasable
{
    public int Cost;
    public Rarity Rarity;

    protected DiceController m_HoveredDice;
    protected DiceFaceDataContainer m_HoveredFace;

    public virtual void BeginDrag(DiceEditor InDiceEditor) { }

    public virtual void UpdateDrag(DiceEditor InDiceEditor) { }

    public virtual bool Apply(DiceEditor InDiceEditor) { return false; }

    public void EndDrag()
    {
        m_HoveredDice = null;
        m_HoveredFace = null;
    }

    public (bool, int) TryPurchase()
    {
        if (GameState.Instance.GetCurrentCashAmount() >= Cost)
        {
            return (true, Cost);
        }

        return (false, Cost);
    }
}
