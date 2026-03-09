using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "OddDiceCharmSO", menuName = "Scriptable Objects/CharmEffectSO/OddDiceCharm")]
public class OddDiceCharmSO : CharmEffectSO
{
    [SerializeField] private int PointsToAdd = 10;

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
        yield break;
    }

    public override void Subscribe()
    {
        EffectEventSystem.OnBaseValueScored += TriggerEffect;
    }

    public override void Unsubscribe()
    {
        EffectEventSystem.OnBaseValueScored -= TriggerEffect;
    }

    private IEnumerator TriggerEffect(ScoreContext InScoreContext)
    {
        if (InScoreContext.DiceBaseValue % 2 != 1)
            yield break;

        InScoreContext.Points += PointsToAdd;
        InScoreContext.ScoreHandler.UpdatePointsText(InScoreContext);
        yield return OnEffectSucceed(InScoreContext);
    }

    public override void ShowFeedbackText(ScoreContext InScoreContext)
    {
        string text = "+" + PointsToAdd.ToString();
    }
}
