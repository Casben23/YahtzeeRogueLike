using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Scriptable Objects/PipEffect/Purple")]
public class PurplePipEffectSO : PipEffectSO
{
    public float Multiply = 1.5f;

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
        InScoreContext.Points = Mathf.FloorToInt(InScoreContext.Points * Multiply);
        yield return OnEffectSucceed(InScoreContext);
    }

    public override void ShowFeedbackText(ScoreContext InScoreContext)
    {
        string text = "X" + Multiply;
        FeedbackTextHandler.Instance.ShowFeedbackOnDice(InScoreContext.SourceDice.transform.position, text, ColorTextFormatter.PointsColor);
    }
}
