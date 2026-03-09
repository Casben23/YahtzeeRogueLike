using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopDiceBar : MonoBehaviour
{
    [SerializeField] private GameObject m_DiceHolderObject;
    [SerializeField] private Transform m_DiceInspectPoint;
    [SerializeField] private float m_DiceInspectScale = 20f;

    private List<ItemHolder> m_DiceHolders = new List<ItemHolder>();
    private GameObject m_InspectedDice;
    private ItemHolder m_InspectedHolder;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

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

        StartCoroutine(MoveDice(diceControllers));
    }

    private IEnumerator MoveDice(List<DiceController> InDiceList)
    {
        for (int i = 0; i < m_DiceHolders.Count; i++)
        {
            m_DiceHolders[i].SetItem(InDiceList[i].gameObject, false);
            yield return new WaitForSeconds(0.05f);
        }
    }

    private void OnDiceClicked(ItemHolder holder, GameObject dice)
    {
        if(holder == m_InspectedHolder)
        {
            LeanTween.cancel(m_InspectedDice);
            m_InspectedHolder.SetItem(m_InspectedDice, false);
            m_InspectedHolder.ShouldRotate(true);
            m_DiceInspectPoint.gameObject.GetComponent<DiceEditor>().SetInspectDice(null);
            m_InspectedDice = null;
            m_InspectedHolder = null;
            return;
        }

        if (m_InspectedDice != null)
        {
            LeanTween.cancel(m_InspectedDice);
            m_InspectedHolder.SetItem(m_InspectedDice, false);
            m_InspectedHolder.ShouldRotate(true);
        }

        m_InspectedDice = dice;
        m_InspectedHolder = holder;
        m_InspectedHolder.ShouldRotate(false);
        m_DiceInspectPoint.gameObject.GetComponent<DiceEditor>().SetInspectDice(m_InspectedDice);
        dice.transform.SetParent(m_DiceInspectPoint);
        LeanTween.moveLocal(dice, Vector3.zero, 0.3f).setEaseOutCubic();
        LeanTween.scale(dice, new Vector3(m_DiceInspectScale, m_DiceInspectScale, m_DiceInspectScale), 0.3f).setEaseOutCubic();
    }
}
