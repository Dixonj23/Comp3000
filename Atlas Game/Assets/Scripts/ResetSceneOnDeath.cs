using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneResetOnDeath : MonoBehaviour
{
    [SerializeField] InjuryEffects playerStatus;
    [SerializeField] InjuryEffects bossStatus;
    [SerializeField] float resetDelay = 3f;

    bool resetting;

    void Update()
    {
        if (resetting)
            return;

        if (playerStatus != null && playerStatus.IsDead)
            StartCoroutine(ResetScene());

        if (bossStatus != null && bossStatus.IsDead)
            StartCoroutine(ResetScene());
    }

    IEnumerator ResetScene()
    {
        resetting = true;

        yield return new WaitForSeconds(resetDelay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}