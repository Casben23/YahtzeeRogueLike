using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Scriptable Objects/PipEffect/Pink")]
public class PinkPipEffectSO : PipEffectSO
{
    public float Multiply = 1.5f;

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
        InScoreContext.Multiplier = Mathf.FloorToInt(InScoreContext.Multiplier * Multiply);
        yield return OnEffectSucceed(InScoreContext);
    }

    public override void ShowFeedbackText(ScoreContext InScoreContext)
    {
        string text = "X" + Multiply;
        FeedbackTextHandler.Instance.ShowFeedbackOnDice(InScoreContext.SourceDice.transform.position, text, ColorTextFormatter.MultColor);
    }
}
