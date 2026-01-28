using UnityEngine;

public class LimbHurtbox : MonoBehaviour
{
    public LimbType limbType = LimbType.Torso;
    public LimbManager manager;

    private void Reset()
    {
        manager = GetComponentInParent<LimbManager>();
    }
}
