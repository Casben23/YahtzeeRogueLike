using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/DiceMaterialEffectSO/CopperMaterialEffect")]
public class CopperDiceMaterialEffectSO : DiceMaterialEffectSO
{
    private bool hasTriggeredThisDice = false;

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
        if (InScoreContext.DiceBaseValue != 1)
            yield break;

        if (hasTriggeredThisDice)
        {
            hasTriggeredThisDice = false;
            yield break;
        }

        hasTriggeredThisDice = true;

        yield return OnEffectSucceed(InScoreContext);
        yield return InScoreContext.SourceDice.StartScoreSequence(InScoreContext);
    }
    public override void ShowFeedbackText(ScoreContext InScoreContext)
    {
        string text = "RETRIGGER";
        FeedbackTextHandler.Instance.ShowFeedbackOnDice(InScoreContext.SourceDice.transform.position, text, Color.white);
    }
}
