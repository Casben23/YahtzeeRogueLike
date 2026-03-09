using System;
using System.Collections.Generic;
using UnityEngine;
using System.ComponentModel;

public enum DiceCombinationType
{
    None,
    [Description("Pair")]
    Pair,
    [Description("Two Pair")]
    TwoPair,
    [Description("Three of a Kind")]
    ThreeOfAKind,
    [Description("Full House")]
    FullHouse,
    [Description("Four of a Kind")]
    FourOfAKind,
    [Description("Small Straight")]
    SmallStraight,
    [Description("Large Straight")]
    LargeStraight,
    [Description("Yahtzee")]
    Yahtzee,
    [Description("Highest Number Dice")]
    HighestNumberDice
}

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attribute = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
        return attribute?.Description ?? value.ToString();
    }
}

[System.Serializable]
public class ScoringRule
{
    public DiceCombinationType type;
    public int baseScore;
    public int multiplier;
}

[CreateAssetMenu(fileName = "ScoreConfig", menuName = "DiceGame/ScoreConfig")]
public class ScoreConfigSO : ScriptableObject
{
    public List<ScoringRule> scoringRules;

    public ScoringRule GetRule(DiceCombinationType type)
    {
        return scoringRules.Find(r => r.type == type);
    }
}
