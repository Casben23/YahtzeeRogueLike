using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class ItemHolder : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Holder Settings")]
    [SerializeField] private Transform m_HolderTransform;
    private GameObject m_CurrentItem;

    [Header("Hover Rotation")]
    [SerializeField] private RotationMode m_RotationMode = RotationMode.FullSpin;
    [SerializeField] private float m_IdleRotationSpeed = 20f;
    [SerializeField] private float m_HoverRotateSpeed = 6f;
    [SerializeField] private float m_MaxHoverTilt = 15f;

    [Header("Idle Wobble Settings")]
    [SerializeField] private float m_WobbleAmplitude = 5f;
    [SerializeField] private float m_WobbleFrequency = 1f;
    [SerializeField] private Vector3 m_BaseRotationAxis = Vector3.up;

    private bool m_IsHovered = false;
    private bool m_ShouldRotate = true;
    private Vector3 m_IdleRotationAxis;
    private Vector3 m_TargetRotation;
    private float m_Time;

    public enum RotationMode
    {
        FullSpin,       // Spins 360° on Y, optional wobble on X/Z
        YawAndWobble,   // Spins around Y + small sway on X
        GentleSway,     // Oscillates slowly, never turns away
        None            // Static
    }

    public Action<ItemHolder, GameObject> OnItemClicked;
    public Action<ItemHolder, GameObject> OnItemHovered;
    public Action<ItemHolder, GameObject> OnItemExit;
    public Action<ItemHolder, GameObject> OnItemHold;
    public Action<ItemHolder, GameObject> OnItemLetGo;

    void Start()
    {
        m_IdleRotationAxis = Random.onUnitSphere;
    }

    void Update()
    {
        if (m_CurrentItem == null)
            return;

        if (!m_ShouldRotate)
            return;

        m_Time += Time.deltaTime;

        if (m_IsHovered)
            RotateTowardMouse();
        else
            ApplyIdleRotation();
    }

    private void ApplyIdleRotation()
    {
        switch (m_RotationMode)
        {
            case RotationMode.FullSpin:
                m_CurrentItem.transform.Rotate(Vector3.up * m_IdleRotationSpeed * Time.deltaTime, Space.Self);
                WobbleItem(m_WobbleAmplitude, m_WobbleFrequency, axisX: true, axisZ: true);
                break;

            case RotationMode.YawAndWobble:
                m_CurrentItem.transform.Rotate(Vector3.up * m_IdleRotationSpeed * Time.deltaTime, Space.Self);
                WobbleItem(m_WobbleAmplitude * 0.5f, m_WobbleFrequency, axisX: true, axisZ: false);
                break;

            case RotationMode.GentleSway:
                float xTilt = Mathf.Sin(m_Time * m_WobbleFrequency) * m_WobbleAmplitude;
                float yTilt = Mathf.Sin(m_Time * (m_WobbleFrequency * 0.5f)) * (m_WobbleAmplitude * 0.5f);
                m_CurrentItem.transform.localRotation = Quaternion.Euler(xTilt, yTilt, 0f);
                break;

            case RotationMode.None:
                break;
        }
    }

    private void WobbleItem(float amplitude, float frequency, bool axisX, bool axisZ)
    {
        float wobble = Mathf.Sin(m_Time * frequency) * amplitude;
        Vector3 euler = m_CurrentItem.transform.localEulerAngles;
        if (axisX) euler.x = wobble;
        if (axisZ) euler.z = Mathf.Cos(m_Time * frequency * 0.8f) * amplitude;
        m_CurrentItem.transform.localEulerAngles = euler;
    }

    public void SetItem(GameObject item, bool InInstantTransition)
    {
        m_CurrentItem = item;
        item.transform.SetParent(m_HolderTransform);
        // Start with small scale or offset for smooth "pop in"

        if (InInstantTransition)
            item.transform.localPosition = new Vector3(0, -1f, 0);

        item.transform.localScale = Vector3.one * 0.8f;

        // Animate position + scale smoothly to final placement
        LeanTween.moveLocal(item, Vector3.zero, 0.3f)
            .setEaseOutBack();

        LeanTween.scale(item, Vector3.one, 0.3f)
            .setEaseOutBack();

        // Optional: small rotation alignment
        LeanTween.rotateLocal(item, Vector3.zero, 0.25f)
            .setEaseOutCubic();
    }

    public GameObject GetItem()
    {
        return m_CurrentItem;
    }

    public void ClearItem()
    {
        if (m_CurrentItem != null)
        {
            m_CurrentItem = null;
        }
    }

    public void ClearAndDestroyItem()
    {
        if (m_CurrentItem != null)
        {
            Destroy(m_CurrentItem);
            m_CurrentItem = null;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (m_CurrentItem == null) return;
        OnItemClicked?.Invoke(this, m_CurrentItem);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        m_IsHovered = true;
        OnItemHovered?.Invoke(this, m_CurrentItem);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        m_IsHovered = false;
        OnItemExit?.Invoke(this, m_CurrentItem);
    }

    private void RotateTowardMouse()
    {
        if (Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform,
            mousePos,
            null,
            out Vector2 localMousePos
        );

        RectTransform rect = (RectTransform)transform;
        Vector2 normalized = new Vector2(
            Mathf.Clamp(localMousePos.x / (rect.rect.width * 0.5f), -1f, 1f),
            Mathf.Clamp(localMousePos.y / (rect.rect.height * 0.5f), -1f, 1f)
        );

        m_TargetRotation = new Vector3(
            -normalized.y * m_MaxHoverTilt,
            normalized.x * m_MaxHoverTilt,
            0f
        );

        Quaternion targetRot = Quaternion.Euler(m_TargetRotation);
        m_CurrentItem.transform.localRotation = Quaternion.Slerp(
            m_CurrentItem.transform.localRotation,
            targetRot,
            Time.deltaTime * m_HoverRotateSpeed
        );
    }

    public void ShouldRotate(bool InShouldRotate)
    {
        m_ShouldRotate = InShouldRotate;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnItemHold?.Invoke(this, m_CurrentItem);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        OnItemLetGo?.Invoke(this, m_CurrentItem);
    }
}
