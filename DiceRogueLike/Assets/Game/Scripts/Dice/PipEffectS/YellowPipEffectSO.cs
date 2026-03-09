using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Scriptable Objects/PipEffect/Yellow")]
public class YellowPipEffectSO : PipEffectSO
{
    public int MultToAdd = 4;
    public int Chance = 20;

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
        InScoreContext.Multiplier += MultToAdd;
        InScoreContext.ScoreHandler.UpdateMultText(InScoreContext);

        yield return OnEffectSucceed(InScoreContext);

        int rand = Random.Range(0, 100);
        if (rand <= Chance)
        {
            InScoreContext.Multiplier += MultToAdd;
            InScoreContext.ScoreHandler.UpdateMultText(InScoreContext);

            yield return OnEffectSucceed(InScoreContext);
        }
    }

    public override void ShowFeedbackText(ScoreContext InScoreContext)
    {
        string text = "+" + MultToAdd;
        FeedbackTextHandler.Instance.ShowFeedbackOnDice(InScoreContext.SourceDice.transform.position, text, ColorTextFormatter.MultColor);
    }
}
