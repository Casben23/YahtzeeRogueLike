using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "DiceMaterialEffectSO", menuName = "Scriptable Objects/DiceMaterialEffectSO")]
public abstract class DiceMaterialEffectSO : DiceCustomization, IShopVisualizable
{
    public string Name;
    public string EffectDescription;

    public Material Material;
    public GameObject MaterialVisualzier;

    //If effect fail call yield break, else call yield return OnEffectSucced();
    public abstract IEnumerator TryTriggerEffect(ScoreContext InScoreContext);

    protected IEnumerator OnEffectSucceed(ScoreContext InScoreContext)
    {
        InScoreContext.LastMaterialEffectTriggered = this;
        InScoreContext.ScoreHandler.AnimateBounce(InScoreContext.SourceDice.transform);
        ShowFeedbackText(InScoreContext);

        yield return new WaitForSeconds(InScoreContext.DelayBetweenEffects);

        yield return EffectEventSystem.InvokeOnMaterialEffect(InScoreContext);
    }
    public abstract void ShowFeedbackText(ScoreContext InScoreContext);

    public override bool Apply(DiceEditor InDiceEditor)
    {
        if (m_HoveredDice != null)
        {
            m_HoveredDice.SetNewMaterialEffect(this);
            return true;
        }

        return false;
    }

    public override void UpdateDrag(DiceEditor InDiceEditor)
    {
        m_HoveredDice = InDiceEditor.TryGetHoverDice();
    }

    public GameObject GetVisualizerPrefab() => MaterialVisualzier;

    public void ApplyVisualizerData(GameObject visualizerObject)
    {
        var renderer = visualizerObject.GetComponentInChildren<Renderer>();
        if (renderer != null)
            renderer.material = new Material(Material);
    }
}
