using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GameMode", menuName = "Scriptable Objects/GameMode")]
public class GameModeSO : ScriptableObject
{
    public List<GameObject> StarterDice = new List<GameObject>();
    public int RoundsToWin;
    public int AttemptsPerRound;
    public int RollsPerHand;
}
