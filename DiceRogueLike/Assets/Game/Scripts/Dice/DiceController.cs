using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering.Universal;

public class DiceFaceDataContainer
{
    public DecalProjector DecalProjector;
    public DiceFaceSO FaceData;
}

public enum DiceStatus
{
    InHand,
    Rolling,
    Settled,
    InShop
}

public class DiceController : MonoBehaviour
{
    [SerializeField] private List<DiceFaceSO> m_FaceData;
    [SerializeField] private DiceMaterialEffectSO m_DiceMaterialData;

    private List<DiceFaceDataContainer> m_FaceDataContainers = new List<DiceFaceDataContainer>();
    private DiceFaceSO m_CurrentFaceHit = null;

    private Rigidbody m_Rb;

    private DiceStatus m_Status = DiceStatus.InHand;
    private bool m_Selected = false;

    private Renderer m_Renderer;
    private Outline m_Outline;

    private float m_MinRollTimeStamp = 0;

    void Start()
    {
        m_Rb = GetComponent<Rigidbody>();
        m_Renderer = GetComponent<Renderer>();

        m_Outline = GetComponent<Outline>();
        m_Outline.enabled = false;

        if(m_DiceMaterialData != null)
            m_Renderer.material = new Material(m_DiceMaterialData.Material);

        SetupDiceFaces();
    }

    private void Update()
    {
        if (m_Status == DiceStatus.Rolling && Time.realtimeSinceStartup >= m_MinRollTimeStamp)
        {
            if (Math.Abs(m_Rb.angularVelocity.magnitude) < 0.0001f && Math.Abs(m_Rb.linearVelocity.magnitude) < 0.0001f)
            {
                m_CurrentFaceHit = GetTopFace();
                SetDiceStatus(DiceStatus.Settled);
            }
        }
    }

    public void SetNewMaterialEffect(DiceMaterialEffectSO InDiceMaterial)
    {
        m_Renderer.material = new Material(InDiceMaterial.Material);
        m_DiceMaterialData = Instantiate(InDiceMaterial);
    }

    private DiceFaceSO GetTopFace()
    {
        DiceFaceDataContainer topFace = null;
        float lowestDot = Mathf.Infinity;

        foreach (DiceFaceDataContainer face in m_FaceDataContainers)
        {
            float dot = Vector3.Dot(face.DecalProjector.transform.forward, Vector3.up);

            if (dot < lowestDot)
            {
                lowestDot = dot;
                topFace = face;
            }
        }
        Debug.Log("TopFace: " + topFace.FaceData.BasePoints);

        Debug.DrawLine(topFace.DecalProjector.transform.position, topFace.DecalProjector.transform.position + topFace.DecalProjector.transform.forward * 10);
        return topFace.FaceData;
    }

    public DiceFaceSO GetCurrentTopFace()
    {
        return m_CurrentFaceHit;
    }

    private void SetupDiceFaces()
    {
        DecalProjector[] decalProjectors = gameObject.GetComponentsInChildren<DecalProjector>();
        if (decalProjectors.Length <= 0)
        {
            Debug.LogError("No Decal Projectors Found On Dice");
            return;
        }

        for (int i = 0; i < decalProjectors.Length; i++)
        {
            DiceFaceDataContainer newFaceDataContainer = new DiceFaceDataContainer();
            newFaceDataContainer.DecalProjector = decalProjectors[i];

            if (i >= m_FaceData.Count)
            {
                newFaceDataContainer.FaceData = null;
                m_FaceDataContainers.Add(newFaceDataContainer);
                continue;
            }

            newFaceDataContainer.DecalProjector.material = m_FaceData[i].FaceMaterial;
            newFaceDataContainer.FaceData = Instantiate(m_FaceData[i]);
            m_FaceDataContainers.Add(newFaceDataContainer);
            decalProjectors[i].enabled = true;

            PipEffectSO pipEffect = newFaceDataContainer.FaceData.PipEffect;
            if (pipEffect != null)
            {
                decalProjectors[i].material = new Material(decalProjectors[i].material);
                decalProjectors[i].material.SetColor("_BaseColor", pipEffect.PipColor);
            }
        }
    }

    public void ResetDice()
    {
        m_Outline.enabled = false;
        SetDiceStatus(DiceStatus.InHand);
        SetIsSelected(false);
        m_Rb.isKinematic = true;
    }

    public void SetDiceStatus(DiceStatus InStatus)
    {
        m_Status = InStatus;

        if(m_Status == DiceStatus.Rolling)
            m_MinRollTimeStamp = Time.realtimeSinceStartup + 1.0f;
    }

    public void SetIsSelected(bool InIsSelected)
    {
        m_Selected = InIsSelected;
        gameObject.GetComponentInChildren<Light>().enabled = m_Selected;

        if (m_Status == DiceStatus.Settled)
        {
            float targetWidth = 6.4f;
            m_Outline.OutlineWidth = 0;
            m_Outline.enabled = m_Selected;

            LeanTween.value(gameObject, 0, targetWidth, 0.3f)
            .setOnUpdate((float val) =>
            {
                m_Outline.OutlineWidth = val;
            }).setEaseOutElastic();
            GameState.Instance.UpdateScoreHandler();
        }
    }

    public void FlipSelection()
    {
        m_Selected = !m_Selected;
        gameObject.GetComponentInChildren<Light>().enabled = m_Selected;

        if (m_Status == DiceStatus.Settled)
        {
            float targetWidth = 6.4f;
            m_Outline.OutlineWidth = 0;
            m_Outline.enabled = m_Selected;

            LeanTween.value(gameObject, 0, targetWidth, 0.3f)
            .setOnUpdate((float val) =>
            {
                m_Outline.OutlineWidth = val;
            }).setEaseOutElastic();

            GameState.Instance.UpdateScoreHandler();
        }
    }

    public DiceStatus GetDiceStatus() { return m_Status; }

    public bool IsSelected() { return m_Selected; }

    public IEnumerator StartScoreSequence(ScoreContext InScoreContext)
    {
        InScoreContext.SourceDice = this;
        InScoreContext.DiceBaseValue = m_CurrentFaceHit.BasePoints;

        // Score Base Dice Value
        InScoreContext.Points += m_CurrentFaceHit.BasePoints;
        InScoreContext.ScoreHandler.AnimateBounce(transform);
        InScoreContext.ScoreHandler.UpdatePointsText(InScoreContext);

        string text = "+" + m_CurrentFaceHit.BasePoints.ToString();
        FeedbackTextHandler.Instance.ShowFeedbackOnDice(transform.position, text, Color.blue);

        yield return new WaitForSeconds(InScoreContext.DelayBetweenEffects);
        
        yield return EffectEventSystem.InvokeOnBaseValueScored(InScoreContext);

        if (m_CurrentFaceHit.PipEffect != null)
        {
            yield return m_CurrentFaceHit.PipEffect.TryTriggerEffect(InScoreContext);
        }

        if(m_DiceMaterialData != null)
        {
            yield return m_DiceMaterialData.TryTriggerEffect(InScoreContext);
        }
    }

    public DiceFaceDataContainer GetFaceDataContainer(DecalProjector InCorrespondingProjector)
    {
        foreach (DiceFaceDataContainer dataContainer in m_FaceDataContainers)
        {
            if(dataContainer.DecalProjector == InCorrespondingProjector)
            {
                return dataContainer;
            }
        }

        return null;
    }

    public void SetOutlineActive(bool InActive)
    {
        m_Outline.enabled = InActive;
    }
}
