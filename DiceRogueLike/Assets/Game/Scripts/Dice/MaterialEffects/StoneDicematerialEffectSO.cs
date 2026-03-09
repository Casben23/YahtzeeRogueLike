using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "GoldMaterialSO", menuName = "Scriptable Objects/DiceMaterialEffectSO/StoneDicematerialEffect")]
public class StoneDicematerialEffectSO : DiceMaterialEffectSO
{
    [SerializeField] private int PointsToAdd = 10;

    public override void ShowFeedbackText(ScoreContext InScoreContext)
    {
        string text = "+" + PointsToAdd.ToString();
        FeedbackTextHandler.Instance.ShowFeedbackOnDice(InScoreContext.SourceDice.transform.position, text, Color.lightBlue);
    }

    public override IEnumerator TryTriggerEffect(ScoreContext InScoreContext)
    {
        InScoreContext.Points += PointsToAdd;
        InScoreContext.ScoreHandler.UpdatePointsText(InScoreContext);
        yield return OnEffectSucceed(InScoreContext);
    }
}
