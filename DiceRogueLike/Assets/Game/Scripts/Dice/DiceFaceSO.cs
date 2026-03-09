using UnityEngine;

public enum FaceType { Numeric, Special }

[CreateAssetMenu(fileName = "DiceFaceSO", menuName = "Scriptable Objects/DiceFaceData")]
public class DiceFaceSO : ScriptableObject
{
    [Header("Visuals")]
    public Material FaceMaterial;
    public Sprite FaceIcon;

    [Header("Gameplay Data")]
    public int BasePoints;
    public FaceType FaceType = FaceType.Numeric;
    public string Description;

    public PipEffectSO PipEffect;
}
