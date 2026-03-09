using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Scriptable Objects/PipEffect/Red")]
public class RedPipEffectSO : PipEffectSO
{
    public int MultAdd = 3;

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
        InScoreContext.Multiplier += MultAdd;
        InScoreContext.ScoreHandler.UpdateMultText(InScoreContext);

        yield return OnEffectSucceed(InScoreContext);
    }

    public override void ShowFeedbackText(ScoreContext InScoreContext)
    {
        string text = "+" + MultAdd;
        FeedbackTextHandler.Instance.ShowFeedbackOnDice(InScoreContext.SourceDice.transform.position, text, ColorTextFormatter.MultColor);
    }
}