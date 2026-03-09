using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "PipEffectSO", menuName = "Scriptable Objects/PipEffect")]
public abstract class PipEffectSO : DiceCustomization, IShopVisualizable
{
    public string Name;
    public string EffectDescription;

    public Color PipColor;
    public GameObject SprayCanPrefab;

    //If effect fail call yield break, else call yield return OnEffectSucced();
    public abstract IEnumerator TryTriggerEffect(ScoreContext InScoreContext);

    protected IEnumerator OnEffectSucceed(ScoreContext InScoreContext)
    {
        InScoreContext.LastPipEffectTriggered = this;
        InScoreContext.ScoreHandler.AnimateBounce(InScoreContext.SourceDice.transform);
        ShowFeedbackText(InScoreContext);

        yield return new WaitForSeconds(InScoreContext.DelayBetweenEffects);

        yield return EffectEventSystem.InvokeOnPipEffect(InScoreContext);
    }

    public abstract void ShowFeedbackText(ScoreContext InScoreContext);

    public override bool Apply(DiceEditor InDiceEditor)
    {
        if(m_HoveredFace != null)
        {
            PipEffectSO runtimeEffect = Instantiate(this);
            m_HoveredFace.FaceData.PipEffect = runtimeEffect;

            Color color = runtimeEffect.PipColor;
            Material newMat = new Material(m_HoveredFace.DecalProjector.material);
            newMat.SetColor("_BaseColor", color);
            m_HoveredFace.DecalProjector.material = newMat;
            return true;
        }

        return false;
    }

    public override void UpdateDrag(DiceEditor InDiceEditor)
    {
        m_HoveredFace = InDiceEditor.TryGetHoverDiceFace();
    }

    public GameObject GetVisualizerPrefab() => SprayCanPrefab;

    public void ApplyVisualizerData(GameObject visualizerObject)
    {
        var renderer = visualizerObject.GetComponentInChildren<Renderer>();
        if(renderer != null)
        {
            var mat = new Material(renderer.material);
            mat.SetColor("_MainColor", PipColor);
            renderer.material = mat;
        }
    }
}
