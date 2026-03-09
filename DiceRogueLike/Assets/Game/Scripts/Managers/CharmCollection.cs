using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharmCollection : MonoBehaviour
{
    public static CharmCollection Instance { get; private set; }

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

    [SerializeField] private GameObject m_CharmHolderObject;
    [SerializeField] private GameObject m_CharmGrid;
    List<CharmHolder> m_ActiveCharms = new List<CharmHolder>();

    [Header("--DEBUG--")]
    [SerializeField] private CharmEffectSO m_DebugCharm;

    public List<CharmHolder> GetActiveCharms()
    {
        return m_ActiveCharms;
    }

    public void SetupNewCharm(CharmEffectSO InCharmEffect)
    {
        GameObject newCharm = Instantiate(m_CharmHolderObject, m_CharmGrid.transform);
        newCharm.transform.localPosition = Vector3.zero;

        CharmHolder charmHolder = newCharm.GetComponent<CharmHolder>();
        if(charmHolder == null)
        {
            Debug.LogError("No Charm Holder Found!");
            return;
        }

        charmHolder.SetupCharm(InCharmEffect);
        InCharmEffect.Subscribe();
        m_ActiveCharms.Add(charmHolder);
    }

    private void OnDestroy()
    {
        foreach(CharmHolder charmHolder in m_ActiveCharms)
        {
            charmHolder.GetCharmEffect().Unsubscribe();
        }
    }

    private void Update()
    {
        // ___DEBUG___
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            SetupNewCharm(Instantiate(m_DebugCharm));
        }
    }
}
