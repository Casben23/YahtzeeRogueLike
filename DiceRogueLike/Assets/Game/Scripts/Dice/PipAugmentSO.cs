using UnityEngine;
using UnityEngine.UI;
using System.Linq;

[CreateAssetMenu(fileName = "PipAugmentSO", menuName = "Scriptable Objects/PipAugmentSO")]
public class PipAugmentSO : DiceCustomization, IShopVisualizable
{
    [Header("Augment Settings")]
    [Tooltip("If true, overrides the pip number to a fixed value (e.g., 6).")]
    public bool OverrideToFixedValue;
    [Range(1, 9)] public int FixedValue = 1;

    [Tooltip("If not overriding, applies this delta to the current pip number.")]
    public int ValueDelta = 0;

    [Header("Shop Visualizer")]
    public Sprite ShopVisual;
    public GameObject PipAugmentVisualizer;

    public override void UpdateDrag(DiceEditor InDiceEditor)
    {
        m_HoveredFace = InDiceEditor.TryGetHoverDiceFace();
    }

    public override bool Apply(DiceEditor InDiceEditor)
    {
        if(m_HoveredFace == null) return false;

        Material newMaterial = null;

        if (OverrideToFixedValue)
        {
            newMaterial = new Material(ItemLookup.Instance.GetPipMaterialByValue(FixedValue));
            if (newMaterial == null)
                return false;

            m_HoveredFace.FaceData.BasePoints = FixedValue;
        }
        // else check for special augments like +1, +2, -1

        if (m_HoveredFace.FaceData.PipEffect != null)
        {
            newMaterial.SetColor("_BaseColor", m_HoveredFace.FaceData.PipEffect.PipColor);
        }

        m_HoveredFace.FaceData.FaceMaterial = newMaterial;
        m_HoveredFace.DecalProjector.material = newMaterial;

        return true;
    }

    public GameObject GetVisualizerPrefab() => PipAugmentVisualizer;

    public void ApplyVisualizerData(GameObject visualizerObject)
    {
        Image childImage = visualizerObject.GetComponentsInChildren<Image>(includeInactive: true)
            .FirstOrDefault(img => img.gameObject != visualizerObject);

        if (childImage != null)
        {
            childImage.sprite = ShopVisual;
        }
    }
}
