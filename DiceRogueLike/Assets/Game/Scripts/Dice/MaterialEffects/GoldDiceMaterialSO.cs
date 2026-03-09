using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "GoldMaterialSO", menuName = "Scriptable Objects/DiceMaterialEffectSO/GoldMaterialEffect")]
public class GoldDiceMaterialSO : DiceMaterialEffectSO
{
    private bool hasTriggeredThisDice = false;

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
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
