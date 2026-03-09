using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class RoundDiceBar : MonoBehaviour
{
    [SerializeField] private GameObject m_DiceHolderObject;
    private List<ItemHolder> m_DiceHolders = new List<ItemHolder>();

    void Start()
    {
        foreach (ItemHolder itemHolder in m_DiceHolders)
        {
            itemHolder.OnItemClicked += OnDiceClicked;
        }
    }

    private void Update()
    {
        foreach(ItemHolder diceHolder in m_DiceHolders)
        {
            GameObject itemInHolder = diceHolder?.GetItem();
            if (itemInHolder == null)
                continue;

            DiceController diceController = itemInHolder?.GetComponent<DiceController>();
            if (diceController == null)
                continue;

            if (diceController.GetDiceStatus() == DiceStatus.InHand)
                diceHolder.ShouldRotate(true);
            else
                diceHolder.ShouldRotate(false);
        }
    }

    public void FillDiceBar()
    {
        List<DiceController> diceControllers = DiceCollection.Instance.GetActiveDice();
        int missingHolders = diceControllers.Count - m_DiceHolders.Count;
        for (int i = 0; i < missingHolders; i++) 
        {
            GameObject newItemHolderObject = Instantiate(m_DiceHolderObject, transform);
            ItemHolder newItemHolder = newItemHolderObject.GetComponent<ItemHolder>();
            newItemHolder.OnItemClicked += OnDiceClicked;
            m_DiceHolders.Add(newItemHolder);
        }

        for (int i = 0;i < m_DiceHolders.Count; i++)
        {
            m_DiceHolders[i].SetItem(diceControllers[i].gameObject, true);
        }
    }

    private void OnDiceClicked(ItemHolder InHolder, GameObject InDice)
    {
        DiceController controller = InDice.GetComponent<DiceController>();
        controller.SetIsSelected(!controller.IsSelected());
        InDice.LeanMoveLocalY(controller.IsSelected() ? 0.5f : 0f, 0.2f).setEaseOutCubic();
    }
}
