using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Scriptable Objects/PipEffect/Blue")]
public class BluePipEffectSO : PipEffectSO
{
    public int PointsAdd = 10;

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
        InScoreContext.Points += PointsAdd;
        InScoreContext.ScoreHandler.UpdatePointsText(InScoreContext);

        yield return OnEffectSucceed(InScoreContext);
    }

    public override void ShowFeedbackText(ScoreContext InScoreContext)
    {
        string text = "+" + PointsAdd.ToString();
        FeedbackTextHandler.Instance.ShowFeedbackOnDice(InScoreContext.SourceDice.transform.position, text, ColorTextFormatter.PointsColor);
    }
}
