using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "OddDiceCharmSO", menuName = "Scriptable Objects/CharmEffectSO/WarmHandsCharm")]
public class WarmHandsCharmSO : CharmEffectSO
{
    [SerializeField] private int PointsToAdd = 20;
    
    public override void ShowFeedbackText(ScoreContext InScoreContext)
    {
        string text = "+" + PointsToAdd.ToString();
    }

    public override void Subscribe()
    {
    }

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
        List<DiceController> diceInHand = DiceCollection.Instance.GetActiveDiceInHand();
        if (diceInHand.Count <= 0)
            yield break;

        foreach (var dice in diceInHand)
        {
            InScoreContext.Points += PointsToAdd;
            InScoreContext.ScoreHandler.UpdatePointsText(InScoreContext);
            yield return OnEffectSucceed(InScoreContext);
        }
    }

    public override void Unsubscribe()
    {
    }
}
