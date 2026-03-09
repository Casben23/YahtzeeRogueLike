using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DiceCustomizationBar : MonoBehaviour
{
    [SerializeField] private Camera m_ShopCamera;
    [SerializeField] private GameObject m_ItemHolderObject;
    [SerializeField] private float m_FollowSpeed = 20f;
    [SerializeField] private DiceEditor m_DiceEditor;

    private bool m_IsDragging = false;

    private ItemHolder m_GrabbedItemHolder;
    private GameObject m_GrabbedItem;
    private IDiceCustomizable m_CurrentCustomization;

    [SerializeField] private GameObject m_DebugTestItem;

    public void GiveItem(GameObject InNewItem)
    {
        GameObject newItemHolderObject = Instantiate(m_ItemHolderObject, transform);
        ItemHolder newItemHolder = newItemHolderObject.GetComponent<ItemHolder>();

        newItemHolder.SetItem(InNewItem, false);
        newItemHolder.OnItemHold += OnItemGrabbed;
        newItemHolder.OnItemLetGo += OnItemLetGo;
    }

    private void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            GiveItem(Instantiate(m_DebugTestItem));
        }

        if (m_IsDragging && m_GrabbedItem != null)
        {
            m_CurrentCustomization.UpdateDrag(m_DiceEditor);
            FollowMouse();
        }
    }

    private void OnItemGrabbed(ItemHolder InHolder, GameObject InItem)
    {
        if (InItem == null) return;

        m_GrabbedItem = InItem;
        m_GrabbedItemHolder = InHolder;
        m_IsDragging = true;

        DiceCustomizationItem customizationItem = InItem.GetComponent<DiceCustomizationItem>();
        m_CurrentCustomization = customizationItem.GetCustomizationItem() as IDiceCustomizable;

        m_CurrentCustomization?.BeginDrag(m_DiceEditor);
        m_GrabbedItem.transform.SetParent(transform.root, true);
    }

    private void OnItemLetGo(ItemHolder InHolder, GameObject InItem)
    {
        if (InItem == null || m_GrabbedItemHolder == null) return;

        m_IsDragging = false;

        if (m_CurrentCustomization.Apply(m_DiceEditor))
        {
            m_CurrentCustomization.EndDrag();

            m_GrabbedItemHolder.ClearAndDestroyItem();
            Destroy(m_GrabbedItemHolder.gameObject);

            m_DiceEditor.RemoveHighlight();

            return;
        }

        m_GrabbedItemHolder.SetItem(m_GrabbedItem, false);

        m_GrabbedItemHolder = null;
        m_GrabbedItem = null;
    }

    private void FollowMouse()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();

        Vector3 worldPos;
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            transform as RectTransform,
            mousePos,
            m_ShopCamera,
            out worldPos
        );

        Vector3 currentPos = m_GrabbedItem.transform.position;
        m_GrabbedItem.transform.position = Vector3.Lerp(currentPos, worldPos, Time.deltaTime * m_FollowSpeed);
    }
}
