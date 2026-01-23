using UnityEngine;
using UnityEngine.UI;

public class StanceUI : MonoBehaviour
{
    public StanceController stance;

    [Header("UI Images")]
    public Image topLeft;
    public Image topRight;
    public Image bottomLeft;
    public Image bottomRight;

    [Header("Colors")]
    public Color activeColor = Color.white;
    public Color inactiveColor = new Color(1f, 1f, 1f, 0.25f);

    void Update()
    {
        if (!stance)
            return;

        Set(topLeft, stance.currentStance == CombatStance.TopLeft);
        Set(topRight, stance.currentStance == CombatStance.TopRight);
        Set(bottomLeft, stance.currentStance == CombatStance.BottomLeft);
        Set(bottomRight, stance.currentStance == CombatStance.BottomRight);
    }

    void Set(Image img, bool active)
    {
        if (!img) return;
        img.color = active ? activeColor : inactiveColor;
    }
}
