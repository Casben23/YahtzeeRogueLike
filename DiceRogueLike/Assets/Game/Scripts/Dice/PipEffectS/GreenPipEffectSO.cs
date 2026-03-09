using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Scriptable Objects/PipEffect/Green")]
public class GreenPipEffectSO : PipEffectSO
{
    public int CashToAdd = 1;

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
        GameState.Instance.GiveCash(CashToAdd);
        yield return OnEffectSucceed(InScoreContext);
    }

    public override void ShowFeedbackText(ScoreContext InScoreContext)
    {
        string text = "+" + CashToAdd;
        FeedbackTextHandler.Instance.ShowFeedbackOnDice(InScoreContext.SourceDice.transform.position, text, ColorTextFormatter.CashColor);
    }
}
