using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public static class EffectEventSystem
{
    public static event Func<ScoreContext, IEnumerator> OnBaseValueScored;
    public static event Func<ScoreContext, IEnumerator> OnPipEffect;
    public static event Func<ScoreContext, IEnumerator> OnMaterialEffect;
    public static event Func<ScoreContext, IEnumerator> OnDiceScoreFinished;
    public static event Func<ScoreContext, IEnumerator> OnCharmEffect;

    public static IEnumerator InvokeOnBaseValueScored(ScoreContext InScoreContext)
    {
        if (OnBaseValueScored == null)
            yield break;

        foreach(Delegate del in OnBaseValueScored.GetInvocationList())
        {
            IEnumerator enumerator = (del as Func<ScoreContext, IEnumerator>)?.Invoke(InScoreContext);
            if(enumerator != null)
                yield return InScoreContext.ScoreHandler.StartCoroutine(enumerator);
        }
    }

    public static IEnumerator InvokeOnPipEffect(ScoreContext InScoreContext)
    {
        if (OnPipEffect == null)
            yield break;

        List<Coroutine> coroutinesToTrigger = new List<Coroutine>();
        foreach (Delegate del in OnPipEffect.GetInvocationList())
        {
            IEnumerator enumerator = (del as Func<ScoreContext, IEnumerator>)?.Invoke(InScoreContext);
            if (enumerator != null)
                coroutinesToTrigger.Add(InScoreContext.ScoreHandler.StartCoroutine(enumerator));
        }

        foreach (var coroutine in coroutinesToTrigger)
            yield return coroutine;
    }

    public static IEnumerator InvokeOnMaterialEffect(ScoreContext InScoreContext)
    {
        if (OnMaterialEffect == null)
            yield break;

        List<Coroutine> coroutinesToTrigger = new List<Coroutine>();
        foreach (Delegate del in OnMaterialEffect.GetInvocationList())
        {
            IEnumerator enumerator = (del as Func<ScoreContext, IEnumerator>)?.Invoke(InScoreContext);
            if (enumerator != null)
                coroutinesToTrigger.Add(InScoreContext.ScoreHandler.StartCoroutine(enumerator));
        }

        foreach (var coroutine in coroutinesToTrigger)
            yield return coroutine;
    }

    public static IEnumerator InvokeOnDiceScoreFinished(ScoreContext InScoreContext)
    {
        if (OnDiceScoreFinished == null)
            yield break;

        List<Coroutine> coroutinesToTrigger = new List<Coroutine>();
        foreach (Delegate del in OnDiceScoreFinished.GetInvocationList())
        {
            IEnumerator enumerator = (del as Func<ScoreContext, IEnumerator>)?.Invoke(InScoreContext);
            if (enumerator != null)
                coroutinesToTrigger.Add(InScoreContext.ScoreHandler.StartCoroutine(enumerator));
        }

        foreach (var coroutine in coroutinesToTrigger)
            yield return coroutine;
    }

    public static IEnumerator InvokeOnCharmEffect(ScoreContext InScoreContext)
    {
        if (OnCharmEffect == null)
            yield break;

        List<Coroutine> coroutinesToTrigger = new List<Coroutine>();
        foreach (Delegate del in OnCharmEffect.GetInvocationList())
        {
            IEnumerator enumerator = (del as Func<ScoreContext, IEnumerator>)?.Invoke(InScoreContext);
            if (enumerator != null)
                coroutinesToTrigger.Add(InScoreContext.ScoreHandler.StartCoroutine(enumerator));
        }

        foreach (var coroutine in coroutinesToTrigger)
            yield return coroutine;
    }
}
