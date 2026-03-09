using System.Collections;
using System.Security.Cryptography;
using UnityEngine;

[CreateAssetMenu(fileName = "CharmEffectSO", menuName = "Scriptable Objects/CharmEffectSO")]
public abstract class CharmEffectSO : ScriptableObject, IShopVisualizable, IPurchasable
{
    public string Name;
    public string EffectDescription;

    public Sprite Icon;

    public GameObject CharmVisualizer;

    public int Cost;
    public Rarity Rarity;

    //If effect fail, call "yield break", else call yield return "OnEffectSucceed()";
    public abstract IEnumerator TryTriggerEffect(ScoreContext InScoreContext);

    protected IEnumerator OnEffectSucceed(ScoreContext InScoreContext)
    {
        InScoreContext.LastCharmEffectTriggered = this;
        ShowFeedbackText(InScoreContext);

        yield return new WaitForSeconds(InScoreContext.DelayBetweenEffects);

        yield return EffectEventSystem.InvokeOnCharmEffect(InScoreContext);
    }

    public abstract void Subscribe();
    public abstract void Unsubscribe();

    public abstract void ShowFeedbackText(ScoreContext InScoreContext);

    public void Apply()
    {
        CharmCollection.Instance.SetupNewCharm(Instantiate(this));
    }

    public GameObject GetVisualizerPrefab() => CharmVisualizer;
    public void ApplyVisualizerData(GameObject visualizerObject)
    {
        var image = visualizerObject.GetComponentInChildren<UnityEngine.UI.Image>();
        if (image != null)
        {
            image.sprite = Icon;
        }
    }

    public (bool, int) TryPurchase()
    {
        if (GameState.Instance.GetCurrentCashAmount() >= Cost)
        {
            return (true, Cost);
        }

        return (false, Cost);
    }
}
