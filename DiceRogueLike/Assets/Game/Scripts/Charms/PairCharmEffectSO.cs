using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "PairCharmEffectSO", menuName = "Scriptable Objects/CharmEffectSO/PairCharmEffectSO")]
public class PairCharmEffectSO : CharmEffectSO
{
    [SerializeField] int MultToAdd = 4;

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
        if (InScoreContext.Combination != DiceCombinationType.Pair)
            yield break;

        InScoreContext.Multiplier += MultToAdd;
        InScoreContext.ScoreHandler.UpdateMultText(InScoreContext);

        yield return OnEffectSucceed(InScoreContext);
    }

    public override void Subscribe() { }

    public override void Unsubscribe() { }

    public override void ShowFeedbackText(ScoreContext InScoreContext)
    {
        string text = "+" + MultToAdd.ToString();
    }
}
