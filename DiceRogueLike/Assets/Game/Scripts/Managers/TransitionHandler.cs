using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TransitionObject
{
    public Transform Target;
    public Vector3 MoveOffset;
    public float MoveDuration = 0.5f;
    public float Delay = 0f;
    public LeanTweenType EaseType = LeanTweenType.easeInOutQuad;

    [HideInInspector] public Vector3 InitialPosition;
    [HideInInspector] public Vector2 InitialAnchoredPosition;
}

[System.Serializable]
public class TransitionSequence
{
    public string Name;                       // e.g. "ShopEnter", "ShopExit", "GameEnter"
    public List<TransitionObject> Objects;    // All objects that move as part of this transition
}

public class TransitionHandler : MonoBehaviour
{
    public List<TransitionSequence> Transitions;

    private void Awake()
    {
        // Store initial positions for all objects
        foreach (var seq in Transitions)
        {
            foreach (var obj in seq.Objects)
            {
                if (obj.Target == null) continue;

                if (obj.Target.TryGetComponent(out RectTransform rect))
                    obj.InitialAnchoredPosition = rect.anchoredPosition;
                else
                    obj.InitialPosition = obj.Target.localPosition;
            }
        }
    }

    /// <summary>
    /// Trigger a transition by name.
    /// </summary>
    public void TriggerTransition(string transitionName, bool reverse = false, bool playSimultaneously = true)
    {
        var transition = Transitions.Find(t => t.Name == transitionName);
        if (transition == null)
        {
            Debug.LogWarning($"TransitionHandler: No transition found with name '{transitionName}'");
            return;
        }

        StartCoroutine(PlayTransition(transition, reverse, playSimultaneously));
    }

    private IEnumerator PlayTransition(TransitionSequence transition, bool reverse, bool playSimultaneously)
    {
        // Pre-position objects if reversed (so they’re ready before delays)
        if (reverse)
        {
            foreach (var obj in transition.Objects)
            {
                if (obj.Target == null) continue;

                if (obj.Target.TryGetComponent(out RectTransform rect))
                    rect.anchoredPosition = obj.InitialAnchoredPosition + (Vector2)obj.MoveOffset;
                else
                    obj.Target.localPosition = obj.InitialPosition + obj.MoveOffset;
            }
        }

        foreach (var obj in transition.Objects)
        {
            if (obj.Target == null)
                continue;

            if (playSimultaneously)
            {
                StartCoroutine(AnimateObject(obj, reverse));
            }
            else
            {
                yield return AnimateObject(obj, reverse);
            }
        }

        // Wait until all animations are complete (if parallel)
        if (playSimultaneously)
        {
            float maxDuration = 0f;
            foreach (var obj in transition.Objects)
                maxDuration = Mathf.Max(maxDuration, obj.MoveDuration + obj.Delay);

            yield return new WaitForSeconds(maxDuration);
        }
    }

    private IEnumerator AnimateObject(TransitionObject obj, bool reverse)
    {
        yield return new WaitForSeconds(obj.Delay);

        if (obj.Target.TryGetComponent(out RectTransform rect))
        {
            Vector2 startPos, endPos;

            if (reverse)
            {
                startPos = rect.anchoredPosition; // already placed in Awake or pre-phase
                endPos = obj.InitialAnchoredPosition;
            }
            else
            {
                startPos = obj.InitialAnchoredPosition;
                endPos = obj.InitialAnchoredPosition + (Vector2)obj.MoveOffset;
            }

            LeanTween.move(rect, endPos, obj.MoveDuration)
                .setEase(obj.EaseType);
        }
        else
        {
            Vector3 startPos, endPos;

            if (reverse)
            {
                startPos = obj.Target.localPosition; // already placed in pre-phase
                endPos = obj.InitialPosition;
            }
            else
            {
                startPos = obj.InitialPosition;
                endPos = obj.InitialPosition + obj.MoveOffset;
            }

            LeanTween.moveLocal(obj.Target.gameObject, endPos, obj.MoveDuration)
                .setEase(obj.EaseType);
        }
    }
}