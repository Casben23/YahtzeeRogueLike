using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class DiceEditor : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
    [SerializeField] private float m_RotationSpeed = 0.3f;
    [SerializeField] private float m_SmoothTime = 0.1f;
    [SerializeField] private float m_InertiaDamping = 2.5f;
    [SerializeField] private LayerMask m_DiceFaceLayerMask;
    [SerializeField] private LayerMask m_DiceLayerMask;

    [Header("Raycast Settings")]
    [SerializeField] private Camera m_RaycastCamera;
    [SerializeField] private GameObject m_FaceOutlineObject;

    private GameObject m_InspectDice;

    private GameObject m_CurrentOutlineObject;
    private bool m_IsDragging;
    private Vector2 m_LastMousePosition;
    private Vector2 m_CurrentVelocity;
    private Vector2 m_InertiaVelocity;

    // Update is called once per frame
    void Update()
    {
        if (m_InspectDice == null)
            return;

        if (m_IsDragging)
        {
            Vector2 currentMousePosition = Mouse.current.position.ReadValue();
            Vector2 delta = currentMousePosition - m_LastMousePosition;

            m_CurrentVelocity = Vector2.Lerp(m_CurrentVelocity, delta, Time.deltaTime / m_SmoothTime);

            float rotX = m_CurrentVelocity.y * m_RotationSpeed;
            float rotY = -m_CurrentVelocity.x * m_RotationSpeed;

            m_InspectDice.transform.Rotate(Vector3.up, rotY, Space.World);
            m_InspectDice.transform.Rotate(Vector3.right, rotX, Space.World);

            m_InertiaVelocity = m_CurrentVelocity;

            m_LastMousePosition = currentMousePosition;
        }
        else
        {
            if (m_InertiaVelocity.sqrMagnitude > 0.001f)
            {
                float rotX = m_InertiaVelocity.y * m_RotationSpeed;
                float rotY = -m_InertiaVelocity.x * m_RotationSpeed;

                m_InspectDice.transform.Rotate(Vector3.up, rotY, Space.World);
                m_InspectDice.transform.Rotate(Vector3.right, rotX, Space.World);

                m_InertiaVelocity = Vector2.Lerp(m_InertiaVelocity, Vector2.zero, Time.deltaTime * m_InertiaDamping);
            }
        }
    }

    public void SetInspectDice(GameObject InDice)
    {
        m_InspectDice = InDice;

        if(m_CurrentOutlineObject != null)
        {
            Destroy(m_CurrentOutlineObject);
            m_CurrentOutlineObject = null;
        }
    }

    public void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
    {
        m_LastMousePosition = Mouse.current.position.ReadValue();
        m_IsDragging = true;
        m_InertiaVelocity = Vector2.zero;
    }

    public void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData)
    {
        m_IsDragging = false;
    }

    public void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData)
    {
        if (m_InspectDice == null || m_RaycastCamera == null)
            return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = m_RaycastCamera.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, m_DiceFaceLayerMask))
        {
            DecalProjector decalProjector = hit.collider.gameObject.GetComponent<DecalProjector>();
            DiceController diceController = m_InspectDice.GetComponent<DiceController>();

            DiceFaceDataContainer faceDataContainer = diceController.GetFaceDataContainer(decalProjector);
            if(faceDataContainer == null)
            {
                Debug.Log("No Face Data Found!");
            }
            else
            {
                Debug.Log("Clicked On Number: " + faceDataContainer.FaceData.BasePoints);
            }
        }
    }

    public DiceFaceDataContainer TryGetHoverDiceFace()
    {
        if (m_InspectDice == null)
            return null;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = m_RaycastCamera.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, m_DiceFaceLayerMask))
        {
            DecalProjector decalProjector = hit.collider.gameObject.GetComponent<DecalProjector>();
            DiceController diceController = m_InspectDice.GetComponent<DiceController>();

            DiceFaceDataContainer faceDataContainer = diceController.GetFaceDataContainer(decalProjector);
            if (faceDataContainer != null)
            {
                if (m_CurrentOutlineObject == null)
                {
                    GameObject outlineObject = Instantiate(m_FaceOutlineObject, hit.collider.transform);
                    outlineObject.transform.localPosition = Vector3.zero;
                    outlineObject.transform.localRotation = Quaternion.identity;
                    outlineObject.transform.localScale = new Vector3(1f, 1f, 0.05f);
                    m_CurrentOutlineObject = outlineObject;
                }
                else
                {
                    m_CurrentOutlineObject.transform.parent = hit.collider.transform;
                    m_CurrentOutlineObject.transform.localPosition = Vector3.zero;
                    m_CurrentOutlineObject.transform.localRotation = Quaternion.identity;
                    m_CurrentOutlineObject.transform.localScale = new Vector3(1f, 1f, 0.05f);
                }

                return faceDataContainer;
            }
        }
        else
        {
            if (m_CurrentOutlineObject != null)
            {
                Destroy(m_CurrentOutlineObject.gameObject);
            }
        }

        return null;
    }

    public DiceController TryGetHoverDice()
    {
        if (m_InspectDice == null)
            return null;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = m_RaycastCamera.ScreenPointToRay(mousePos);
        DiceController currentDiceController = m_InspectDice.GetComponent<DiceController>();

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, m_DiceLayerMask))
        {
            DiceController hitDiceController = hit.transform.GetComponent<DiceController>();
            if (hitDiceController != currentDiceController)
                return null;

            currentDiceController.SetOutlineActive(true);
            return currentDiceController;
        }
        else
        {
            currentDiceController.SetOutlineActive(false);
        }

        return null;
    }

    public void RemoveHighlight()
    {
        if(m_CurrentOutlineObject != null)
            Destroy(m_CurrentOutlineObject);

        DiceController currentDiceController = m_InspectDice.GetComponent<DiceController>();
        if(currentDiceController != null)
        {
            currentDiceController.SetOutlineActive(false);
        }
    }
}
