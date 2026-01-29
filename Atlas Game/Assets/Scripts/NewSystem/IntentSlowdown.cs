using UnityEngine;

public class IntentSlowdown : MonoBehaviour
{
    public float slowTimeScale = 0.65f;
    public float blendSpeed = 10f;

    float targetTimeScale = 1f;

    void Update()
    {
        Time.timeScale = Mathf.Lerp(
            Time.timeScale,
            targetTimeScale,
            Time.unscaledDeltaTime * blendSpeed
        );

        Time.fixedDeltaTime = 0.02f * Time.timeScale;
    }

    public void EnableSlowdown()
    {
        targetTimeScale = slowTimeScale;
    }

    public void DisableSlowdown()
    {
        targetTimeScale = 1f;
    }
}
